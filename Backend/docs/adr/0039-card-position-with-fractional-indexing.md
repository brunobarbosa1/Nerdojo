# 0039. Posição do cartão por fractional indexing, com implementação própria

Data: 2026-12-11

## Status

Aceito (aprovado pelo usuário em 2026-12-12). Ajusta o [0035](0035-portuguese-domain-language-no-comments-and-security-tests.md) com uma exceção: o teste da `Posicao`.

## Contexto

O plano (seção 4) define `Posicao` como um value object de fractional indexing: um texto ordenável que permite pôr um cartão entre dois vizinhos gravando só o cartão movido, com rebalanceamento da coluna quando o espaço entre duas posições acaba. Faltava decidir quem gera as chaves, como elas são comparadas no banco e o que significa "o espaço acabar".

## Opções consideradas

1. **Pacote NuGet `FractionalIndexing` 1.0.1**, embrulhado pelo value object. Prós: porta do algoritmo de referência, sem dependências. Contras: um mantenedor só, poucos downloads e nenhuma atualização desde 2024. Recusado pelo usuário por isso.
2. **Implementação própria do algoritmo** (artigo de David Greenspan, "Implementing Fractional Indexing") dentro do value object. Prós: nenhuma dependência nova no domínio. Contras: aritmética de base 62 em que um erro embaralha a ordem dos cartões, então precisa de teste.
3. **Posição numérica com intervalo** (1000, 2000, ...). Prós: simples. Contras: o plano já decidiu por fractional indexing, e o intervalo numérico acaba bem mais cedo.

## Decisão

O algoritmo fica dentro de `Posicao` (opção 2), sem dependência nova.

- Uma chave tem uma parte inteira de tamanho variável, cujo primeiro caractere diz quantos dígitos ela tem (`a0`, `b00`, `Zz`), e uma parte fracionária opcional. Criar no começo ou no fim soma ou subtrai 1 da parte inteira; inserir no meio divide a fração.
- `Posicao.Entre(anterior, proxima)` gera a chave entre duas vizinhas; `null` significa começo ou fim da coluna. O cartão novo entra com `Posicao.Entre(ultima, null)`.
- As chaves são base 62 (`0-9A-Za-z`) e só ordenam certo em comparação ordinal. A coluna `quadro.cartoes.posicao` é `varchar(50) COLLATE "C"`, e o domínio compara com `string.CompareOrdinal`.
- "O espaço acabou" quer dizer que a chave entre as vizinhas passaria de `Posicao.TamanhoMaximo` (50 caracteres). `Posicao.HaEspacoEntre` responde isso, e `Posicao.Distribuir(quantidade)` devolve chaves novas e curtas para a coluna inteira. Quem chama o rebalanceamento é o mover, na B4.
- `Posicao.Entre` nunca devolve uma chave fora do limite nem aceita vizinhas fora de ordem: as duas situações são regras (`PosicaoDeveCaberEntreAsVizinhasRule`, `PosicaoAnteriorDeveVirAntesDaProximaRule`) e viram 409, não erro do banco.
- O esgotamento da parte inteira (prefixos `z` e `A`) não tem tratamento: exigiria cerca de 62^26 inserções numa coluna limitada a 1000 cartões.
- Não há índice único em posição. A trava por conta (ADR 0038) impede que dois commands da mesma conta leiam a mesma última posição, e a leitura ordena por `(posicao, id)`.
- **Exceção à regra de só testes de segurança e de arquitetura (ADR 0035), aprovada pelo usuário:** um único arquivo, `Quadro/Tests/IntegrationTests/Dominio/PosicaoTests.cs`, com milhares de inserções aleatórias (início, meio e fim), garantindo ordem, unicidade e no máximo 50 caracteres, com rebalanceamento. A exceção vale só para a `Posicao`; não abre espaço para outros testes unitários.

Verificações feitas na implementação:

- 200 mil inserções (início, meio, fim e sempre no mesmo intervalo) comparadas uma a uma com o pacote recusado, num experimento fora do repositório: nenhuma diferença;
- criar no fim: 5000 cartões seguidos chegam a chaves de 4 caracteres;
- inserir sempre no mesmo intervalo: a chave cresce 1 caractere a cada 5 ou 6 inserções, então o limite de 50 é atingido depois de cerca de 240 inserções no mesmo ponto;
- `Distribuir(1000)`: 1000 chaves distintas e ordenadas, com no máximo 3 caracteres.

## Consequências

- Mover um cartão grava só esse cartão, e o rebalanceamento é raro.
- O código do algoritmo é nosso para manter. Mudar o formato das chaves exige migrar as posições gravadas.
- Toda consulta que ordena cartões precisa usar a coluna `posicao` (collation `"C"`); ordenar em memória com comparação de cultura dá a ordem errada.
- O mover (`Cartao.MoverPara`) carrega a coluna de destino inteira (no máximo 1000 cartões) para achar os vizinhos reais e rebalancear. Grava só o cartão movido; no rebalanceamento, a coluna toda, na mesma transação.
