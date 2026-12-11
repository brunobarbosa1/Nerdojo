# 0021. Eventos de domínio despachados no unit of work; notificações para efeitos fora da transação

Origem: README original §3.6 (unit of work despacha eventos) e implementação de `DomainEventsDispatcher`. **Mantida.**

## Status

Aceito (ajustado por ADR 0034)

## Decisão

Ao fazer commit, o unit of work:

1. coleta os eventos de domínio de todas as entidades rastreadas pelo DbContext;
2. executa os `IDomainEventHandler<T>` **na mesma transação** (consistência imediata dentro do módulo; use com parcimônia);
3. para cada evento que tem um tipo de notificação (`internal sealed record XNotification(XDomainEvent DomainEvent, Guid Id) : DomainNotificationBase<XDomainEvent>`), grava a notificação no **outbox**;
4. repete enquanto handlers gerarem novos eventos (máx. 10 rodadas);
5. `SaveChanges`.

Regras:

- No máximo **uma** notificação por evento de domínio (vários handlers por notificação são permitidos).
- A existência da notificação é o que faz o evento sair da transação. Sem notificação, o evento só alimenta handlers in-process.
- O id da notificação = id do evento de domínio = id do integration event publicado (deduplicação no inbox).

## Consequências

- Efeitos colaterais externos nunca acontecem se a transação falhar.
- Fácil de seguir: evento → notificação → handler(s), tudo por convenção de nomes.

## Ajustes posteriores

- [ADR 0034](0034-no-asynchronous-messaging.md): as notificações de domínio e o outbox saíram. O unit of work coleta os eventos, executa os `IDomainEventHandler<T>` na mesma transação (repetindo, no máximo 10 rodadas, enquanto surgirem eventos novos) e chama `SaveChanges`. Efeitos fora da transação exigem reintroduzir o outbox (ver a seção "Como reintroduzir" do 0034).
