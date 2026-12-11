---
name: new-domain-event
description: Cria um evento de domínio e decide e implementa seus efeitos - handler na mesma transação, notificação via outbox, integration event e/ou internal command. Use quando algo que aconteceu no domínio precisa disparar outra ação.
argument-hint: <Module> <Aggregate><Fact>
---

# Novo evento de domínio e seus efeitos

Leia antes: ADR 0020 e 0021, `docs/conventions/application-layer.md` (seções Efeitos de eventos e Internal command).

## 1. O evento

`src/Modules/{Module}/Domain/{Aggregate}s/Events/{Aggregate}{Fact}DomainEvent.cs` — modelo `ProductCreatedDomainEvent.cs`. Nome no passado. Levantado no fim do método do agregado com `AddDomainEvent(...)`. Teste unitário com `AssertPublishedDomainEvent<T>`.

## 2. Escolha o efeito

| Necessidade | Mecanismo |
|---|---|
| Algo **no mesmo módulo** que precisa ser consistente **na mesma transação** (raro) | `IDomainEventHandler<T>`: `internal sealed class {Fact}DomainEventHandler` em `Application/{Aggregate}s/{Fact}/` |
| Algo no mesmo módulo que pode ser **eventual** (outro agregado, e-mail, cálculo) | Notificação + handler que agenda **internal command** |
| **Outros módulos** precisam saber | Notificação + handler que publica **integration event** (`/new-integration-event`) |

## 3. Notificação (para os dois últimos casos)

`Application/{Aggregate}s/{Fact}/{Fact}Notification.cs` — modelo `ProductCreated/ProductCreatedNotification.cs`. Uma por evento.

Handlers (um por responsabilidade), modelo `ProductCreatedNotificationHandler.cs` (publica) e `ProductCreatedEmailNotificationHandler.cs` (agenda):

- publicar: `eventsBus.Publish(new XIntegrationEvent(notification.Id, domainEvent.OccurredOn, ...))`
- agendar: `commandsScheduler.EnqueueAsync(new XCommand(Guid.NewGuid(), ...))`

## 4. Internal command (se agendou)

`Application/{Aggregate}s/{InternalUseCase}/` — modelo `SendProductCreatedEmail/`. `internal sealed record ...Command(Guid Id, ...) : InternalCommandBase(Id)` com todos os dados necessários + handler normal (pode carregar e alterar um agregado).

## 5. Teste de integração

Execute o comando que gera o evento, `await ProcessBackgroundWorkAsync();`, verifique o efeito (`EventsBus.GetLastPublished<T>()`, estado via query, mock). Modelo: `CreateProduct_AfterBackgroundProcessing_PublishesIntegrationEventAndSendsEmail`.

## 6. Verificar

`/verify`.
