---
name: new-query
description: Cria uma consulta (read model) com SQL puro sobre views via Dapper, DTO e endpoint com permissão. Use para qualquer leitura de dados.
argument-hint: <Modulo> <Obter...>
---

# Nova consulta

Caminhos relativos a `Backend/`. Leia antes: `docs/conventions/application-layer.md` (seção Consulta), ADR 0009.

## 1. View

Existe uma view `{schema}.v_*` com as colunas necessárias? Se não, crie ou altere com `/new-migration` (`CREATE OR REPLACE VIEW`). Joins entre tabelas do **mesmo** módulo ficam na view. Dados de outro módulo **não** podem ser lidos (ADR 0034). Em módulo por tenant, a view termina com o filtro de `app.tenant_id` (ADR 0033).

## 2. Application: `src/Modules/{Modulo}/Application/{Agregado}s/Obter{Algo}/`

| Arquivo | Forma |
|---|---|
| `Obter{Algo}Query.cs` | `ObterTagsQuery` em `application-layer.md` |
| `Obter{Algo}QueryHandler.cs` | `ObterTagsQueryHandler` |
| `{Algo}Dto.cs` | `TagDto` |

- Item único: retorno `Dto?` (nulo = não encontrado). Lista: `IReadOnlyList<Dto>`.
- SQL em `const string` raw literal, `FROM {schema}.v_...`, alias `AS "{nameof(Dto.Prop)}"`, parâmetros Dapper, `CommandDefinition` com `cancellationToken`.
- Não use EF Core, repositórios nem agregados. Não receba `tenantId`.

## 3. API

Action `[HttpGet]` no controller do recurso: retorno `ActionResult<T>`, `NotFound()` quando a query devolve null, `[HasPermission(...)]`, `[ProducesResponseType<T>]`.

## 4. Testes de segurança

Uma view nova é coberta por `TenantIsolationAssertions.AssertEveryViewFiltersByTenantAsync`. Se a consulta é a leitura de um agregado, confira que existe o teste "leitura por outra conta não retorna nada" (`docs/conventions/testing.md`).

## 5. Verificar

`/verify`.
