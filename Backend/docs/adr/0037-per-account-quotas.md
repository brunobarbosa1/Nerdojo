# 0037. Limitar a quantidade de tags e de cartões por conta

Data: 2026-12-11

## Status

Aceito

## Contexto

O cadastro é aberto e toda conta autenticada pode criar tags (e, a partir da B3, cartões) sem teto. Um script enche as tabelas do Quadro, e as leituras sem paginação (`GET /api/v1/tags`, `GET /api/v1/quadro`) crescem junto. A revisão de segurança da B2 apontou o problema; o plano não definia cota.

## Opções consideradas

1. **Cota como regra de domínio**: o agregado recusa a criação acima do limite. Prós: o limite é do negócio, vale para qualquer entrada e responde 409 com mensagem clara. Contras: uma contagem a mais por criação, e duas criações simultâneas podem passar uma unidade do limite.
2. **Rate limit por conta nas rotas autenticadas**: Prós: nenhuma mudança no domínio. Contras: só atrasa o enchimento, não o impede, e não limita o tamanho das leituras.
3. **Constraint no banco** (trigger com contagem): Prós: exato mesmo sob corrida. Contras: regra de negócio escondida no banco, contra o ADR 0018.

## Decisão

Cada conta tem no máximo **100 tags** e **1000 cartões**, como regra de domínio (opção 1).

- A regra fica no agregado: `QuadroPodeTerNoMaximo100TagsRule` em `Tag.Criar` (e a equivalente de 1000 cartões em `Cartao.Criar`, na B3).
- O handler lê a quantidade atual pelo repositório (`ITagRepository.ContarAsync`, já filtrado por tenant) e a passa para a fábrica.
- Acima do limite, a API responde 409 com a mensagem da regra.
- A contagem não é travada. Duas criações simultâneas podem passar o limite em uma unidade, e isso é aceito: a cota protege contra abuso, não é uma invariante exata.

## Consequências

- Uma conta não consegue mais encher as tabelas nem inflar as leituras sem paginação.
- Cada criação de tag ou de cartão faz uma contagem a mais.
- O teste de segurança `CriarTag_AlemDe100NaMesmaConta_Retorna409SemAfetarOutraConta` cobre a cota das tags; a B3 acrescenta o dos cartões.
- Se um dia o limite precisar variar por conta, ele sai da constante da regra e vira dado.
