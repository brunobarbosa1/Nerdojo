# Service.Kanban.Study

Backend do Kanban de Estudos: monólito modular em .NET 10 com DDD tático, CQRS e PostgreSQL, sem mensageria assíncrona (ADR 0034). Dois módulos: **Contas** (global) e **Quadro** (por tenant). Cada decisão está em `docs/adr/` (índice: `docs/adr/README.md`); o plano do projeto está em `../PLANO-KANBAN-ESTUDOS.md`.

Todos os caminhos abaixo são relativos a `Backend/`, e os comandos `dotnet` rodam aqui.

## Antes de escrever código

1. Leia a convenção da camada que vai tocar: `docs/conventions/{domain-model,application-layer,infrastructure,api,testing,code-style}.md`.
2. Use o skill da tarefa (tabela abaixo). Ele aponta o arquivo dos módulos Contas e Quadro que serve de modelo: copie a forma dele.
3. Termos de negócio vêm de `docs/domain/glossary.md`. Termo novo → adicione lá primeiro.

## Regras inegociáveis

- **Linguagem (ADR 0035):** domínio em português (módulos, agregados, propriedades, métodos de domínio, enums, regras, eventos, mensagens de erro, testes, rotas, schemas, tabelas, colunas, views), sem acento nem cedilha nos identificadores. Conceitos de arquitetura em inglês, como sufixo: `CriarCartaoCommand`, `CartaoMovidoDomainEvent`, `TituloDoCartaoNaoPodeSerVazioRule`, `ICartaoRepository`, `CartoesController`. `tenant_id` fica em inglês.
- **Sem comentários no código (ADR 0035):** nada de `//`, `/* */`, `///` ou `--` em `.cs`, `.sql`, `.sh`, `.props` e `.csproj`. Melhore o nome ou extraia um método; decisões vão para ADR. A guarda `SourceFiles_HaveNoComments` falha o build de testes.
- **Testes (ADR 0035):** só testes de segurança (lista na seção 4 do plano, em `Tests/IntegrationTests/Seguranca/`) e de arquitetura. Não crie testes unitários nem de integração de funcionalidade. Única exceção: `PosicaoTests` (ADR 0039).
- **Módulos não se conhecem (ADR 0034):** nenhum módulo referencia outro. Contas e Quadro compartilham só o `tenant_id`.
- Estado muda **só** por comando. Efeito de um evento de domínio em outro agregado do mesmo módulo: `IDomainEventHandler` na mesma transação (ADR 0021).
- Domínio: classes `sealed`, estado em campos `_privados`, construtores privados, fábrica estática com nome de negócio, métodos fazem **regras → estado → evento**, invariantes como `...Rule` + `CheckRule`. Sem dependências de infraestrutura. Outros agregados só por id tipado. (ADR 0011–0013, `docs/conventions/domain-model.md`)
- Handlers só orquestram: nada de regra de negócio, `SaveChanges`, validação de formato ou log manual. O pipeline faz. (ADR 0019)
- Leitura: Dapper + SQL sobre views `{schema}.v_*`, aliases com `nameof`. Nunca EF Core em consultas. (ADR 0009)
- Banco: schema por módulo, snake_case, migração SQL nova a cada mudança (nunca editar uma aplicada). (ADR 0018, 0025)
- API: controllers finos (`[ApiController]`, só a fachada do módulo) + `[HasPermission("{Modulo}.{Acao}")]` ou `[AllowAnonymous]` em toda action. Rotas em português, como no plano. (ADR 0005, 0026)
- Multi-tenant (Quadro, `IsTenantScoped = true`): o tenant vem **só** da claim `tenant_id`, nunca da rota ou do corpo. Agregados, comandos e queries não têm `TenantId`. Tabelas têm `tenant_id`, views filtram por `current_setting('app.tenant_id')`, índices únicos começam por `tenant_id`, e id de outra conta devolve 404. (ADR 0033, `docs/conventions/infrastructure.md`)
- **Nunca** enfraqueça um teste de arquitetura, `.editorconfig` ou regra de analyzer para o build passar. Corrija o código. Se a regra estiver errada, proponha um ADR (`/new-adr`) e pergunte.
- Desvio de qualquer ADR aceito exige um ADR novo **antes** do código.
- Ao fim de cada fase, rode o agente `security-reviewer` sobre o diff e corrija os bloqueantes antes de pedir aprovação.

## Skills

| Tarefa | Skill |
|---|---|
| Novo módulo (bounded context) | `/new-module` |
| Novo agregado | `/new-aggregate` |
| Novo caso de uso de escrita | `/new-command` |
| Nova consulta | `/new-query` |
| Novo evento de domínio e seus efeitos | `/new-domain-event` |
| Nova invariante | `/new-business-rule` |
| Novo value object | `/new-value-object` |
| Mudança de banco | `/new-migration` |
| Registrar decisão | `/new-adr` |
| Revisar mudanças contra as regras | `/ddd-review` (ou subagente `ddd-reviewer`) |
| Revisar segurança do diff | subagente `security-reviewer` |
| Validar antes de concluir | `/verify` |

## Mapa

```
src/API/Service.Kanban.Study.API/   host: Program.cs, Configuration/Modules/ModulesConfiguration.cs (único lugar que conhece os módulos)
src/BuildingBlocks/                  bases genéricas: Domain, Application, Infrastructure (pipeline, unit of work, migrator, tenancy), Testing
src/Modules/Contas/                  módulo global: Domain | Application | Infrastructure | Tests/{ArchTests,IntegrationTests}
src/Modules/Quadro/                  módulo por tenant, mesma forma; modelo do skill /new-module
src/Tests/ArchTests/                 regras entre módulos, da API e a guarda contra comentários
Dockerfile                           imagem da API; o compose fica na raiz do monorepo
requests.http                        todos os endpoints, em ordem de uso
docs/adr | docs/conventions | docs/domain | docs/architecture
```

## Comandos

```bash
(cd .. && cp -n .env.example .env)                     # uma vez: preencha a senha do banco (postgres) e a chave do JWT
(cd .. && docker compose up -d database mailpit)       # só o PostgreSQL e o Mailpit, para rodar a API com dotnet run
(cd .. && docker compose up -d --build)                # PostgreSQL + API em http://localhost:5080 (ADR 0040) + Mailpit em http://localhost:8025 (ADR 0041)
dotnet user-secrets set "Authentication:Jwt:SigningKey" "$(openssl rand -base64 48)" --project src/API/Service.Kanban.Study.API   # uma vez; sem a chave a API não sobe (ADR 0036)
dotnet build                                           # Debug: avisos não quebram
dotnet build -c Release                                # critério de pronto: zero avisos
dotnet test --filter "FullyQualifiedName~ArchTests"    # arquitetura (rápido)
dotnet test --filter "FullyQualifiedName~IntegrationTests"   # segurança, precisa de Docker
dotnet run --project src/API/Service.Kanban.Study.API     # migra (Development) e sobe em http://localhost:5080
dotnet run --project src/API/Service.Kanban.Study.API -- migrate   # só migra
```

Um hook (`../.claude/hooks/verify-architecture.sh`) roda build + testes de arquitetura quando você termina uma tarefa com `.cs`/`.csproj`/`.props`/`.sql`/`.slnx` alterados. Se ele devolver falhas, corrija antes de encerrar.

## Definição de pronto

Build Release sem avisos, testes de arquitetura e de segurança passando, migração criada se o banco mudou, `docs/domain` atualizado se o modelo mudou, ADR criado se alguma decisão mudou, e o `security-reviewer` sem bloqueantes no fim da fase.
