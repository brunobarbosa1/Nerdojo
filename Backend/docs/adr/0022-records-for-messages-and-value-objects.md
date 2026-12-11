# 0022. Records para mensagens imutáveis e value objects

Origem: nova (o original usava classes com igualdade por reflexão em `ValueObject` e propriedades get-only).

## Status

Aceito (ajustado por ADR 0034)

## Decisão

| Tipo | Forma |
|---|---|
| Comando, consulta | `public sealed record X(...) : CommandBase / CommandBase<T> / IQuery<T>` posicional |
| Internal command | `internal sealed record X(Guid Id, ...) : InternalCommandBase(Id)` |
| Evento de domínio | `public sealed record X(...) : DomainEventBase` posicional |
| Notificação | `internal sealed record X(XDomainEvent DomainEvent, Guid Id) : DomainNotificationBase<XDomainEvent>(DomainEvent, Id)` |
| Integration event | `public sealed record X(Guid Id, DateTime OccurredOn, ...) : IntegrationEvent(Id, OccurredOn)` |
| Value object | `public sealed record X : ValueObject`, **não posicional**, construtor privado, fábrica estática |
| Id tipado | `public sealed record XId : TypedIdValueBase` com construtor público `(Guid value)` |
| Entidade / agregado | `sealed class` (nunca record: identidade não é igualdade estrutural) |
| DTO de leitura | `sealed class` com `init` (Dapper) |

Imutável = campos readonly e setters ausentes ou `init` (verificado por teste de arquitetura).

## Consequências

- Igualdade estrutural sem reflexão; muito menos código.
- Cuidado: records com coleções comparam a referência da coleção. Value objects com listas precisam sobrescrever `Equals`.

## Ajustes posteriores

- [ADR 0034](0034-no-asynchronous-messaging.md): as linhas de internal command, notificação e integration event deixam de se aplicar.
