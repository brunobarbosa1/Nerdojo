# Convenções: testes

Veja o ADR 0035. O projeto só tem **testes de segurança** e **testes de arquitetura**. Não há testes unitários nem testes de integração de funcionalidade, e os módulos não têm projeto `UnitTests`.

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
  - toda view filtra por tenant, toda tabela tem `tenant_id` e todo índice único começa por `tenant_id`: `TenantIsolationAssertions` (`AssertEveryViewFiltersByTenantAsync`, `AssertEveryTableHasTenantIdAsync`, `AssertEveryUniqueIndexStartsWithTenantIdAsync`). No Quadro, estão em `Seguranca/IsolamentoPorTenantTests`.

### API

Os testes de sessão, cookie, login e rate limit ficam em `Modules/Contas/Tests/IntegrationTests/Seguranca` e sobem a API em memória (`SeedWork/ApiFactory`, um `WebApplicationFactory<Program>` no ambiente `Testing`) contra o PostgreSQL do Testcontainers. Um único host por assembly, porque o composition root dos módulos é estático.

- Cada cliente de teste (`NovoCliente`) tem um IP próprio, enviado num header que só a factory de teste lê, para o rate limit de um teste não afetar outro.
- Use `https://localhost` como endereço: o cookie é `Secure` fora de Development.
- `RotasProtegidas_SemCookie_Retornam401` percorre todas as rotas sem `[AllowAnonymous]`, então rotas novas entram no teste sem mudar nada.
