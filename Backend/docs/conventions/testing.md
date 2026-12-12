# Convenções: testes

Veja o ADR 0035. O projeto só tem **testes de segurança** e **testes de arquitetura**. Não há testes unitários nem testes de integração de funcionalidade, e os módulos não têm projeto `UnitTests`. Única exceção, aprovada pelo usuário: `Quadro/Tests/IntegrationTests/Dominio/PosicaoTests.cs`, o teste do algoritmo de ordenação (ADR 0039).

## Arquitetura

- `{Root}.Modules.{Modulo}.ArchTests`: uma classe vazia herdando `ModuleArchitectureTestsBase`. Não adicione exceções.
- `src/Tests/ArchTests`: regras entre módulos e da API, e a guarda `SourceFiles_HaveNoComments`.
- Os nomes dos testes de arquitetura ficam em inglês, como os da base: eles testam regras de arquitetura.
- Mudar ou remover uma regra exige ADR. Nunca enfraqueça uma regra para o build passar.

## Segurança

- Ficam em `Modules/{Modulo}/Tests/IntegrationTests/Seguranca/`. A lista do que cobrir está na seção 4 do plano ("Testes de segurança"), e cada fase acrescenta os da sua parte.
- Nome em português: `Metodo_Cenario_ResultadoEsperado`, como em `ObterQuadro_DeOutraConta_NaoRetornaCartoes`. Corpo em Arrange / Act / Assert, separados por linha em branco e sem comentários.
- Rodam contra PostgreSQL real (Testcontainers, precisa de Docker), migrado com os scripts do módulo. Sem mocks.
- `TestBase` (em `SeedWork/`) limpa o schema e reinicia o módulo antes de cada teste.
- Asserções com `Assert.That` (NUnit 4).

### Módulo tenant-scoped (ADR 0033)

- O `TestBase` embrulha a fachada com `TenantScopedFacade`. Cada teste roda como um tenant novo (`TenantId`), e `SwitchToTenant(Guid.NewGuid())` troca de conta no meio do teste.
- `QuadroModuleWithoutTenant()` devolve a fachada sem tenant, como chegaria uma requisição anônima.
- Para cada agregado, cubra:
  - leitura por outra conta não retorna nada;
  - alteração ou exclusão por outra conta lança `NotFoundException` (404);
  - referência a um agregado de outra conta (tag num cartão, vizinho ao mover) lança `NotFoundException`;
  - unicidade vale por conta;
  - chamada sem tenant lança `TenantNotResolvedException`;
  - toda view filtra por tenant, toda tabela tem `tenant_id` e todo índice único começa por `tenant_id`: `TenantIsolationAssertions` (`AssertEveryViewFiltersByTenantAsync`, `AssertEveryTableHasTenantIdAsync`, `AssertEveryUniqueIndexStartsWithTenantIdAsync`). No Quadro, estão em `Seguranca/IsolamentoPorTenantTests`. As asserções falham se o schema não tiver nenhuma view ou nenhuma tabela, e a view precisa comparar `tenant_id` com `current_setting('app.tenant_id')`. Como esse texto pode aparecer num filtro inútil (`OR true`, join sem filtro), `AssertEveryViewIsEmptyForAnotherTenantAsync` confere o comportamento: com dados gravados por uma conta, toda view do schema volta vazia para outro tenant. Ela exige linhas em **todas** as tabelas do schema, então o teste precisa gravar um registro de cada agregado novo.
  - no Quadro, os testes por agregado ficam em `Seguranca/{Agregado}sDeOutraContaTests`, como `TagsDeOutraContaTests` e `CartoesDeOutraContaTests`.
  - subconsulta dentro de uma view e handler de evento que altera outro agregado também precisam do filtro de tenant, e os testes de view não enxergam isso. Grave por SQL uma linha de outra conta apontando para o id da conta do teste e confira que ela não é contada nem alterada (`ObterTags_ComCartaoDeOutraContaApontandoParaATag_NaoContaOCartao`, `ExcluirTag_ComCartaoDeOutraContaApontandoParaATag_SoTiraATagDosCartoesDaPropriaConta`).

### API

Todo teste de segurança que precisa passar pelo HTTP fica em `Modules/Contas/Tests/IntegrationTests/Seguranca`, mesmo quando a rota é de outro módulo (decisão do usuário em 2026-12-11): sessão, cookie, login, rate limit, limite de corpo, `tenantId` enviado pelo cliente (`TenantIdDoClienteTests`), 404 de outra conta igual ao de id inexistente (`TagsPelaApiTests`, `CartoesPelaApiTests`), caracteres de controle (`CaracteresDeControleTests`), cotas e corridas entre requisições da mesma conta (`CriarCartao_EmRajadaNoLimiteDaCota...`, `ExcluirTag_EnquantoUmCartaoEhCriadoComEla...`), fila de alterações por conta (`FilaDeAlteracoesPorContaTests`) e mensagens de erro sem tipos internos (`CorpoInvalidoTests`). O projeto de testes do Quadro inicia o módulo sem host, e só cabe um composition root por assembly. Esses testes sobem a API em memória (`SeedWork/ApiFactory`, um `WebApplicationFactory<Program>` no ambiente `Testing`) contra o PostgreSQL do Testcontainers. Um único host por assembly, porque o composition root dos módulos é estático.

- Cada cliente de teste (`NovoCliente`) tem um IP próprio, enviado num header que só a factory de teste lê, para o rate limit de um teste não afetar outro.
- Use `https://localhost` como endereço: o cookie é `Secure` fora de Development.
- `LimiteDeCorpoTests` sobe um segundo host com Kestrel de verdade (`UseKestrel`), sem o hosted service dos módulos, porque o `TestServer` ignora os limites do Kestrel.
- `RotasProtegidas_SemCookie_Retornam401` percorre todas as rotas sem `[AllowAnonymous]`, então rotas novas entram no teste sem mudar nada.
- Não ponha caractere de controle em argumento de `[TestCase]`: com ESC no nome, o caso some quando a suíte roda com `--filter`. Passe o código (`[TestCase(0x1b)]`) e monte o texto dentro do teste.
- Teste de corrida (rajada, duas requisições ao mesmo tempo) prova que a proteção funciona, mas sem a proteção ele pode passar de vez em quando. Ao escrever um, confira que ele falha com a proteção desligada, em mais de uma execução. Quando der, prefira o teste determinístico: segure a trava da conta numa conexão do próprio teste (`pg_advisory_xact_lock(hashtextextended('quadro:{tenant}', 0))`) e confira quem espera e quem passa (`TravaPorContaTests`, `FilaDeAlteracoesPorContaTests`).
- Proteção em duas camadas (fila HTTP e trava no banco) precisa de um teste que falhe sem cada uma. Os testes do módulo Quadro chamam a fachada e não passam pela fila HTTP, então é lá que a trava do banco é provada sozinha.
- Para ler ou preparar o que a API ainda não expõe (o cartão antes da B4, 999 cartões para a cota), o teste usa SQL direto no banco do Testcontainers.
