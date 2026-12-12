# 0038. Serializar os commands de cada conta com uma trava do PostgreSQL

Data: 2026-12-11

## Status

Proposto (implementado na B3 a pedido do usuário; o mecanismo aguarda a aprovação dele na revisão da fase)

## Contexto

Vários commands do Quadro leem antes de gravar: a cota conta as tags (ADR 0037), o nome da tag consulta a unicidade, e o cartão novo lê a última posição da coluna. Entre a leitura e o `SaveChanges` não havia nada que impedisse outro command da mesma conta de ler o mesmo estado.

O teste `CriarTag_EmRajadaNoLimiteDaCota_NaoPassaDe100` mostrou o tamanho do problema: com a conta em 99 tags, 20 criações simultâneas criaram as 20, e a conta ficou com 119. O usuário pediu que não seja possível criar vários ao mesmo tempo.

## Opções consideradas

1. **Trava por conta em todo command do módulo por tenant**, com `pg_advisory_xact_lock` na transação do command. Prós: um ponto só, no pipeline; nenhum handler muda; vale para qualquer leitura seguida de gravação, inclusive mover e rebalancear na B4; funciona com mais de uma instância da API. Contras: os commands de uma conta rodam um por vez, e cada command em espera segura uma conexão do banco, o que sozinho deixa uma conta esgotar as conexões de todas.
2. **Trava só nos commands de criação**, pedida pelo handler. Prós: menos commands em fila. Contras: o handler passa a conhecer infraestrutura, e é fácil esquecer num command novo.
3. **Contador por conta numa tabela**, com `UPDATE` condicional. Prós: cota exata sem trava explícita. Contras: tabela e manutenção do contador para cada cota, e não resolve posição nem unicidade.
4. **Semáforo em memória por conta.** Prós: não segura conexão. Contras: sozinho, só vale com uma instância da API.
5. **Isolamento `SERIALIZABLE` com nova tentativa.** Prós: nenhum código de trava. Contras: toda falha de serialização precisa repetir o command inteiro, inclusive os handlers de evento.

## Decisão

Todo command de um módulo por tenant roda dentro de uma transação que começa pegando a trava da conta (opção 1), e a API só deixa uma alteração por conta chegar ao pipeline de cada vez (a opção 4, usada como complemento, não como substituta).

**Trava no banco (correção):**

- `UnitOfWork.BeginAsync` abre a transação do EF Core e executa `SELECT pg_advisory_xact_lock(hashtextextended('{schema}:{tenant}', 0))`. O pipeline chama `BeginAsync` depois da validação e antes do handler.
- `UnitOfWork.CommitAsync` despacha os eventos de domínio, chama `SaveChanges` e confirma a transação. A trava cai sozinha no commit ou no rollback.
- Módulos globais (Contas) não abrem essa transação. Lá a corrida que importa, a do e-mail, é barrada pelo índice único e vira 409.
- Consultas não pegam a trava.
- As leituras Dapper feitas dentro de um command (os verificadores) usam outra conexão, fora da transação. Como os commands da conta estão em fila, elas veem o estado já confirmado pelo command anterior.

**Fila em memória na entrada HTTP (para a espera não segurar conexão):**

- Um command que espera a trava do banco segura uma conexão enquanto espera. Só com a trava, uma conta com cerca de 100 commands simultâneos ocupava todas as conexões do PostgreSQL (`max_connections` padrão de 100), e as outras contas recebiam 500 em gravação, login e cadastro. A revisão de segurança da B3 comprovou: com 150 requisições simultâneas de uma conta, 95 de 98 conexões ficaram paradas na trava e a outra conta teve 500; no `main`, sem a trava, a mesma carga não afetava a outra conta.
- Por isso o rate limiter do host tem um limite global de concorrência por conta (`RateLimitPolicies.OneChangeAtATimePerAccount`): para requisições autenticadas que não são `GET`, `HEAD` ou `OPTIONS`, uma por vez por `tenant_id`, com fila de 20 (`ChangesWaitingPerAccount`). Acima disso a resposta é 429 na hora, antes do model binding e sem tocar no banco.
- A espera passa a acontecer em memória. Dentro de uma instância da API, uma conta segura no máximo uma conexão de command. Com mais instâncias, no máximo uma por instância, e a trava do banco continua garantindo a ordem entre elas.
- `UseRateLimiter` roda depois de `UseAuthentication`, porque a chave é a claim `tenant_id` do token já validado. As políticas por IP de login e cadastro não mudam.

