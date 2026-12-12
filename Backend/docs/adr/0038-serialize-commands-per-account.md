# 0038. Serializar os commands de cada conta com uma trava do PostgreSQL

Data: 2026-12-11

## Status

Proposto (implementado na B3 a pedido do usuário; o mecanismo aguarda a aprovação dele na revisão da fase)

## Contexto

Vários commands do Quadro leem antes de gravar: a cota conta as tags (ADR 0037), o nome da tag consulta a unicidade, e o cartão novo lê a última posição da coluna. Entre a leitura e o `SaveChanges` não havia nada que impedisse outro command da mesma conta de ler o mesmo estado.

O teste `CriarTag_EmRajadaNoLimiteDaCota_NaoPassaDe100` mostrou o tamanho do problema: com a conta em 99 tags, 20 criações simultâneas criaram as 20, e a conta ficou com 119. O usuário pediu que não seja possível criar vários ao mesmo tempo.

## Opções consideradas

1. **Trava por conta em todo command do módulo por tenant**, com `pg_advisory_xact_lock` na transação do command. Prós: um ponto só, no pipeline; nenhum handler muda; vale para qualquer leitura seguida de gravação, inclusive mover e rebalancear na B4; funciona com mais de uma instância da API. Contras: os commands de uma conta rodam um por vez, e cada command em espera segura uma conexão do banco.
2. **Trava só nos commands de criação**, pedida pelo handler. Prós: menos commands em fila. Contras: o handler passa a conhecer infraestrutura, e é fácil esquecer num command novo.
3. **Contador por conta numa tabela**, com `UPDATE` condicional. Prós: cota exata sem trava explícita. Contras: tabela e manutenção do contador para cada cota, e não resolve posição nem unicidade.
4. **Semáforo em memória por conta.** Prós: não segura conexão. Contras: só vale com uma instância da API.
5. **Isolamento `SERIALIZABLE` com nova tentativa.** Prós: nenhum código de trava. Contras: toda falha de serialização precisa repetir o command inteiro, inclusive os handlers de evento.

## Decisão

Todo command de um módulo por tenant roda dentro de uma transação que começa pegando a trava da conta (opção 1).

- `UnitOfWork.BeginAsync` abre a transação do EF Core e executa `SELECT pg_advisory_xact_lock(hashtextextended('{schema}:{tenant}', 0))`. O pipeline chama `BeginAsync` depois da validação e antes do handler.
- `UnitOfWork.CommitAsync` despacha os eventos de domínio, chama `SaveChanges` e confirma a transação. A trava cai sozinha no commit ou no rollback.
- Módulos globais (Contas) não abrem essa transação. Lá a corrida que importa, a do e-mail, é barrada pelo índice único e vira 409.
- Consultas não pegam a trava.
- As leituras Dapper feitas dentro de um command (os verificadores) usam outra conexão, fora da transação. Como os commands da conta estão em fila, elas veem o estado já confirmado pelo command anterior.

## Consequências

- As cotas são exatas (ADR 0037), o nome de tag repetido em corrida vira 409 pela regra de domínio, e a posição do cartão novo não se repete.
- Os commands de uma mesma conta rodam um por vez. Para uma pessoa usando o próprio quadro isso não aparece; numa rajada, as latências se somam.
- Cada command em espera segura uma conexão do pool até a vez dele, no máximo pelo tempo limite de comando do EF Core (30 segundos). Uma conta que dispare muitas requisições simultâneas ocupa conexões enquanto espera. O limite de requisições simultâneas por cliente fica para a B5, junto com o Nginx.
- O command que tem a trava ainda precisa de uma segunda conexão para as leituras Dapper. Hoje o EF Core e o Dapper usam pools separados (`UseNpgsql(connectionString)` e o `NpgsqlDataSource` do módulo), então os commands em espera não tiram essa conexão de quem tem a trava. Se um dia os dois passarem a dividir o mesmo pool, uma rajada maior que o pool travaria até o tempo limite: reveja esta decisão antes.
- Uma colisão do hash entre duas contas só faz uma esperar a outra; não mistura dados.
- A violação de índice único continua mapeada para 409, como segunda proteção.
- Um cartão não fica apontando para uma tag excluída: criar o cartão e excluir a tag ao mesmo tempo roda em fila, então ou a criação recebe 404, ou o handler de `TagExcluidaDomainEvent` já encontra o cartão.
- Testes de segurança: `CriarTag_EmRajadaNoLimiteDaCota_NaoPassaDe100`, `CriarTag_DuasVezesAoMesmoTempo_UmaCriaEOutraRetorna409`, `CriarCartao_EmRajadaNoLimiteDaCota_NaoPassaDe1000NemAfetaOutraConta` e `ExcluirTag_EnquantoUmCartaoEhCriadoComEla_NenhumCartaoFicaComTagExcluida`. Sem a trava, os de rajada e o da tag excluída falham.
