# 0010. Clean Architecture para escrita

Origem: ADR 10 do repositório original. **Mantida.**

## Status

Aceito

## Contexto

A lógica de domínio é complexa e precisa ficar isolada de infraestrutura e de HTTP.

## Decisão

Escrita usa quatro camadas: API → Application → Domain ← Infrastructure.

- Domain não depende de nada além de `BuildingBlocks.Domain` (nem de EF Core, Npgsql, Dapper, FluentValidation, Microsoft.Extensions, ASP.NET Core, JSON).
- Application depende de Domain e de abstrações; nunca de Infrastructure nem de EF Core.
- Infrastructure implementa repositórios e portas declaradas em Domain/Application.

Garantido por `ModuleArchitectureTestsBase` (regras de camada).

## Consequências

- Domínio testável sem banco; persistência ignorante (POCOs).
- Mais tipos e mapeamentos (configurações EF por campo privado).
