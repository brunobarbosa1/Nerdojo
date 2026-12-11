---
name: new-business-rule
description: Cria uma invariante de negócio como classe Rule e a aplica no agregado ou value object com CheckRule. Use quando surgir uma regra que nunca pode ser violada.
argument-hint: <Modulo> <InvarianteRule>
---

# Nova regra de negócio

Caminhos relativos a `Backend/`. Leia antes: ADR 0013, `docs/conventions/domain-model.md` (seção Regra de negócio).

1. É invariante de negócio ou formato de entrada? Formato (obrigatório, tamanho, regex simples de entrada) vai para o validator do comando. Invariante (vale sempre, independe de quem chama) vira Rule. Na dúvida, Rule.
2. Arquivo `src/Modules/{Modulo}/Domain/{Agregado}s/Rules/{Invariante}Rule.cs`, como o `NomeDaTagDeveSerUnicoNoQuadroRule` de `domain-model.md`:
   - `public sealed class`, nome em português em forma de afirmação (`...DeveSer...`, `...NaoPodeSer...`), sufixo `Rule`;
   - campos `private readonly` com tudo que precisa; construtor **`internal`**;
   - `Message` em português, pronta para o usuário, com o dado relevante;
   - `IsBroken()` sem efeitos colaterais.
   - Precisa de dado externo (unicidade, contagem)? Receba uma interface de serviço de domínio (ex.: `IVerificadorDeNomeDeTag`) e implemente-a na Application com Dapper sobre a view do módulo.
3. Aplique com `CheckRule(new XRule(...))` **no início** do método do agregado (ou na fábrica do VO), antes de mudar estado.
4. Adicione a invariante em `docs/domain/modules/{modulo}.md`.
5. Não escreva teste unitário (ADR 0035).
6. `/verify`.
