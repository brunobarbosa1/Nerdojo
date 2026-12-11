---
name: new-business-rule
description: Cria uma invariante de negócio como classe Rule e a aplica no agregado ou value object com CheckRule, com teste unitário. Use quando surgir uma regra que nunca pode ser violada.
argument-hint: <Module> <InvariantRule>
---

# Nova regra de negócio

Leia antes: ADR 0013, `docs/conventions/domain-model.md` (seção Regra de negócio).

1. É invariante de negócio ou formato de entrada? Formato (obrigatório, tamanho, regex simples de entrada) → validator do comando. Invariante (vale sempre, independe de quem chama) → Rule. Na dúvida, Rule.
2. Arquivo `src/Modules/{Module}/Domain/{Aggregate}s/Rules/{Invariant}Rule.cs` — modelo `ProductSkuMustBeUniqueRule.cs`:
   - `public sealed class`, nome afirmativo ("XMustY", "XCannotY"), sufixo `Rule`;
   - campos `private readonly` com tudo que precisa; construtor **`internal`**;
   - `Message` em inglês, clara, com o dado relevante;
   - `IsBroken()` sem efeitos colaterais.
   - Precisa de dado externo (unicidade, contagem)? Receba uma interface de serviço de domínio (ex.: `ISkuUniquenessChecker`) e implemente-a na Application com Dapper (modelo `SkuUniquenessChecker.cs`).
3. Aplique com `CheckRule(new XRule(...))` **no início** do método do agregado (ou na fábrica do VO), antes de mudar estado.
4. Teste unitário: `AssertBrokenRule<XRule>(() => ...)` no `{Aggregate}Tests`.
5. Adicione a invariante em `docs/domain/modules/{module}.md`.
6. `/verify`.
