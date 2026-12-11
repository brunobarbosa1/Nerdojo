---
name: new-query
description: Cria uma consulta (read model) com SQL puro sobre views via Dapper, DTO, endpoint com permissão e teste. Use para qualquer leitura de dados.
argument-hint: <Module> <Get...>
---

# Nova consulta

Leia antes: `docs/conventions/application-layer.md` (seção Consulta), ADR 0009.

## 1. View

Existe uma view `{schema}.v_*` com as colunas necessárias? Se não, crie ou altere com `/new-migration` (`CREATE OR REPLACE VIEW`). Joins entre tabelas do **mesmo** módulo ficam na view. Dados de outro módulo **não** podem ser lidos: se a tela precisa, o módulo mantém uma cópia local alimentada por integration event (`/new-integration-event`).

## 2. Application — `src/Modules/{Module}/Application/{Aggregate}s/Get{Something}/`

| Arquivo | Modelo |
|---|---|
| `Get{Something}Query.cs` | `GetProductDetails/GetProductDetailsQuery.cs` |
| `Get{Something}QueryHandler.cs` | `GetProductDetails/GetProductDetailsQueryHandler.cs` |
| `{Something}Dto.cs` | `GetProductDetails/ProductDetailsDto.cs` |

- Item único: retorno `Dto?` (nulo = não encontrado). Lista: `IReadOnlyList<Dto>`; paginação com parâmetros `Page`/`PageSize` na query e `LIMIT/OFFSET` no SQL.
- SQL em `const string` raw literal, `FROM {schema}.v_...`, alias `AS "{nameof(Dto.Prop)}"`, parâmetros Dapper, `CommandDefinition` com `cancellationToken`.
- Não use EF Core, repositórios ou agregados.

## 3. API

Action `[HttpGet]` no controller do recurso (modelo `ProductsController.GetProductDetails`): retorno `ActionResult<T>`, `NotFound()` quando a query devolve null, `[HasPermission(...)]`, `[ProducesResponseType<T>]`.

## 4. Teste

O próprio teste de integração do comando relacionado lê pela query; para queries com filtros, adicione um teste com dados que distinguam o filtro.

## 5. Verificar

`/verify`.
