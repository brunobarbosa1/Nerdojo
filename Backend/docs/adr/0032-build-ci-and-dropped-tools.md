# 0032. Build e CI com dotnet CLI; ferramentas do original descartadas

Origem: README original §3.17 (NUKE), §3.16 (SSDT), §3.19 (SUT), §3.20 (mutation testing), §4. **Modernizada.**

## Status

Aceito (ajustado por ADR 0034)

## Decisão

- Build/CI: `dotnet` CLI + GitHub Actions (`.github/workflows/ci.yml`): restore → build Release (warnings = erro) → testes unitários e de arquitetura → testes de integração (Testcontainers).
- Descartados: NUKE (o CLI + workflow bastam), SSDT/MSBuild.Sdk.SqlProj (ADR 0025), Autofac (ADR 0016), MediatR (ADR 0019), Quartz.NET (ADR 0024), Newtonsoft.Json (ADR 0023), IdentityServer4 (ADR 0026), SQL Stream Store (ADR 0028), FluentAssertions (licença), Hellang ProblemDetails (nativo no ASP.NET Core), Swashbuckle (OpenAPI nativo), Polly (tentativas por ciclo no outbox).
- Mantidos como prática opcional: System Under Test (cenários de preparação de estado reaproveitando a fachada dos módulos) e Stryker.NET para módulos core.

## Organização do build

As regras abaixo estavam em comentários dos `.props` e `.csproj`; o código não tem comentários (ADR 0035).

- **Configuração comum** em `Directory.Build.props`: target, nullable, analyzers e warnings como erro em Release/CI (ADR 0030).
- **Projetos de teste por convenção:** todo projeto cujo nome termina com `Tests` vira projeto de teste (`IsTestProject`) e recebe `Microsoft.NET.Test.Sdk`, `NUnit`, `NUnit3TestAdapter` e o `using` global de `NUnit.Framework`. `BuildingBlocks.Testing` é biblioteca de apoio, não projeto de teste (`IsTestProject=false`).
- **Central Package Management:** as versões ficam só em `Directory.Packages.props`; nos `.csproj`, `<PackageReference Include="X" />` sem versão. Pacote novo que muda a arquitetura exige ADR (`/new-adr`).
- **Pins de segurança transitivos:** `CentralPackageTransitivePinningEnabled` permite fixar em `Directory.Packages.props` a versão de uma dependência indireta vulnerável (NU1903). Cada pin fica no grupo `Transitive security pins` e é removido quando os pacotes de cima já trouxerem a versão corrigida. Pins atuais:

  | Pacote | Versão | Motivo |
  |---|---|---|
  | `Microsoft.Bcl.Cryptography` | 10.0.16 | GHSA-jhxf-6qff-p2jg, afeta até 10.0.15 |

- **Dependências por camada:** `BuildingBlocks.Domain` não tem dependência externa (ADR 0011). `BuildingBlocks.Application` traz Dapper (leitura, ADR 0009) e FluentValidation (validação de comandos, ADR 0019), que chegam aos módulos de forma transitiva.

## Consequências

- Menos dependências e menos licenças para acompanhar.
- Diagramas: Mermaid em Markdown (`docs/architecture`) em vez de PlantUML, renderizado direto no GitHub e no Rider.

## Ajustes posteriores

- [ADR 0034](0034-no-asynchronous-messaging.md): a menção ao ADR 0028 (SQL Stream Store) e o motivo do descarte do Polly (tentativas por ciclo no outbox) ficam só como histórico.
- [ADR 0040](0040-resource-limits-reverse-proxy-and-containers.md): `Swashbuckle.AspNetCore.SwaggerUI` entra só como tela, em Development. O documento continua vindo do OpenAPI nativo.
