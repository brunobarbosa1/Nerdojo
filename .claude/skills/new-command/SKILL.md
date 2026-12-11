---
name: new-command
description: Cria um caso de uso de escrita completo - comando, handler, validator, endpoint com permissão e teste de integração. Use para qualquer operação que altera estado.
argument-hint: <Module> <UseCase ex. ChangeProductPrice>
---

# Novo comando (caso de uso de escrita)

Leia antes: `docs/conventions/application-layer.md`, `docs/conventions/api.md`.

## 1. O domínio já suporta?

O comando deve chamar **um** método público de **um** agregado. Se o método não existe, crie-o primeiro no agregado (regras → estado → evento) com testes unitários (`/new-aggregate` passo 3). Se o caso de uso precisa alterar dois agregados: altere um, gere um evento, e altere o outro via notificação + internal command (`/new-domain-event`).

## 2. Application — `src/Modules/{Module}/Application/{Aggregate}s/{UseCase}/`

| Arquivo | Modelo |
|---|---|
| `{UseCase}Command.cs` | `CreateProduct/CreateProductCommand.cs` (com retorno) ou `ChangeProductPrice/ChangeProductPriceCommand.cs` (sem) |
| `{UseCase}CommandHandler.cs` | `ChangeProductPrice/ChangeProductPriceCommandHandler.cs` |
| `{UseCase}CommandValidator.cs` | `ChangeProductPrice/ChangeProductPriceCommandValidator.cs` |

- Comando: `public sealed record`, só primitivos (Guid, string, decimal, DateTime...). `CommandBase<Guid>` apenas para devolver id criado.
- Handler: `internal sealed class` com primary constructor; converte primitivos → VOs/ids; `GetByIdAsync` (lança 404 sozinho) ou fábrica + `AddAsync`; chama o método do agregado. **Sem** `SaveChanges`.
- Validator: formato apenas (NotEmpty, MaximumLength igual à coluna, faixas).
- Se o caso de uso precisa de usuário logado: injete `IExecutionContextAccessor` e use `UserId`.

## 3. API — `src/API/Service.Kanban.Study.API/Modules/{Module}/` (veja `docs/conventions/api.md`)

- `{Aggregate}s/{UseCase}Request.cs`: `public sealed record` (sem os ids que vêm da rota).
- Permissão em `{Module}Permissions.cs`: `public const string {UseCase} = "{Module}.{UseCase}";`
- Action no controller do recurso `{Aggregate}s/{Aggregate}sController.cs` (modelo `Products/ProductsController.ChangeProductPrice`; crie o controller se não existir, igual ao `ProductsController`): verbo/rota REST, `[HasPermission(...)]`, `[ProducesResponseType<T>]`, retorno `CreatedAtAction`/`NoContent`.

## 4. Teste de integração — `Tests/IntegrationTests/{Aggregate}s/{Aggregate}sTests.cs`

Modelo: `ProductsTests.cs`. Mínimo: caminho feliz verificado por uma Query, uma regra quebrada (`BusinessRuleAssertions.AssertBrokenRuleAsync`) e validação inválida (`InvalidCommandException`) se houver validator.

## 5. Verificar

`/verify`.
