---
name: new-value-object
description: Cria um value object imutável (sealed record com construtor privado e fábrica que valida regras) e seu mapeamento EF Core como owned type. Use para substituir primitivos com significado de negócio (cor, posição, e-mail, título).
argument-hint: <Modulo> <ValueObject>
---

# Novo value object

Caminhos relativos a `Backend/`. Leia antes: `docs/conventions/domain-model.md` (seção Value object), ADR 0022.

1. Local: `Domain/{Agregado}s/{Nome}.cs` se só um agregado usa; `Domain/SharedKernel/{Nome}.cs` se vários agregados do **mesmo** módulo usam. Nunca compartilhe VOs entre módulos.
2. Forma, como o `Cor` de `domain-model.md`:
   - `public sealed record {Nome} : ValueObject` (não posicional), nome em português;
   - construtor **privado** com um parâmetro por propriedade pública (mesmos nomes): o EF Core usa esse construtor;
   - propriedades get-only;
   - fábrica estática com nome de negócio (`Criar`) que chama `CheckRule` para cada regra e normaliza (trim, minúsculas);
   - enumerações de negócio com comportamento: `Valor` string + instâncias estáticas.
3. Regras do VO: `/new-business-rule`.
4. Mapeamento: no `EntityTypeConfiguration` do agregado, `OwnsOne<{Nome}>("_campo", b => { b.Property(x => x.Valor).HasColumnName("campo"); })`.
5. Não escreva teste unitário (ADR 0035).
6. `/verify`.
