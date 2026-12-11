---
name: new-integration-event
description: Integra dois módulos de forma assíncrona - publica um integration event no módulo de origem e consome no módulo de destino via inbox e internal command. Use sempre que um módulo precisar reagir a algo de outro módulo.
argument-hint: <ModuloOrigem> <Fact> -> <ModuloDestino>
---

# Integration event entre módulos

Leia antes: ADR 0014, 0015, 0020. Nunca referencie Domain/Application/Infrastructure de outro módulo.

## Lado publicador (módulo de origem)

1. Evento de domínio + notificação: `/new-domain-event`.
2. `src/Modules/{Origem}/IntegrationEvents/{Fact}IntegrationEvent.cs` — modelo `ProductCreatedIntegrationEvent.cs`:
   `public sealed record {Fact}IntegrationEvent(Guid Id, DateTime OccurredOn, ...primitivos...) : IntegrationEvent(Id, OccurredOn);`
   Só primitivos. Inclua os dados que consumidores precisam para não terem que consultar de volta.
3. Notification handler que publica — modelo `ProductCreatedNotificationHandler.cs` (id do evento = `notification.Id`).
4. Teste de integração: após `ProcessBackgroundWorkAsync()`, `EventsBus.GetLastPublished<{Fact}IntegrationEvent>()`.

## Lado consumidor (módulo de destino)

1. `ProjectReference` de `src/Modules/{Destino}/Application/...csproj` para `src/Modules/{Origem}/IntegrationEvents/...csproj` (somente esse projeto).
2. `{Destino}Startup.SubscribedIntegrationEvents`: adicione `typeof({Fact}IntegrationEvent)`.
3. Handler em `Application/IntegrationEventHandlers/{Fact}IntegrationEventHandler.cs`:

```csharp
internal sealed class {Fact}IntegrationEventHandler(ICommandsScheduler commandsScheduler)
    : IIntegrationEventHandler<{Fact}IntegrationEvent>
{
    public Task Handle({Fact}IntegrationEvent integrationEvent, CancellationToken cancellationToken) =>
        commandsScheduler.EnqueueAsync(new {Reaction}Command(Guid.NewGuid(), integrationEvent.X), cancellationToken);
}
```

4. Internal command `{Reaction}Command` + handler que altera o agregado do módulo de destino (`/new-domain-event` passo 4).
5. Testes:
   - Módulo de destino: teste a reação pelo comportamento do agregado (unitário) e o fluxo completo num **teste de integração de sistema** (`src/Tests/SystemIntegrationTests`, ver `docs/conventions/testing.md`): os dois módulos inicializados com o `InMemoryEventsBus` real, execute o comando na origem e verifique o efeito no destino com `Poller.AssertEventuallyAsync`.
   - Na primeira integração do projeto, crie o projeto `SystemIntegrationTests` (mesmo padrão dos IntegrationTests, com os scripts de migração de todos os módulos envolvidos).

## Documentar

Atualize `docs/domain/context-map.md` e os `docs/domain/modules/*.md` (publicados/consumidos).

## Verificar

`/verify` (o teste `Modules_DoNotDependOn_OtherModulesInternals` garante que só `IntegrationEvents` foi referenciado).
