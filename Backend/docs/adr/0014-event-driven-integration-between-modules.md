# 0014. Integração entre módulos por eventos (assíncrona)

Origem: ADR 14 do repositório original. **Mantida.**

## Status

Substituído por [ADR 0034](0034-no-asynchronous-messaging.md)

## Contexto

Módulos precisam se comunicar sem perder autonomia. Chamadas diretas são simples mas acoplam e bloqueiam.

## Decisão

- Módulos se comunicam **somente** por integration events publicados no `IEventsBus`.
- Um módulo só pode referenciar o projeto `IntegrationEvents` de outro módulo. Nunca Domain, Application ou Infrastructure de outro módulo (teste `Modules_DoNotDependOn_OtherModulesInternals`).
- Integration events são `sealed record ...IntegrationEvent(Guid Id, DateTime OccurredOn, ...)` com **tipos primitivos apenas**. São a linguagem publicada do bounded context: mude-os com cuidado (versione criando um novo evento).
- Chamada direta entre módulos só por exceção, com ADR.

## Consequências

- Consistência eventual entre módulos; sem transação distribuída.
- Fluxo completo: agregado → evento de domínio → notificação no outbox → handler publica integration event → inbox do outro módulo → handler agenda internal command (ADR 0020, 0021).
