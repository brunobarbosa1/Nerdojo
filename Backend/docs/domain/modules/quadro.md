# Módulo Quadro

Por tenant (cada conta tem um quadro), schema `quadro`. As colunas são fixas: `QueroAprender`, `Estudando` e `Dominei`.

## Agregado `Cartao`

| Método | O que faz | Regras | Evento |
|---|---|---|---|
| `Criar` | Entra no fim da coluna escolhida (padrão: `QueroAprender`) | título de 1 a 100, descrição até 2000, coluna existente, até 10 tags sem repetição, até 1000 cartões por conta | `CartaoCriadoDomainEvent` |
| `Editar` | Troca título, descrição e tags. Não muda coluna nem posição | as mesmas de texto e tags | nenhum |
| `MoverPara` | Leva para uma coluna, entre vizinhos. Já estando no lugar, não faz nada | vizinhos na coluna de destino, em ordem, e diferentes do próprio cartão | `CartaoMovidoDomainEvent` |
| `RemoverTag` | Tira uma tag | | nenhum |
| `Excluir` | Apaga o cartão | | `CartaoExcluidoDomainEvent` |

`Posicao` é um value object de fractional indexing (ADR 0039). Mover grava só o cartão movido; sem espaço entre os vizinhos, a coluna é rebalanceada na mesma transação.

O cartão guarda quando foi criado (`criado_em`) e quando mudou de coluna pela última vez (`movido_em`); reordenar dentro da coluna não muda a data. Um cartão novo tem as duas iguais. Nos cartões anteriores à B6, as duas são a data da migração.

## Agregado `Tag`

| Método | O que faz | Regras | Evento |
|---|---|---|---|
| `Criar` | Cria com nome e cor | nome de 1 a 30, único no quadro sem diferenciar maiúsculas, até 100 tags por conta | `TagCriadaDomainEvent` |
| `Renomear` | Troca o nome | tamanho e unicidade | `TagRenomeadaDomainEvent` |
| `AlterarCor` | Troca a cor | cor da paleta de 8 (`Cor`) | `TagCorAlteradaDomainEvent` |
| `Excluir` | Apaga a tag | | `TagExcluidaDomainEvent`: `TagExcluidaDomainEventHandler` tira a tag de todos os cartões, na mesma transação |

## Casos de uso

| Caso de uso | Rota |
|---|---|
| `ObterQuadroQuery` | `GET /api/v1/quadro?tagIds=a&tagIds=b` |
| `CriarCartaoCommand` | `POST /api/v1/cartoes` |
| `EditarCartaoCommand` | `PUT /api/v1/cartoes/{id}` |
| `MoverCartaoCommand` | `POST /api/v1/cartoes/{id}/mover` |
| `ExcluirCartaoCommand` | `DELETE /api/v1/cartoes/{id}` |
| `ObterTagsQuery` | `GET /api/v1/tags` |
| `CriarTagCommand` | `POST /api/v1/tags` |
| `EditarTagCommand` | `PUT /api/v1/tags/{id}` |
| `ExcluirTagCommand` | `DELETE /api/v1/tags/{id}` |

`ObterQuadroQuery` devolve, em cada cartão, `id`, `titulo`, `descricao`, `coluna`, `posicao`, `tagIds`, `criadoEm` e `movidoEm`. Nome e cor das tags vêm de `ObterTagsQuery`, e id de tag que não é do quadro não aparece.

## Garantias

- Tudo é filtrado pelo tenant da sessão; id de outra conta responde 404, igual a um id inexistente (ADR 0033).
- Os commands de uma conta rodam um por vez, então cotas, nomes únicos e posições valem mesmo em corrida (ADR 0038).
