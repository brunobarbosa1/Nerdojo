# Service.Kanban.Study

Monólito modular em .NET 10 com DDD tático, CQRS, outbox/inbox e PostgreSQL. Base: [kgrzybek/modular-monolith-with-ddd](https://github.com/kgrzybek/modular-monolith-with-ddd), modernizado. Cada decisão está em `docs/adr/` (índice: `docs/adr/README.md`).

## Antes de escrever código

1. Projeto novo ou `docs/domain/` vazio? Rode **`/kickoff`** antes de qualquer outra coisa.
2. Leia a convenção da camada que vai tocar: `docs/conventions/{domain-model,application-layer,infrastructure,api,testing,code-style}.md`.
3. Use a skill da tarefa (lista abaixo). Ela aponta o arquivo do módulo **Catalog** que serve de modelo: copie a forma dele.
4. Termos de negócio vêm de `docs/domain/glossary.md`. Termo novo → adicione lá primeiro.

## Regras inegociáveis

- Módulos falam entre si **só** por integration events; um módulo só referencia o projeto `IntegrationEvents` de outro. (ADR 0014)
- Estado muda **só** por comando. Notification/integration event handlers publicam eventos ou agendam internal commands, nunca alteram agregados. (ADR 0020)
- Domínio: classes `sealed`, estado em campos `_privados`, construtores privados, fábrica estática com nome de negócio, métodos fazem **regras → estado → evento**, invariantes como `...Rule` + `CheckRule`. Sem dependências de infraestrutura. Outros agregados só por id tipado. (ADR 0011–0013, `docs/conventions/domain-model.md`)
- Handlers só orquestram: nada de regra de negócio, `SaveChanges`, validação de formato ou log manual. O pipeline faz. (ADR 0019)
- Leitura: Dapper + SQL sobre views `{schema}.v_*`, aliases com `nameof`. Nunca EF Core em consultas. (ADR 0009)
- Banco: schema por módulo, snake_case, migração SQL nova a cada mudança (nunca editar uma aplicada). (ADR 0018, 0025)
- API: controllers finos (`[ApiController]`, só a fachada do módulo) + `[HasPermission("{Module}.{Action}")]` em toda action. (ADR 0005, 0026)
- Multi-tenant (módulos com `IsTenantScoped = true`): o tenant vem **só** da claim `tenant_id`, nunca da rota ou do corpo. Agregados, comandos e queries não têm `TenantId`. Tabelas têm `tenant_id`, views filtram por `current_setting('app.tenant_id')`, índices únicos começam por `tenant_id`, e o módulo tem `TenantIsolationTests`. (ADR 0033, `docs/conventions/infrastructure.md`)
- **Nunca** enfraqueça um teste de arquitetura, `.editorconfig` ou regra de analyzer para o build passar. Corrija o código. Se a regra estiver errada, proponha um ADR (`/new-adr`) e pergunte.
- Desvio de qualquer ADR aceito exige um ADR novo **antes** do código.

## Skills

| Tarefa | Skill |
|---|---|
| Iniciar projeto (descoberta de domínio, módulos, remover exemplo) | `/kickoff` |
| Novo módulo (bounded context) | `/new-module` |
| Novo agregado | `/new-aggregate` |
| Novo caso de uso de escrita | `/new-command` |
| Nova consulta | `/new-query` |
| Novo evento de domínio e seus efeitos | `/new-domain-event` |
| Integrar módulos (publicar e/ou consumir) | `/new-integration-event` |
| Nova invariante | `/new-business-rule` |
| Novo value object | `/new-value-object` |
| Mudança de banco | `/new-migration` |
| Registrar decisão | `/new-adr` |
| Módulo com event sourcing | `/event-sourced-module` |
| Revisar mudanças contra as regras | `/ddd-review` (ou subagente `ddd-reviewer`) |
| Validar antes de concluir | `/verify` |

## Mapa

```
src/API/Service.Kanban.Study.API/       host: Program.cs, Configuration/Modules/ModulesConfiguration.cs (único lugar que conhece os módulos)
src/BuildingBlocks/                        bases genéricas: Domain, Application, Infrastructure (pipeline, outbox, inbox, migrator), Testing
src/Modules/{Module}/                      Domain | Application | Infrastructure | IntegrationEvents | Tests/{UnitTests,ArchTests,IntegrationTests}
src/Modules/Catalog/                       módulo de EXEMPLO e referência de estilo
src/Tests/ArchTests/                       regras entre módulos
docs/adr | docs/conventions | docs/domain | docs/architecture
```

## Comandos

```bash
docker compose up -d                                   # PostgreSQL local
dotnet build                                           # Debug: avisos não quebram
dotnet build -c Release                                # critério de pronto: zero avisos
dotnet test --filter "FullyQualifiedName~ArchTests"    # arquitetura (rápido)
dotnet test --filter "FullyQualifiedName~UnitTests"
dotnet test --filter "FullyQualifiedName~IntegrationTests"   # precisa de Docker
dotnet run --project src/API/Service.Kanban.Study.API     # migra (Development) e sobe em http://localhost:5080
dotnet run --project src/API/Service.Kanban.Study.API -- migrate   # só migra
dotnet new mmddd-module -n {Module} --rootNamespace Service.Kanban.Study -o src/Modules/{Module}
dotnet new mmddd-module -n {Module} --rootNamespace Service.Kanban.Study --tenantScoped -o src/Modules/{Module}   # módulo por tenant (ADR 0033)
```

Um hook (`.claude/hooks/verify-architecture.sh`) roda build + testes de arquitetura quando você termina uma tarefa com `.cs`/`.csproj`/`.sql` alterados. Se ele devolver falhas, corrija antes de encerrar.

## Definição de pronto

Build Release sem avisos, testes de arquitetura + unitários + integração do módulo passando, migração criada se o banco mudou, `docs/domain` atualizado se o modelo mudou, ADR criado se alguma decisão mudou.
