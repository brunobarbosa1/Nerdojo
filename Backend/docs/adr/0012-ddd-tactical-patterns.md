# 0012. Usar os padrões táticos de DDD

Origem: ADR 12 do repositório original. **Mantida.**

## Status

Aceito (ajustado por ADR 0034)

## Decisão

Blocos de construção (bases em `BuildingBlocks.Domain`):

| Padrão | Implementação |
|---|---|
| Aggregate root | `sealed class X : Entity, IAggregateRoot` |
| Entidade filha | `sealed class Y : Entity` sem membros públicos |
| Value object | `sealed record Z : ValueObject` com construtor privado e fábrica estática |
| Id tipado | `sealed record XId : TypedIdValueBase` |
| Evento de domínio | `sealed record XHappenedDomainEvent(...) : DomainEventBase` |
| Regra de negócio | `sealed class ...Rule : IBusinessRule` com construtor `internal` |
| Repositório | `interface IXRepository` no Domain, só para agregados |
| Serviço de domínio | interface no Domain, implementação na Application |

Agregados referenciam outros agregados **somente por id tipado**.

## Consequências

- Fronteiras de consistência explícitas: uma transação altera um agregado (preferencialmente).
- Exige familiaridade com DDD tático; a skill `/new-aggregate` e o módulo Catalog servem de referência.

## Ajustes posteriores

- [ADR 0034](0034-no-asynchronous-messaging.md): o módulo Catalog foi removido; a referência de estilo passa a ser os módulos Contas e Quadro.
