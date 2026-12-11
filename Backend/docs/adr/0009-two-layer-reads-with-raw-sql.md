# 0009. Leituras em duas camadas com SQL puro sobre views

Origem: ADR 9 do repositório original. **Mantida** (Dapper + PostgreSQL no lugar de SQL Server).

## Status

Aceito

## Contexto

Com CQRS, a leitura não precisa de modelo de domínio.

## Decisão

- Consultas têm duas camadas: endpoint da API → `IQueryHandler` na Application.
- O handler usa `ISqlConnectionFactory` + **Dapper** com SQL escrito à mão em `const string` (raw string literal), lendo **views** `{schema}.v_*` criadas nas migrações.
- Aliases sempre com `nameof`: `product.price_amount AS "{nameof(ProductDetailsDto.PriceAmount)}"`.
- DTOs são `sealed class` com propriedades `init` (e `required` para strings).
- Nunca usar EF Core ou agregados na leitura.

## Consequências

- Desempenho e controle total do SQL; nenhum mapeamento entre camadas.
- Application fica acoplada ao SQL do próprio módulo (aceitável: é o read model dele).
- Views desacoplam a leitura das tabelas de escrita.
