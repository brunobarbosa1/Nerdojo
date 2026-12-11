# Convenções: testes

Veja ADR 0027. Referências vivas: `src/Modules/Catalog/Tests/*`.

## Unitários (domínio)

- Classe `{Aggregate}Tests : DomainTestBase`, `[TestFixture]`, `sealed`.
- Nome `{Método}_{Cenário}_{Resultado}`; comentários `// Arrange`, `// Act`, `// Assert`.
- Monte agregados com um SUT factory (`SeedWork/{Aggregate}Factory.cs`) usando **só** métodos públicos do domínio. Use `CreateWithoutDomainEvents` para isolar o evento do ato testado.
- Asserções: `AssertPublishedDomainEvent<T>`, `AssertDomainEventNotPublished<T>`, `AssertBrokenRule<TRule>`.
- Serviços de domínio: stub com NSubstitute (`Substitute.For<ISkuUniquenessChecker>()`). Evite verificar chamadas (`Received`) em domínio.
- Tempo: `SystemClock.Set(...)`; a base reseta.
- Toda regra (`...Rule`) tem pelo menos um teste que a quebra; todo método público tem pelo menos um teste de sucesso.

## Arquitetura

- `{Root}.Modules.{Module}.ArchTests` com uma classe vazia herdando `ModuleArchitectureTestsBase`. Não adicione exceções.

## Integração (por módulo)

- `TestBase` reinicia o módulo e limpa o schema antes de cada teste; processamento em background desligado.
- Um caso de uso por teste, via fachada (`CatalogModule.ExecuteCommandAsync/ExecuteQueryAsync`).
- Efeitos assíncronos: `await ProcessBackgroundWorkAsync();` e então verifique `EventsBus.GetLastPublished<T>()` ou o mock de e-mail.
- Regras: `BusinessRuleAssertions.AssertBrokenRuleAsync<TRule>(() => ...)`.
- Validação: `Assert.ThrowsAsync<InvalidCommandException>(...)`.

### Módulo tenant-scoped (ADR 0033)

- O `TestBase` embrulha a fachada com `TenantScopedFacade`. Cada teste roda como um tenant novo (`TenantId`), e `SwitchToTenant(Guid.NewGuid())` troca de conta no meio do teste.
- `Tenancy/TenantIsolationTests` é obrigatório. Para cada agregado, cubra: leitura por outro tenant não retorna nada; alteração por outro tenant lança `NotFoundException`; unicidade vale por tenant. Cubra também chamada sem tenant (`TenantNotResolvedException`) e `TenantIsolationAssertions.AssertEveryViewFiltersByTenantAsync`.

## Integração de sistema (2+ módulos)

- Projeto `src/Tests/SystemIntegrationTests`, todos os módulos inicializados com o `InMemoryEventsBus` real e processamento ligado (intervalo curto).
- Verifique efeitos com `IProbe` + `Poller.AssertEventuallyAsync(probe, TimeSpan.FromSeconds(10))`.
