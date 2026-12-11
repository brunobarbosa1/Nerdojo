# 0015. Usar um barramento de eventos em memória

Origem: ADR 15 do repositório original. **Mantida** (instância injetável no lugar de singleton estático).

## Status

Substituído por [ADR 0034](0034-no-asynchronous-messaging.md)

## Contexto

Precisamos de publish/subscribe entre módulos. Brokers (RabbitMQ, Azure Service Bus) trazem recursos, mas também rede, operação e aprendizado.

## Decisão

`InMemoryEventsBus` (BuildingBlocks.Infrastructure), uma instância singleton no host, passada a cada módulo via `ModuleStartupContext`. O callback de assinatura **só grava no inbox** do módulo assinante; o processamento real acontece depois, na transação do assinante.

## Consequências

- Simples, sem infraestrutura extra.
- Confiabilidade vem de outbox + inbox (ADR 0020), não do barramento.
- Para extrair um módulo para outro processo, implemente `IEventsBus` sobre um broker. Os módulos não mudam.
