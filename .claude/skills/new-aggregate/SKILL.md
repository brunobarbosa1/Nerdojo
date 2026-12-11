---
name: new-aggregate
description: Cria um aggregate root com id tipado, fábrica, regras, eventos de domínio, repositório, mapeamento EF Core, migração e testes de segurança de tenant, no estilo exato do projeto. Use ao modelar uma nova entidade principal ou agregado.
argument-hint: <Modulo> <Agregado>
---

# Novo agregado

Caminhos relativos a `Backend/`. Leia antes: `docs/conventions/domain-model.md`, `docs/conventions/infrastructure.md`, `docs/conventions/code-style.md`.
Modelo a copiar: os exemplos dessas convenções (`Tag`) e, quando existirem, os agregados de `src/Modules/Contas` e `src/Modules/Quadro`. Nomes em português com sufixo de padrão em inglês, sem comentários (ADR 0035).

## 0. Desenhe antes de codar

Escreva (e mostre ao usuário se houver dúvida) em `docs/domain/modules/{modulo}.md`:

- Invariantes que o agregado protege (cada uma vira uma `Rule`).
- Comandos (métodos públicos, verbos no infinitivo) e o evento que cada um gera.
- Estado mínimo necessário para proteger as invariantes (não modele campos só para tela).
- Fronteira: o que é entidade filha e o que é outro agregado (referenciado por id). Prefira agregados pequenos.

Se faltar clareza, use o subagente `domain-modeler`. Termos novos vão primeiro para `docs/domain/glossary.md`.

## 1. Domain: `src/Modules/{Modulo}/Domain/{Agregado}s/`

| Arquivo | Forma |
|---|---|
| `{Agregado}.cs` | aggregate root (`Tag` em `domain-model.md`) |
| `{Agregado}Id.cs` | id tipado (`TagId`) |
| `I{Agregado}Repository.cs` | `AdicionarAsync`, `ObterPorIdAsync` (`ITagRepository`) |
| `Events/{Agregado}{Fato}DomainEvent.cs` | `TagCriadaDomainEvent` |
| `Rules/{Invariante}Rule.cs` | use `/new-business-rule` |
| Value objects | use `/new-value-object` |
| Filhas | `{Filha}.cs` + `{Filha}Id.cs` |

Checklist do agregado: `sealed`; campos `_privados`; construtor privado vazio para o EF Core; construtor privado com estado que gera o evento de criação; `public {Agregado}Id Id { get; private set; }`; fábrica estática com nome de negócio (`Criar`); métodos: regras → estado → evento. Nada de `TenantId` no agregado (ADR 0033).

## 2. Infrastructure

- `{Modulo}Context.cs`: `public DbSet<{Agregado}> {Agregado}s => Set<{Agregado}>();`
- `Infrastructure/Domain/{Agregado}s/{Agregado}EntityTypeConfiguration.cs`: tabela snake_case no plural, campos por nome, VOs com `OwnsOne`, filhas com `OwnsMany`. Não mapeie `tenant_id`: o `ModuleDbContext` faz isso.
- `Infrastructure/Domain/{Agregado}s/{Agregado}Repository.cs` (`TagRepository` em `infrastructure.md`).
- Migração: `/new-migration` com tabela(s), `tenant_id` se o módulo for por tenant, índices únicos e a view `v_{agregado}s`.

Nada para registrar em DI: repositório e serviços de domínio são registrados por convenção.

## 3. Testes de segurança (módulo por tenant)

Em `src/Modules/{Modulo}/Tests/IntegrationTests/Seguranca/`, cubra o que `docs/conventions/testing.md` pede para cada agregado: leitura, alteração e referência a partir de outra conta, unicidade por conta e views filtradas. Não escreva testes unitários (ADR 0035).

## 4. Verificar

`/verify`. Depois: `/new-command` para cada caso de uso e `/new-query` para leituras.
