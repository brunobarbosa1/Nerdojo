---
name: new-aggregate
description: Cria um aggregate root com id tipado, fábrica, regras, eventos de domínio, repositório, mapeamento EF Core, migração e testes unitários, no estilo exato do projeto. Use ao modelar uma nova entidade principal ou agregado.
argument-hint: <Module> <Aggregate>
---

# Novo agregado

Leia antes: `docs/conventions/domain-model.md`, `docs/conventions/infrastructure.md`.
Modelo a copiar: `src/Modules/Catalog/Domain/Products/` e `src/Modules/Catalog/Infrastructure/Domain/Products/`.

## 0. Desenhe antes de codar

Escreva (e mostre ao usuário se houver dúvida) em `docs/domain/modules/{module}.md`:

- Invariantes que o agregado protege (cada uma vira uma `Rule`).
- Comandos (métodos públicos) e o evento que cada um gera.
- Estado mínimo necessário para proteger as invariantes (não modele campos só para tela).
- Fronteira: o que é entidade filha vs. outro agregado (referenciado por id). Prefira agregados pequenos.

Se faltar clareza, use o subagente `domain-modeler`.

## 1. Domain — `src/Modules/{Module}/Domain/{Aggregate}s/`

| Arquivo | Modelo |
|---|---|
| `{Aggregate}.cs` | `Product.cs` |
| `{Aggregate}Id.cs` | `ProductId.cs` |
| `I{Aggregate}Repository.cs` | `IProductRepository.cs` |
| `Events/{Aggregate}{Fact}DomainEvent.cs` | `Events/ProductCreatedDomainEvent.cs` |
| `Rules/{Invariant}Rule.cs` | `Rules/ProductSkuMustBeUniqueRule.cs` (use `/new-business-rule`) |
| Value objects | `Sku.cs` (use `/new-value-object`) |
| Filhas | `PriceChange.cs` + `PriceChangeId.cs` |

Checklist do agregado: `sealed`; campos `_privados`; ctor privado vazio "Only for EF Core"; ctor privado com estado que gera o evento de criação; `public {Aggregate}Id Id { get; private set; }`; fábrica estática com nome de negócio; métodos: regras → estado → evento.

## 2. Infrastructure

- `{Module}Context.cs`: `public DbSet<{Aggregate}> {Aggregate}s => Set<{Aggregate}>();`
- `Infrastructure/Domain/{Aggregate}s/{Aggregate}EntityTypeConfiguration.cs` (modelo `ProductEntityTypeConfiguration.cs`): tabela snake_case plural, campos por nome, VOs com `OwnsOne`, filhas com `OwnsMany`.
- `Infrastructure/Domain/{Aggregate}s/{Aggregate}Repository.cs` (modelo `ProductRepository.cs`).
- Migração: `/new-migration` com tabela(s), índices únicos e view `v_{aggregate}s`.

Nada para registrar em DI: repositório e serviços de domínio são registrados por convenção.

## 3. Testes unitários — `src/Modules/{Module}/Tests/UnitTests/`

- `SeedWork/{Aggregate}Factory.cs` (modelo `ProductFactory.cs`): `Create(...)` com defaults e `CreateWithoutDomainEvents(...)`.
- `{Aggregate}s/{Aggregate}Tests.cs` (modelo `ProductTests.cs`): um teste de sucesso por método público (evento publicado) e um teste por regra (regra quebrada).

## 4. Verificar

`/verify`. Depois: `/new-command` para cada caso de uso e `/new-query` para leituras.
