---
name: new-command
description: Cria um caso de uso de escrita completo - comando, handler, validator e endpoint com permissão, mais os testes de segurança que o caso de uso exigir. Use para qualquer operação que altera estado.
argument-hint: <Modulo> <CasoDeUso ex. MoverCartao>
---

# Novo comando (caso de uso de escrita)

Caminhos relativos a `Backend/`. Leia antes: `docs/conventions/application-layer.md`, `docs/conventions/api.md`. Nomes em português com sufixo em inglês, sem comentários (ADR 0035).

## 1. O domínio já suporta?

O comando chama **um** método público de **um** agregado. Se o método não existe, crie-o primeiro no agregado (regras → estado → evento). Se o caso de uso precisa alterar dois agregados do mesmo módulo, altere um, levante um evento e altere o outro num `IDomainEventHandler` na mesma transação (`/new-domain-event`). Outro módulo nunca (ADR 0034).

## 2. Application: `src/Modules/{Modulo}/Application/{Agregado}s/{CasoDeUso}/`

| Arquivo | Forma |
|---|---|
| `{CasoDeUso}Command.cs` | `CriarTagCommand` em `application-layer.md` |
| `{CasoDeUso}CommandHandler.cs` | `CriarTagCommandHandler` |
| `{CasoDeUso}CommandValidator.cs` | `CriarTagCommandValidator` |

- Comando: `public sealed record`, só primitivos (Guid, string, int...). `CommandBase<Guid>` apenas para devolver o id criado. **Sem `TenantId`** (ADR 0033).
- Handler: `internal sealed class` com primary constructor; converte primitivos em VOs e ids; `ObterPorIdAsync` (lança 404 sozinho, inclusive para id de outra conta) ou fábrica + `AdicionarAsync`; chama o método do agregado. **Sem** `SaveChanges`.
- Validator: formato apenas (NotEmpty, MaximumLength igual à coluna, faixas), mensagens em português.
- Precisa do usuário logado? Injete `IExecutionContextAccessor` e use `UserId`.

## 3. API: `src/API/Service.Kanban.Study.API/Modules/{Modulo}/`

- `{Agregado}s/{CasoDeUso}Request.cs`: `public sealed record`, sem os ids que vêm da rota e sem `tenantId`.
- Permissão em `{Modulo}Permissions.cs`: `public const string {Acao} = "{Modulo}.{Acao}";`
- Action no controller do recurso (`{Recurso}Controller.cs`; crie-o se não existir, como o `TagsController` de `api.md`): verbo e rota em português como na seção 4 do plano, `[HasPermission(...)]`, `[ProducesResponseType<T>]`, retorno `201` com id ou `204`.

## 4. Testes de segurança

Se o caso de uso recebe id de agregado ou de referência (tag, vizinho), cubra em `Tests/IntegrationTests/Seguranca/` que um id de outra conta devolve `NotFoundException`. Confira a lista da seção 4 do plano. Não escreva teste de funcionalidade (ADR 0035).

## 5. Verificar

`/verify`.
