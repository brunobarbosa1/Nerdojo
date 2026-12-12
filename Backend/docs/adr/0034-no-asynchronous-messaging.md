# 0034. Sem mensageria assíncrona

Data: 2026-12-11

Origem: poda do template mmddd 1.1.0 para o Kanban de Estudos (fase B0). **Nova.**

## Status

Aceito. Substitui [0014](0014-event-driven-integration-between-modules.md), [0015](0015-in-memory-events-bus.md), [0020](0020-outbox-inbox-internal-commands.md) e [0024](0024-background-processing-with-periodic-timer.md). Ajusta [0021](0021-domain-events-and-notifications.md) e, em pontos menores, 0004, 0007, 0012, 0016, 0017, 0018, 0019, 0022, 0023, 0025, 0031, 0032 e 0033.

## Contexto

O Kanban de Estudos tem dois módulos: Contas (global) e Quadro (por tenant). Eles não precisam conversar. Quando uma conta é criada, o quadro dela simplesmente começa vazio, e o único dado compartilhado é o `tenant_id`, que vem da claim do token.

O template trazia mensageria assíncrona completa: integration events, barramento em memória, outbox, inbox, internal commands, notificações de domínio, um processamento em background que consultava três tabelas por módulo a cada 2 segundos, e envio de e-mail. Nada disso teria uso. O custo seria código morto para manter, tabelas vazias em todo schema, um laço de polling rodando sem motivo e mais superfície para revisar.

## Opções consideradas

1. **Manter tudo.** Prós: pronto para quando o projeto crescer. Contras: código, tabelas e processamento sem uso, e regras de arquitetura protegendo conceitos que ninguém usa.
2. **Remover, preservando o padrão e registrando como reintroduzir.** Prós: só existe o que o projeto usa, e a arquitetura (fachada, CQRS, pipeline, eventos de domínio) fica intacta. Contras: se um dia houver integração entre módulos, é preciso trazer as peças de volta do template.

## Decisão

Não existe comunicação assíncrona entre módulos, e nenhum módulo depende de outro. **Eventos de domínio continuam**: o unit of work os despacha para `IDomainEventHandler<T>` síncronos, na mesma transação do comando, em rodadas (no máximo 10) enquanto os handlers gerarem novos eventos. Exemplo do projeto: `TagExcluidaDomainEvent` remove a tag dos cartões.

O que saiu:

| Peça | O que era | ADR que a criou |
|---|---|---|
| Integration events | `IntegrationEvent`, `IIntegrationEventHandler`, `IEventsBus` e o projeto `IntegrationEvents` de cada módulo | 0014 |
| Barramento | `InMemoryEventsBus` e `IntegrationEventsSubscriber` | 0015 |
| Outbox, inbox e internal commands | `Infrastructure/{Outbox,Inbox,InternalCommands}`, `ICommandsScheduler`, `InternalCommandBase`, as tabelas `outbox_messages`, `inbox_messages` e `internal_commands`, e `JsonSerialization` | 0020, 0023 |
| Processamento em background | `ModuleBackgroundProcessing`, `ModuleProcessingOptions`, `ProcessingLock`, `PendingMessage(s)` e a parte de processamento do `ModulesHostedService` | 0024 |
| Notificações de domínio | `IDomainEventNotification`, `DomainNotificationBase`, `INotificationHandler` e `DomainNotificationsRegistry` | 0021 |
| E-mail | `IEmailSender`, `EmailMessage` e `LoggingEmailSender` | — |

Regras de arquitetura:

- Saíram as que protegiam conceitos removidos: `IntegrationEvents_DoNotDependOn_ModuleInternals`, `IntegrationEvents_AreSealedImmutableAndNamedIntegrationEvent`, `IntegrationEventHandlers_AreInternalSealedAndNamedIntegrationEventHandler`, `InternalCommands_AreNotPublic`, `NotificationHandlers_AreInternalSealedAndNamedNotificationHandler` e `Notifications_AreInternalSealedAndNamedNotification`.
- Ficou mais rígida: `Modules_DoNotDependOn_OtherModulesInternals` virou `Modules_DoNotDependOn_OtherModules`. Antes, um módulo podia referenciar o projeto `IntegrationEvents` de outro; agora não pode referenciar nada de outro módulo.

### Outros itens do template removidos

