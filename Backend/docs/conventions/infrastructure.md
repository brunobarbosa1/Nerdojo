# Convenções: infraestrutura e banco

Referência viva: `src/Modules/Catalog/Infrastructure`.

## Pastas

```
Infrastructure/
  {Module}Module.cs                         fachada (public sealed)
  {Module}Context.cs                        DbContext (internal sealed, herda ModuleDbContext)
  Configuration/
    {Module}Startup.cs                      Initialize / StopAsync / MigrationScripts / RunProcessingCycleAsync
    {Module}CompositionRoot.cs
  Domain/{Aggregate}s/
    {Aggregate}EntityTypeConfiguration.cs   internal sealed
    {Aggregate}Repository.cs                internal sealed
  Database/Migrations/
    0001_create_module_infrastructure.sql   schema + outbox/inbox/internal_commands
    0002_...sql
```

## DbContext

Um `DbSet` por aggregate root, como propriedade de expressão. Schema, conversão de ids tipados e escopo de tenant vêm do `ModuleDescriptor`:

```csharp
internal sealed class CatalogContext(DbContextOptions<CatalogContext> options, ModuleDescriptor module)
    : ModuleDbContext(options, module)
{
    public DbSet<Product> Products => Set<Product>();
}
```

> Dentro de `...Infrastructure` existe o namespace `...Infrastructure.Domain`; por isso referências ao projeto Domain do módulo usam o nome completo.

## Mapeamento EF Core

- Tabela no plural, snake_case; colunas snake_case; schema vem do `ModuleDbContext`.
- Campos privados mapeados por nome: `builder.Property<string>("_name").HasColumnName("name");`
- Value objects: `OwnsOne<Money>("_price", ...)` com colunas `{campo}_{propriedade}`.
- Entidades filhas: `OwnsMany<PriceChange>("_priceChanges", ...)` com tabela própria, FK `{agregado}_id`, chave `"Id"` mapeada por nome, `ValueGeneratedNever()`.
- Ids tipados: nada a configurar (conversão automática); sempre `ValueGeneratedNever()` na chave.
- Nada de lazy loading, navegação entre agregados ou `Include` de outro agregado.

## Repositório

```csharp
internal sealed class ProductRepository(CatalogContext context) : IProductRepository
{
    public async Task AddAsync(Product product, CancellationToken cancellationToken) =>
        await context.Products.AddAsync(product, cancellationToken);

    public async Task<Product> GetByIdAsync(ProductId productId, CancellationToken cancellationToken) =>
        await context.Products.FirstOrDefaultAsync(product => product.Id == productId, cancellationToken)
            ?? throw new NotFoundException(nameof(Product), productId.Value);
}
```

## Migrações (SQL)

- Arquivo `NNNN_verbo_objeto.sql`, número sequencial por módulo, **nunca edite um já aplicado**.
- Sempre qualifique com o schema: `catalog.products`.
- Cada tabela lida por consulta tem uma view `v_*` correspondente; consultas só leem views.
- `timestamptz` para datas, `numeric(18,2)` para dinheiro, `uuid` para ids, `varchar(n)` com limite igual ao do validator.
- Índice único para toda unicidade de negócio (defesa contra corrida além da regra de domínio).
- Mudou uma coluna lida por view? Recrie a view no mesmo script (`CREATE OR REPLACE VIEW`).

## Multi-tenancy (ADR 0033)

Vale para módulos com `{Module}Startup.IsTenantScoped = true`.

- **Domínio e aplicação não mencionam o tenant.** Não existe `TenantId` em agregado, comando, query nem DTO de entrada. O EF Core grava e filtra a coluna sozinho. Se um handler precisar do valor (raro), injete `ITenantContext`.
- **Toda tabela de agregado e de entidade filha não owned** tem `tenant_id uuid NOT NULL` e um índice em `tenant_id`.
- **Toda view `v_*`** termina com `WHERE tenant_id = current_setting('app.tenant_id')::uuid`. Se a view ler uma tabela owned sem `tenant_id`, faça join com a tabela do dono e filtre por ela.
- **Índices únicos de negócio** começam por `tenant_id`, como em `ux_products_tenant_id_sku (tenant_id, sku)`.
- **Query Dapper só lê views**, nunca tabelas. É o que garante o filtro na leitura.
- **Não use `IgnoreQueryFilters()`**, a não ser em código de plataforma revisado e com ADR.
- Referência: `0003_make_products_tenant_scoped.sql` do Catalog (gerado com `--multitenant`).
