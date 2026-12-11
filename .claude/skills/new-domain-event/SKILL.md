---
name: new-domain-event
description: Cria um evento de domínio e, se precisar, o handler que aplica seu efeito em outro agregado do mesmo módulo, na mesma transação. Use quando algo que aconteceu no domínio precisa disparar outra mudança.
argument-hint: <Modulo> <Agregado><Fato>
---

# Novo evento de domínio e seus efeitos

Caminhos relativos a `Backend/`. Leia antes: ADR 0021 e 0034, `docs/conventions/application-layer.md` (seção Efeito de um evento de domínio).

## 1. O evento

`src/Modules/{Modulo}/Domain/{Agregado}s/Events/{Agregado}{Fato}DomainEvent.cs`, como o `TagExcluidaDomainEvent` de `domain-model.md`. Nome no particípio passado, em português. Levantado no fim do método do agregado com `AddDomainEvent(...)`.

## 2. Efeito

| Necessidade | Mecanismo |
|---|---|
| Nenhum efeito por enquanto | Só o evento |
| Outro agregado **do mesmo módulo** precisa mudar junto | `IDomainEventHandler<T>`: `internal sealed class {Fato}DomainEventHandler` em `Application/{Agregado}s/{Fato}/` |
| Outro módulo, e-mail ou sistema externo | Não existe mecanismo (ADR 0034). Pare e discuta com o usuário: exige reintroduzir o outbox ("Como reintroduzir" no ADR 0034) e um ADR novo |

O handler roda dentro do unit of work do comando, antes do `SaveChanges`: carrega os agregados pelo repositório e chama um método de cada um. Sem `SaveChanges`, sem regra de negócio no handler.

## 3. Verificar

`/verify`.