| Item | Motivo |
|---|---|
| Skill `kickoff` | Fazia a descoberta de domínio e removia o Catalog. O domínio já está decidido no plano do projeto (seção 4) e o Catalog saiu nesta fase |
| Skill `event-sourced-module` e o ADR 0028 (event sourcing opcional com Marten) | Nenhum módulo usa event sourcing |
| Skill `new-integration-event` | Não há integração entre módulos |
| Template `mmddd-module` (`dotnet new mmddd-module`) | O esqueleto gerado trazia `IntegrationEvents` e as tabelas de mensageria. O skill `new-module` passa a copiar o esqueleto do módulo Quadro |
| Módulo de exemplo Catalog | Era só referência de estilo; os modelos passam a ser Contas e Quadro |

## Como reintroduzir

Tudo vem do template mmddd 1.1.0 em `~/dev/projects/mmddd-template`. Primeiro, gere uma cópia descartável com o namespace deste projeto, para não precisar renomear `CompanyName.ProjectName` à mão:

```bash
dotnet new mmddd -n Service.Kanban.Study --multitenant -o /tmp/mmddd-referencia
```

**Integração assíncrona entre módulos (0014, 0015, 0020, 0024):**

1. Escreva um ADR que substitua este, dizendo qual integração motivou a volta.
2. Copie de `/tmp/mmddd-referencia/src/BuildingBlocks`: `Application/IntegrationEvents/`, `Application/Commands/{ICommandsScheduler,InternalCommandBase}.cs`, `Application/Events/{IDomainEventNotification,DomainNotificationBase,INotificationHandler}.cs`, `Infrastructure/{EventBus,Inbox,Outbox,InternalCommands,Serialization}/`, `Infrastructure/Processing/{PendingMessage,PendingMessages,ProcessingLock}.cs`, `Infrastructure/Modules/{ModuleBackgroundProcessing,ModuleProcessingOptions}.cs` e `Infrastructure/DomainEventsDispatching/DomainNotificationsRegistry.cs`. Tire os comentários (ADR 0035).
3. Refaça a ligação comparando com a cópia: `ModuleStartupContext` (`EventsBus`, `ProcessingOptions`), `AddModuleInfrastructure` (parâmetro de eventos assinados e registros), `DomainEventsDispatcher` (notificação para o outbox), `UnitOfWork` e `CommandProcessingPipeline` (internal command processado), `ModuleDbContext` (mapeamento de outbox e internal commands), o `{Module}Startup` de cada módulo (assinaturas e background), `ModulesHostedService` e `Program.cs`.
4. Crie o projeto `IntegrationEvents` no módulo que publica, volte com `ModuleAssemblies.IntegrationEvents` e com as seis regras de arquitetura listadas acima, e troque `Modules_DoNotDependOn_OtherModules` pela versão que permite referenciar o `IntegrationEvents` de outro módulo.
5. Crie uma migration **nova** em cada módulo envolvido com as tabelas de mensageria (todas com `tenant_id`, ADR 0033). Nunca edite a `0001` já aplicada (ADR 0025).
6. Traga de volta o skill `new-integration-event` de `~/dev/projects/mmddd-template/content/solution/.claude/skills/`.

**Envio de e-mail:** copie `Application/Emails/` e `Infrastructure/Emails/LoggingEmailSender.cs`, e coloque o `EmailSender` de volta no `ModuleStartupContext` e no host.

**Event sourcing:** recupere o ADR 0028 e o skill `event-sourced-module` do template, e siga o skill num ADR novo.

**Descoberta de domínio guiada:** o skill `kickoff` está em `~/dev/projects/mmddd-template/content/solution/.claude/skills/kickoff/`. Antes de usar, remova o passo que apaga o Catalog.

## Consequências

- Menos código, nenhuma tabela de infraestrutura nos schemas e nenhum processamento em background.
- Efeitos colaterais de um evento de domínio acontecem na mesma transação ou não acontecem. Qualquer efeito fora da transação (e-mail, integração externa) vai exigir reintroduzir o outbox. Exceção: os e-mails de conta usam uma fila em memória interna do módulo Contas, com perda aceita ([ADR 0041](0041-transactional-email-and-account-recovery.md)).
- Os módulos ficam isolados por regra de arquitetura: Contas e Quadro compartilham só o `tenant_id`.
- Skills, convenções e o `Backend/CLAUDE.md` foram atualizados para não oferecer mais as peças removidas.
