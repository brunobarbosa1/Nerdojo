# Convenções: API

Referência viva: `src/API/Service.Kanban.Study.API/Modules/Catalog`.

## Estrutura

```
API/Modules/{Module}/
  {Module}Permissions.cs                 constantes "{Module}.{Action}"
  {Aggregate}s/                          ex.: Products/
    {Aggregate}sController.cs            ex.: ProductsController
    {UseCase}Request.cs                  um arquivo por request (public sealed record)
```

## Controller

```csharp
[ApiController]
[Route("api/catalog/products")]
public sealed class ProductsController(ICatalogModule catalogModule) : ControllerBase
{
    [HttpPost]
    [HasPermission(CatalogPermissions.CreateProduct)]
    [ProducesResponseType<Guid>(StatusCodes.Status201Created)]
    public async Task<IActionResult> CreateProduct(CreateProductRequest request, CancellationToken cancellationToken)
    {
        var productId = await catalogModule.ExecuteCommandAsync(
            new CreateProductCommand(request.Sku, request.Name, request.PriceAmount, request.PriceCurrency),
            cancellationToken);

        return CreatedAtAction(nameof(GetProductDetails), new { productId }, productId);
    }
}
```

Regras:

- Um controller por agregado/recurso; `public sealed class ...Controller : ControllerBase` com `[ApiController]`.
- Construtor primário recebendo **só** a fachada `I{Module}Module`.
- Rota na classe: `api/{module}/{recurso-no-plural}` em kebab-case. Ids na rota com constraint: `{productId:guid}`.
- Verbos: `POST` cria (`CreatedAtAction` + id), `PUT {id}/algo` altera um aspecto (`NoContent`), `POST {id}/{ação}` para ações de negócio que não são CRUD (`discontinue`), `GET` lê (`ActionResult<T>`; `NotFound()` quando a query devolve null).
- **Toda** action: `[HasPermission({Module}Permissions.X)]` ou `[AllowAnonymous]`. O host não sobe sem isso.
- Documente respostas com `[ProducesResponseType<T>(...)]`.
- `CancellationToken cancellationToken` como último parâmetro, repassado à fachada.
- Requests: `public sealed record {UseCase}Request(...)` sem os ids que vêm da rota.
- Action não contém `if` de negócio, não acessa banco, não referencia Domain nem Infrastructure de módulo (✅ teste de arquitetura).
- Erros: deixe as exceções subirem; `ApplicationExceptionHandler` mapeia 400/404/409 em Problem Details.
- Registro do módulo no host: `API/Configuration/Modules/ModulesConfiguration.cs` (único arquivo que conhece Infrastructure dos módulos). Controllers não precisam de registro.
