# Convenções: infraestrutura e banco

Referência viva: `src/Modules/{Contas,Quadro}/Infrastructure`. Nomes de schema, tabela, coluna e view em português (ADR 0035), sem comentários no SQL.

## Pastas

```
Infrastructure/
  {Modulo}Module.cs                         fachada (public sealed)
  {Modulo}Context.cs                        DbContext (internal sealed, herda ModuleDbContext)
  Configuration/
    {Modulo}Startup.cs                      Initialize / StopAsync / MigrationScripts
    {Modulo}CompositionRoot.cs
  Domain/{Agregado}s/
    {Agregado}EntityTypeConfiguration.cs    internal sealed
    {Agregado}Repository.cs                 internal sealed
  Database/Migrations/
    0001_criar_schema.sql                   só o CREATE SCHEMA
    0002_...sql
```

## DbContext

Um `DbSet` por aggregate root, como propriedade de expressão. Schema, conversão de ids tipados e escopo de tenant vêm do `ModuleDescriptor`:

```csharp
internal sealed class QuadroContext(DbContextOptions<QuadroContext> options, ModuleDescriptor module)
    : ModuleDbContext(options, module)
{
    public DbSet<Tag> Tags => Set<Tag>();
}
```

Dentro de `...Infrastructure` existe o namespace `...Infrastructure.Domain`; por isso, referências ao projeto Domain do módulo usam o nome completo.

## Mapeamento EF Core

- Tabela no plural, snake_case; colunas snake_case; o schema vem do `ModuleDbContext`.
- Campos privados mapeados por nome: `builder.Property<string>("_nome").HasColumnName("nome");`
- Value objects: `OwnsOne<Cor>("_cor", ...)`. Com uma propriedade só, a coluna leva o nome do campo (`cor`); com várias, `{campo}_{propriedade}`.
- Entidades filhas com tabela própria (`OwnsMany`) não são usadas em módulo tenant-scoped (ADR 0033, ajuste de 2026-12-11). Em módulo global: `OwnsMany<Filha>("_filhas", ...)`, FK `{agregado}_id`, chave `"Id"` mapeada por nome, `ValueGeneratedNever()`.
- Ids tipados: nada a configurar (conversão automática); sempre `ValueGeneratedNever()` na chave.
- Coleção de ids tipados numa coluna `uuid[]`: `builder.PrimitiveCollection<List<TagId>>("_tagIds").HasColumnName("tag_ids").HasColumnType("uuid[]").IsRequired().ElementType(id => id.HasConversion<TypedIdValueConverter<TagId>>())`. `Contains` sobre o campo vira `= ANY (tag_ids)` no SQL (`CartaoRepository.ObterComTagAsync`).
- `enum` de domínio: `HasConversion<string>()` com `HasMaxLength`, para gravar o nome e não o número.
- Texto que precisa de ordem byte a byte (a `Posicao`, ADR 0039): `UseCollation("C")` no mapeamento e `COLLATE "C"` na coluna.
- Campo privado numa consulta do repositório: `EF.Property<Coluna>(cartao, "_coluna")`; propriedade de um VO owned: `EF.Property<Posicao>(cartao, "_posicao").Valor`.
- Nada de lazy loading, navegação entre agregados ou `Include` de outro agregado.

## Repositório

```csharp
internal sealed class TagRepository(QuadroContext context) : ITagRepository
{
    public async Task AdicionarAsync(Tag tag, CancellationToken cancellationToken) =>
        await context.Tags.AddAsync(tag, cancellationToken);

    public async Task<Tag> ObterPorIdAsync(TagId tagId, CancellationToken cancellationToken) =>
        await context.Tags.FirstOrDefaultAsync(tag => tag.Id == tagId, cancellationToken)
            ?? throw new NotFoundException(nameof(Tag), tagId.Value);

    public void Remover(Tag tag) => context.Tags.Remove(tag);
}
```

## Migrações (SQL)

- Arquivo `NNNN_verbo_objeto.sql` em português (`0002_criar_tabela_tags.sql`), número sequencial por módulo. **Nunca edite um script já aplicado**: crie o próximo (ADR 0025). Em produção, a API usa um usuário que só lê e grava linhas; o acesso é dado a cada subida, então a migração não leva `GRANT` (ADR 0042).
- Sempre qualifique com o schema: `quadro.tags`.
- Cada tabela lida por consulta tem uma view `v_*` correspondente; consultas só leem views.
- `timestamptz` para datas, `uuid` para ids, `varchar(n)` com limite igual ao do validator.
- Índice único para toda unicidade de negócio (defesa contra corrida, além da regra de domínio).
- Mudou uma coluna lida por view? Recrie a view no mesmo script (`CREATE OR REPLACE VIEW`).
- Sem comentários `--` nem `/* */` (a guarda `SourceFiles_HaveNoComments` falha).

## Multi-tenancy (ADR 0033)

Vale para módulos com `{Modulo}Startup.IsTenantScoped = true` (hoje, o Quadro).

- **Domínio e aplicação não mencionam o tenant.** Não existe `TenantId` em agregado, comando, query nem DTO de entrada. O EF Core grava e filtra a coluna sozinho. Se um handler precisar do valor (raro), injete `ITenantContext`.
- **Toda tabela** do schema tem `tenant_id uuid NOT NULL` e um índice em `tenant_id`, inclusive as que seriam de entidades owned. Coleções pequenas de ids vão numa coluna `uuid[]` da tabela do dono, sem `OwnsMany` com tabela própria. O `ModuleDbContext` só mapeia `tenant_id` em entidades não owned.
- **Toda view `v_*`** termina com `WHERE tenant_id = current_setting('app.tenant_id')::uuid`.
- **Índices únicos de negócio** começam por `tenant_id`, como em `ux_tags_tenant_id_nome (tenant_id, lower(nome))`.
- **Query Dapper só lê views**, nunca tabelas. É o que garante o filtro na leitura.
- **Os commands de uma conta rodam um por vez.** O `UnitOfWork` abre a transação do command e pega `pg_advisory_xact_lock` com a chave `{schema}:{tenant}` antes do handler (ADR 0038). Não abra transações nem pegue travas em repositórios ou handlers. Quem espera essa trava segura uma conexão, então a API enfileira em memória as alterações de cada conta antes do pipeline (`docs/conventions/api.md`); um chamador que não passe pelo HTTP precisa de uma fila equivalente.
- **Não use `IgnoreQueryFilters()`**, a não ser em código de plataforma revisado e com ADR.
- ✅ `Seguranca/IsolamentoPorTenantTests` falha se uma tabela não tiver `tenant_id`, se um índice único não começar por `tenant_id` ou se uma view não filtrar por tenant.

Exemplo de tabela e view:

```sql
CREATE TABLE quadro.tags (
    id        uuid        PRIMARY KEY,
    tenant_id uuid        NOT NULL,
    nome      varchar(30) NOT NULL,
    cor       varchar(20) NOT NULL
);

CREATE INDEX ix_tags_tenant_id ON quadro.tags (tenant_id);
CREATE UNIQUE INDEX ux_tags_tenant_id_nome ON quadro.tags (tenant_id, lower(nome));

CREATE VIEW quadro.v_tags AS
SELECT id, nome, cor
FROM quadro.tags
WHERE tenant_id = current_setting('app.tenant_id')::uuid;
```
- **Pools por módulo** (ADR 0040): cada `{Modulo}Startup` declara `ModuleConnectionPools` com o máximo de conexões de escrita e de leitura. A soma de todos os módulos fica abaixo do `max_connections` do PostgreSQL; módulo novo refaz a conta.
