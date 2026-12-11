# 0027. Estratégia de testes

Origem: README original §3.10 (unit), §3.13 (integration), §3.14 (system integration). **Mantida**, com Testcontainers no lugar de banco por variável de ambiente e sem FluentAssertions (licença comercial a partir da v8).

## Status

Substituído por [ADR 0035](0035-portuguese-domain-language-no-comments-and-security-tests.md)

## Decisão

| Tipo | Projeto | O que testa | Regras |
|---|---|---|---|
| Unitário | `Modules/{M}/Tests/UnitTests` | Modelo de domínio | Só API pública; sem `InternalsVisibleTo`; sem construtores para teste; SUT factory para montar agregados; dois desfechos: evento publicado ou regra quebrada; stubs sim, mocks raramente |
| Arquitetura | `Modules/{M}/Tests/ArchTests`, `Tests/ArchTests` | Camadas, estilo, fronteiras | Herda `ModuleArchitectureTestsBase` |
| Integração | `Modules/{M}/Tests/IntegrationTests` | Um caso de uso por teste, pela fachada do módulo | PostgreSQL real (Testcontainers); mock só do que não controlamos (barramento, e-mail); banco limpo antes de cada teste |
| Integração de sistema | `Tests/SystemIntegrationTests` (quando houver 2+ módulos) | Fluxos entre módulos | Probes + `Poller.AssertEventuallyAsync` com timeout |

- Frameworks: NUnit 4, NSubstitute, NetArchTest. Asserções com `Assert.That`.
- Nome: `{Método}_{Cenário}_{Resultado}`; corpo em Arrange / Act / Assert.
- Opcional: Stryker.NET (mutation testing) para módulos core.

## Consequências

- Integração exige Docker rodando.
- Testes de domínio rápidos e estáveis; testes de integração confiáveis (mesmo banco de produção).