## Consequências

- As cotas são exatas (ADR 0037), o nome de tag repetido em corrida vira 409 pela regra de domínio, e a posição do cartão novo não se repete.
- Um cartão não fica apontando para uma tag excluída: criar o cartão e excluir a tag ao mesmo tempo roda em fila, então ou a criação recebe 404, ou o handler de `TagExcluidaDomainEvent` já encontra o cartão.
- As alterações de uma mesma conta rodam uma por vez. Para uma pessoa usando o próprio quadro isso não aparece; numa rajada, as latências se somam, e a partir da 22ª alteração simultânea a conta recebe 429. O front precisa tratar o 429 como "tente de novo".
- A fila vale para quem entra pelo HTTP, que hoje é a única entrada. Um chamador futuro que use a fachada do módulo direto (um job, por exemplo) só tem a trava do banco, e volta a segurar uma conexão por command em espera.
- O que **não** está resolvido, e fica para a B5 com a configuração de deploy: os pools de conexão somam mais que o `max_connections` do PostgreSQL (o EF Core e o `NpgsqlDataSource` de cada módulo usam o padrão de 100 cada um), e as leituras (`GET`) não têm limite de concorrência por conta. Muitas contas alterando ao mesmo tempo, ou uma conta com centenas de leituras simultâneas, ainda podem esgotar as conexões. Isso já era assim antes da trava. Na B5: definir `Maximum Pool Size` por módulo abaixo do `max_connections`, com o Contas em pool próprio para o login sobreviver, e limitar a concorrência das leituras por conta.
- O command que tem a trava ainda precisa de uma segunda conexão para as leituras Dapper, de um pool separado do EF Core. Se um dia os dois passarem a dividir o mesmo pool, reveja esta decisão.
- Uma colisão do hash entre duas contas só faz uma esperar a outra; não mistura dados.
- A violação de índice único continua mapeada para 409, como segunda proteção. O teste `CriarTag_DuasVezesAoMesmoTempo_UmaCriaEOutraRetorna409` passa pelo índice único, com ou sem a trava; ele não é evidência da trava.
- Testes de segurança de cada camada, todos determinísticos:
  - trava no banco: `Command_ComATravaDaContaOcupada_EsperaEOutraContaNaoEspera` e `CriarTag_EmRajadaNoLimiteDaCotaSemPassarPelaApi_NaoPassaDe100` (pela fachada, sem a fila HTTP);
  - fila HTTP e as duas juntas: `Alterar_Com110RequisicoesDaMesmaContaComATravaOcupada_SoUmaEsperaNoBancoEOutraContaSegueNormal` (uma conexão esperando no banco, 20 em fila, 89 recusadas com 429, e a outra conta grava, entra e se cadastra);
  - limpeza: `Alterar_QueTerminaEmErro_NaoDeixaTravaNemTransacaoAbertaEAContaContinuaAlterando`.
- Testes de comportamento pela API: `CriarTag_EmRajadaNoLimiteDaCota_NaoPassaDe100`, `CriarCartao_EmRajadaNoLimiteDaCota_NaoPassaDe1000NemAfetaOutraConta` e `ExcluirTag_EnquantoUmCartaoEhCriadoComEla_NenhumCartaoFicaComTagExcluida`. Eles passam com qualquer uma das duas camadas ligada.
