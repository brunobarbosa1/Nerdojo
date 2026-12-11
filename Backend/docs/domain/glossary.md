# Glossário (linguagem ubíqua)

Termos da seção 4 do plano. No código, sem acento nem cedilha (ADR 0035).

| Termo | No código | Definição | Módulo |
|---|---|---|---|
| Conta | `Conta`, `ContaId` | Pessoa cadastrada com nome e e-mail. O id da conta é o tenant: cada conta tem o próprio quadro | Contas |
| Quadro | módulo `Quadro` | O kanban de estudos de uma conta, com as três colunas fixas | Quadro |
| Cartão | `Cartao`, `CartaoId` | Algo que a pessoa quer estudar: título, descrição opcional, coluna, posição e até 10 tags | Quadro |
| Coluna | `Coluna` | Onde o cartão está: Quero aprender (`QueroAprender`), Estudando (`Estudando`) ou Dominei (`Dominei`) | Quadro |
| Posição | `Posicao` | Ordem do cartão dentro da coluna, um texto ordenável (fractional indexing) | Quadro |
| Mover | `MoverPara` | Levar um cartão para qualquer coluna, entre dois vizinhos, em qualquer direção | Quadro |
| Tag | `Tag`, `TagId` | Rótulo livre com nome único no quadro (sem diferenciar maiúsculas) e uma cor | Quadro |
| Cor | `Cor` | Uma das 8 cores da paleta fixa de tags | Quadro |
