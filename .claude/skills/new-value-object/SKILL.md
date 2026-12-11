---
name: new-value-object
description: Cria um value object imutável (sealed record com construtor privado e fábrica que valida regras), seu mapeamento EF Core como owned type e testes. Use para substituir primitivos com significado de negócio (dinheiro, e-mail, período, código).
argument-hint: <Module> <ValueObject>
---

# Novo value object

Leia antes: `docs/conventions/domain-model.md` (seção Value object), ADR 0022.

1. Local: `Domain/{Aggregate}s/{Name}.cs` se só um agregado usa; `Domain/SharedKernel/{Name}.cs` se vários agregados do **mesmo** módulo usam. Nunca compartilhe VOs entre módulos (cada módulo tem o seu).
2. Forma — modelo `Domain/SharedKernel/Money.cs` / `Domain/Products/Sku.cs`:
   - `public sealed record {Name} : ValueObject` (não posicional);
   - construtor **privado** com um parâmetro por propriedade pública (mesmos nomes) — o EF Core usa esse construtor;
   - propriedades get-only;
   - fábrica `public static {Name} Of(...)` (ou nome de negócio) que chama `CheckRule` para cada regra e normaliza (trim, maiúsculas, arredondamento);
   - enumerações de negócio: `Value` string + instâncias `internal static` (modelo `ProductStatus.cs`).
3. Regras do VO: `/new-business-rule` (no mesmo diretório ou `SharedKernel`).
4. Mapeamento: no `EntityTypeConfiguration` do agregado, `OwnsOne<{Name}>("_campo", b => { b.Property(x => x.Prop).HasColumnName("campo_prop"); })`.
5. Teste unitário `{Name}Tests` (modelo `MoneyTests.cs`): regras quebradas e igualdade.
6. `/verify`.
