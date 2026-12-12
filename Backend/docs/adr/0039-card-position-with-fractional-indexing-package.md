# 0039. Posição do cartão por fractional indexing, com o pacote FractionalIndexing

Data: 2026-12-11

## Status

Proposto (o pacote foi escolhido pelo usuário em 2026-12-11; tamanho máximo, collation e forma do value object aguardam a aprovação da B3)

## Contexto

O plano (seção 4) define `Posicao` como um value object de fractional indexing: um texto ordenável que permite pôr um cartão entre dois vizinhos gravando só o cartão movido, com rebalanceamento da coluna quando o espaço entre duas posições acaba. Faltava decidir quem gera as chaves, como elas são comparadas no banco e o que significa "o espaço acabar".

## Opções consideradas

1. **Pacote NuGet `FractionalIndexing` 1.0.1**, embrulhado pelo value object. Prós: é a porta do algoritmo de referência (rocicorp), domínio público (CC0), sem dependências, `netstandard2.0`, código pequeno e lido antes de adotar; segue a regra do projeto de preferir biblioteca a código próprio. Contras: o projeto de domínio do Quadro ganha uma dependência de terceiros, de um mantenedor só e com a última versão de 2024.
2. **Implementação própria do algoritmo** no domínio. Prós: nenhuma dependência. Contras: cerca de 150 linhas de aritmética de base 62 sem testes unitários (ADR 0035), em que um erro embaralha a ordem dos cartões.
3. **Posição numérica com intervalo** (1000, 2000, ...). Prós: simples. Contras: o plano já decidiu por fractional indexing, e o intervalo numérico acaba bem mais cedo.

## Decisão

`Posicao` embrulha o pacote `FractionalIndexing` (opção 1). Só o value object conhece o pacote.

- `Posicao.Entre(anterior, proxima)` gera a chave entre duas vizinhas; `null` significa começo ou fim da coluna. O cartão novo entra com `Posicao.Entre(ultima, null)`.
- As chaves são base 62 (`0-9A-Za-z`) e só ordenam certo em comparação ordinal. A coluna `quadro.cartoes.posicao` é `varchar(50) COLLATE "C"`, e o domínio compara com `string.CompareOrdinal`.
- "O espaço acabou" quer dizer que a chave entre as vizinhas passaria de `Posicao.TamanhoMaximo` (50 caracteres). `Posicao.HaEspacoEntre` responde isso, e `Posicao.Distribuir(quantidade)` devolve chaves novas e curtas para a coluna inteira. Quem chama o rebalanceamento é o mover, na B4.
- `Posicao.Entre` nunca devolve uma chave fora do limite nem aceita vizinhas fora de ordem: as duas situações são regras (`PosicaoDeveCaberEntreAsVizinhasRule`, `PosicaoAnteriorDeveVirAntesDaProximaRule`) e viram 409, não erro do banco ou do pacote.
- Não há índice único em posição. A trava por conta (ADR 0038) impede que dois commands da mesma conta leiam a mesma última posição, e a leitura ordena por `(posicao, id)`.

Medidas feitas antes de fixar o limite (experimento descartável, fora do repositório):

- criar no fim: 5000 cartões seguidos chegam a chaves de 4 caracteres;
- inserir sempre no mesmo intervalo: a chave cresce 1 caractere a cada 5 ou 6 inserções, então o limite de 50 é atingido depois de cerca de 240 inserções no mesmo ponto;
- `Distribuir(1000)`: 1000 chaves distintas e ordenadas, com no máximo 3 caracteres.

## Consequências

- Mover um cartão grava só esse cartão, e o rebalanceamento é raro.
- O domínio do Quadro depende de um pacote de terceiros. Se ele for abandonado ou tiver problema, o algoritmo cabe num arquivo e pode ser trazido para dentro do value object sem mudar quem o usa nem os dados gravados.
- Toda consulta que ordena cartões precisa usar a coluna `posicao` (collation `"C"`); ordenar em memória com comparação de cultura dá a ordem errada.
- `HaEspacoEntre` e `Distribuir` ficam sem uso em produção até a B4.
