# 0020. Outbox, Inbox e Internal Commands

Origem: README original §3.7 (Modules Integration) e §3.8 (Internal Processing). **Modernizada** (PostgreSQL, advisory lock, tentativas).

## Status

Substituído por [ADR 0034](0034-no-asynchronous-messaging.md)

## Contexto

Módulos não compartilham dados, então não há transação entre módulos. Precisamos de entrega e processamento confiáveis ("at-least-once").

## Decisão

Cada módulo tem três tabelas no seu schema, com as mesmas colunas (`id, type, data jsonb, processed_date, error, attempts`):

| Tabela | Quem escreve | Quem lê |
|---|---|---|
| `outbox_messages` | Unit of work, na mesma transação do comando (notificações de eventos de domínio) | `OutboxProcessor` → `INotificationHandler<T>` |
| `inbox_messages` | Assinatura do barramento (`InboxWriter`), id do evento como PK (idempotente) | `InboxProcessor` → `IIntegrationEventHandler<T>` |
| `internal_commands` | `ICommandsScheduler.EnqueueAsync` | `InternalCommandsProcessor` → pipeline de comandos |

- O estado **só** muda por comando: notification handlers e integration event handlers publicam eventos ou agendam internal commands, nunca alteram agregados.
- Internal commands são `internal sealed record ...Command(Guid Id, ...) : InternalCommandBase(Id)` e carregam todos os dados necessários (não há usuário no background).
- Processamento em background a cada 2 s (ADR 0024), ordem outbox → inbox → internal commands, lotes de 50.
- `pg_try_advisory_lock` por tabela garante um único processador por vez entre instâncias.
- Falha: `attempts + 1` e `error` gravados; após 3 tentativas a linha é fechada com o erro (dead letter consultável).

## Consequências

- Entrega e processamento pelo menos uma vez: handlers devem tolerar duplicidade.
- Consistência eventual dentro do módulo quando se usa internal command.
- Testes de integração rodam um ciclo explicitamente (`{Module}Startup.RunProcessingCycleAsync`).
