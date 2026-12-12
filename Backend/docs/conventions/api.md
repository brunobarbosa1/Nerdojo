# Convenções: API

Referência viva: `src/API/Service.Kanban.Study.API/Modules/{Contas,Quadro}`. Rotas e nomes em português (ADR 0035), sem comentários no código.

## Estrutura

```
API/Modules/{Modulo}/
  {Modulo}Permissions.cs                 constantes "{Modulo}.{Acao}", ex.: "Quadro.Gerenciar"
  {Agregado}s/                           ex.: Tags/
    {Recurso}Controller.cs               ex.: TagsController, CartoesController
    {CasoDeUso}Request.cs                um arquivo por request (public sealed record)
```

## Controller

```csharp
[ApiController]
[Route("api/v1/tags")]
public sealed class TagsController(IQuadroModule quadroModule) : ControllerBase
{
    [HttpPost]
    [HasPermission(QuadroPermissions.Gerenciar)]
    [ProducesResponseType<Guid>(StatusCodes.Status201Created)]
    public async Task<IActionResult> CriarTag(CriarTagRequest request, CancellationToken cancellationToken)
    {
        var tagId = await quadroModule.ExecuteCommandAsync(
            new CriarTagCommand(request.Nome, request.Cor),
            cancellationToken);

        return Created($"api/v1/tags/{tagId}", tagId);
    }
}
```

Regras:

- Um controller por recurso; `public sealed class ...Controller : ControllerBase` com `[ApiController]`.
- Construtor primário recebendo **só** a fachada `I{Modulo}Module`. A exceção é o `ContasController`, que também recebe o `AccessTokenSession` para gravar e apagar o cookie de sessão (ADR 0036).
- ✅ `Controllers_RouteUnderApiV1` e `CommandsQueriesRequestsAndActions_DoNotReceiveTenantId`: toda rota de negócio começa por `api/v1/`, e nenhum command, query, request ou parâmetro de action se chama `TenantId`.
- Toda rota de negócio começa por `api/v1/` (decisão do usuário em 2026-12-11); `/health` e `/openapi` ficam fora do prefixo. Um `v2` só nasce com uma mudança incompatível, e as rotas `v1` continuam até o front migrar.
- Rotas em português, como na tabela da seção 4 do plano: `api/v1/contas/...`, `api/v1/quadro`, `api/v1/cartoes`, `api/v1/tags`. Ids na rota com constraint: `{id:guid}`.
- Verbos: `POST` cria (`201` com o id), `PUT {id}` altera (`204`), `POST {id}/{acao}` para ações de negócio que não são CRUD (`mover`), `DELETE {id}` exclui (`204`), `GET` lê (`ActionResult<T>`; `NotFound()` quando a query devolve null).
- **Toda** action: `[HasPermission({Modulo}Permissions.X)]` ou `[AllowAnonymous]`, nunca os dois (somando os atributos do controller). ✅ `ControllerActions_HavePermissionOrAllowAnonymous` e `ControllerActions_DoNotCombineAllowAnonymousWithPermission`; o host também não sobe sem isso (`EndpointsPermissionGuard`). Todas as rotas do plano exigem `QuadroPermissions.Gerenciar`. Anônimo só em cadastro, login, health e OpenAPI.
- Documente respostas com `[ProducesResponseType<T>(...)]`.
- `CancellationToken cancellationToken` como último parâmetro, repassado à fachada.
- Requests: `public sealed record {CasoDeUso}Request(...)` sem os ids que vêm da rota e **sem `tenantId`**: o tenant vem só da claim `tenant_id` (ADR 0033).
- A action não contém `if` de negócio, não acessa banco e não referencia Domain nem Infrastructure de módulo (✅ teste de arquitetura).
- Erros: deixe as exceções subirem. `ApplicationExceptionHandler` mapeia validação → 400, `TenantNotResolvedException` → 403, `NotFoundException` → 404, regra de negócio → 409, violação de índice único do PostgreSQL (23505, que o unit of work converte em `UniqueConstraintViolationException`; o serviço de credenciais do Contas lança a mesma exceção quando o Identity acusa e-mail duplicado) → 409 genérico e `BadHttpRequestException` do Kestrel → o status dela (413 para corpo grande), em Problem Details, sem nomes internos de classe ou de claim.
- Sem `try/catch` em action. Exceção que precisa de uma resposta própria numa rota só vira filtro de exceção na action (`[RespondeIgualSeOEmailJaTemConta]`, no cadastro).
- O 400 traz `errors` como objeto por campo, em camelCase (`{ "titulo": ["..."] }`), tanto para validação quanto para JSON malformado (`InvalidRequestResponse`). `title` e `detail` são em português.
- Rota anônima que aceita e-mail ou id de conta no corpo: `[LimitPerHour(n)]`, com o request implementando `IRateLimitedRequest`, além do limite por IP (ADR 0041).
- JSON que não cabe no request (tipo errado, GUID inválido, JSON truncado) responde 400 sem o texto da exceção: `AllowInputFormatterExceptionMessages = false` no `Program.cs`. O texto padrão traz o nome completo do tipo do request (`CorpoInvalidoTests`).
- ✅ `ControllerActions_DoNotEscapeTheControllerRoute`: nenhuma action usa rota começando por `/` ou `~/`, que ignoraria o prefixo `api/v1` do controller.
- O id de um registro novo é sempre gerado no servidor; requests de criação não têm campo de id.
- Falha transitória do banco (pool esgotado, conexão recusada) responde 503 com `Retry-After`, nunca 500 (`DatabaseAvailability`, ADR 0040).
- O IP do cliente só vem de `X-Forwarded-For` quando a conexão é de um endereço em `ReverseProxy:TrustedAddresses` (ADR 0040). Use `Connection.RemoteIpAddress`; nunca leia o header.
- `/openapi/v1.json` e a tela do Swagger em `/swagger` só existem em Development (ADR 0040).
- Todo 429 responde com Problem Details e `Retry-After` em segundos (`TooManyRequestsResponse`, no `OnRejected` do rate limiter).
- Campo obrigatório ausente chega nulo ao command e é recusado pelo validator, junto com os erros dos outros campos (`SuppressImplicitRequiredAttributeForNonNullableReferenceTypes` no `Program.cs`). Por isso todo campo de texto obrigatório precisa de `NotEmpty` no validator: sem ele, o nulo vira 500.
- Corpo da requisição: no máximo 64 KB em todas as rotas (`MaxRequestBodySize` do Kestrel, no `Program.cs`). Acima disso, 413. O `TestServer` ignora esse limite; `LimiteDeCorpoTests` sobe o Kestrel de verdade (`UseKestrel`).
- Rotas anônimas que recebem credenciais ou criam contas usam `[EnableRateLimiting(RateLimitPolicies.X)]` (ADR 0036).
- Alterações (tudo que não é `GET`, `HEAD` ou `OPTIONS`) de uma mesma conta passam uma por vez, com fila de 20; acima disso, 429 (`RateLimitPolicies.ConcurrencyPerAccount`, ADR 0038); leituras, 4 por vez com 20 em espera, e no máximo 40 na API inteira; a vaga dura até o fim da resposta (ADR 0040). É um limite global do rate limiter, então uma rota nova já entra sem atributo; por isso toda alteração de estado fica em `POST`, `PUT` ou `DELETE`, nunca em `GET`. Por isso `UseRateLimiter` vem depois de `UseAuthentication` no `Program.cs`: não inverta.
- Registro do módulo no host: `API/Configuration/Modules/ModulesConfiguration.cs`, o único arquivo que conhece a Infrastructure dos módulos. Controllers não precisam de registro.
