# 0032. Build e CI com dotnet CLI; ferramentas do original descartadas

Origem: README original §3.17 (NUKE), §3.16 (SSDT), §3.19 (SUT), §3.20 (mutation testing), §4. **Modernizada.**

## Status

Aceito

## Decisão

- Build/CI: `dotnet` CLI + GitHub Actions (`.github/workflows/ci.yml`): restore → build Release (warnings = erro) → testes unitários e de arquitetura → testes de integração (Testcontainers).
- Descartados: NUKE (o CLI + workflow bastam), SSDT/MSBuild.Sdk.SqlProj (ADR 0025), Autofac (ADR 0016), MediatR (ADR 0019), Quartz.NET (ADR 0024), Newtonsoft.Json (ADR 0023), IdentityServer4 (ADR 0026), SQL Stream Store (ADR 0028), FluentAssertions (licença), Hellang ProblemDetails (nativo no ASP.NET Core), Swashbuckle (OpenAPI nativo), Polly (tentativas por ciclo no outbox).
- Mantidos como prática opcional: System Under Test (cenários de preparação de estado reaproveitando a fachada dos módulos) e Stryker.NET para módulos core.

## Consequências

- Menos dependências e menos licenças para acompanhar.
- Diagramas: Mermaid em Markdown (`docs/architecture`) em vez de PlantUML, renderizado direto no GitHub e no Rider.
