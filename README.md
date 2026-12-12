<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="Frontend/design/nerdojo-marca/nerdojo-logo-branco.svg">
    <img src="Frontend/design/nerdojo-marca/nerdojo-logo-preto.svg" alt="Nerdojo" width="260">
  </picture>
</p>

<p align="center"><em>Todo mestre já foi faixa branca.</em></p>

O **Nerdojo** é um kanban de estudos. Cada pessoa tem o próprio quadro, com o que quer aprender, o que está estudando e o que já dominou.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="Frontend/design/telas/quadro-escuro.png">
  <img src="Frontend/design/telas/quadro.png" alt="Quadro com as colunas Quero aprender, Estudando e Dominei">
</picture>

## Telas

<sub>Protótipo do design.</sub>

**Arraste o cartão conforme avança**

<img src="Frontend/design/telas/arrastando.png" alt="Cartão sendo arrastado de Estudando para Dominei">

**Detalhe o que vai estudar e crie tags na hora**

<img src="Frontend/design/telas/cartao.png" alt="Painel do cartão com título, coluna, tags e descrição">

<table>
  <tr>
    <td width="50%"><strong>Filtre por tecnologia</strong><br><br><img src="Frontend/design/telas/filtro.png" alt="Filtro por tags aberto"></td>
    <td width="50%"><strong>Organize as tags</strong><br><br><img src="Frontend/design/telas/tags.png" alt="Janela de gerenciar tags"></td>
  </tr>
</table>

**Entre no dojo**

<img src="Frontend/design/telas/entrar.png" alt="Tela de entrada">

**No celular**

<p align="center">
  <img src="Frontend/design/telas/celular.png" alt="Quadro no celular" width="300">
  &nbsp;&nbsp;
  <img src="Frontend/design/telas/celular-cartao-escuro.png" alt="Painel do cartão no celular, tema escuro" width="300">
</p>

## Contextos delimitados

| Contexto | Responsabilidade | Agregados |
|---|---|---|
| **Contas** | Cadastro, confirmação de e-mail, login, senha e sessão | `Conta` |
| **Quadro** | Cartões, colunas e tags de cada conta | `Cartao`, `Tag` |

```mermaid
flowchart LR
    Contas["<b>Contas</b><br/>Conta"] -- "id da conta" --> Quadro["<b>Quadro</b><br/>Cartao · Tag"]
```

## Rotas

Prefixo: `/api/v1`

**Contas**

| Método | Rota | O que faz |
|---|---|---|
| `POST` | `/contas/cadastro` | Cria a conta |
| `POST` | `/contas/confirmar-email` | Confirma o e-mail |
| `POST` | `/contas/reenviar-confirmacao` | Reenvia o link de confirmação |
| `POST` | `/contas/login` | Entra |
| `POST` | `/contas/logout` | Sai |
| `POST` | `/contas/esqueci-a-senha` | Envia o link para criar uma nova senha |
| `POST` | `/contas/redefinir-senha` | Cria uma nova senha com o link |
| `POST` | `/contas/trocar-senha` | Troca a senha de quem está logado |
| `GET` | `/contas/atual` | Mostra a conta logada |

**Quadro**

| Método | Rota | O que faz |
|---|---|---|
| `GET` | `/quadro` | Mostra o quadro, com filtro opcional por tags |
| `POST` | `/cartoes` | Cria um cartão |
| `PUT` | `/cartoes/{id}` | Edita um cartão |
| `POST` | `/cartoes/{id}/mover` | Move um cartão |
| `DELETE` | `/cartoes/{id}` | Exclui um cartão |
| `GET` | `/tags` | Lista as tags |
| `POST` | `/tags` | Cria uma tag |
| `PUT` | `/tags/{id}` | Edita uma tag |
| `DELETE` | `/tags/{id}` | Exclui uma tag |
