# 0026. Autenticação JWT de qualquer provedor OIDC; autorização por permissões

Origem: README original §3.9 (IdentityServer4 + resource owner password + RBAC com permissões). **Modernizada.**

## Status

Aceito

## Contexto

O IdentityServer4 foi descontinuado (o sucessor, Duende, é comercial) e o fluxo resource owner password é desaconselhado. Identidade é um subdomínio genérico: não vale implementar.

## Decisão

- A API **valida** tokens JWT Bearer (`AddJwtBearer`, configurado por `Authentication:Schemes:Bearer`). Quem emite: Keycloak, Entra ID, Auth0 etc. Em desenvolvimento: `dotnet user-jwts`.
- Autorização por **permissões**, nunca por papéis (mantido do original): cada action de controller tem `[HasPermission("{Module}.{Action}")]`; a política exige o claim `permission` com aquele valor.
- `EnsureEveryEndpointRequiresPermission()` derruba a aplicação na inicialização se alguma action ou rota não tiver `[HasPermission]` nem `[AllowAnonymous]`.
- O id do usuário vem do claim `sub` (Guid) via `IExecutionContextAccessor`.

## Consequências

- Nenhum módulo de identidade no template; se o projeto precisar de cadastro próprio de usuários, isso vira um módulo (ex.: UserAccess) com ADR.
- Papéis → permissões são mapeados no provedor de identidade.
