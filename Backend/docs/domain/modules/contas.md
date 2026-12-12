# Módulo Contas

Global (sem tenant), schema `contas`. Cadastro com confirmação de e-mail, login, sessão e recuperação de senha. O id da conta é o tenant dos outros módulos (ADR 0033).

## Agregado `Conta`

| Método | O que faz | Regras | Evento |
|---|---|---|---|
| `Cadastrar(nome, email, verificador)` | Cria a conta com nome sem espaços nas pontas e e-mail normalizado | `NomeDaContaDeveTerEntre2E80CaracteresRule`, `EmailNaoPodeEstarEmUsoRule` | `ContaCadastradaDomainEvent` |

`Senha` é um value object que só valida o tamanho (`SenhaDeveTerEntre8E128CaracteresRule`). Ela não é guardada: a tabela `contas.credenciais` tem só o hash, feito pelo ASP.NET Core Identity (ADR 0036).

## Casos de uso

| Caso de uso | Rota | Observação |
|---|---|---|
| `CadastrarContaCommand` | `POST /api/v1/contas/cadastro` | Responde sempre 202, sem abrir sessão. E-mail novo: grava a conta e envia o link de confirmação. E-mail com conta: só avisa o dono. 5 por hora por IP, 3 por hora por e-mail |
| `ConfirmarEmailCommand` | `POST /api/v1/contas/confirmar-email` | Exige o token do link (24 h, uso único) e a senha da conta. Erro único para link inválido e senha errada |
| `ReenviarConfirmacaoCommand` | `POST /api/v1/contas/reenviar-confirmacao` | Sempre 202. Só envia se a conta existe e falta confirmar |
| `EsqueciASenhaCommand` | `POST /api/v1/contas/esqueci-a-senha` | Sempre 202. Só envia se a conta existe |
| `RedefinirSenhaCommand` | `POST /api/v1/contas/redefinir-senha` | Exige o token do link (1 h, uso único). Encerra todas as sessões e confirma o e-mail. Não abre sessão |
| `EntrarCommand` | `POST /api/v1/contas/login` | Erro único para e-mail inexistente, senha errada e e-mail sem confirmar. 10 por minuto por IP |
| `EncerrarSessoesCommand` | `POST /api/v1/contas/logout` | Apaga o cookie e encerra as sessões da conta em todos os aparelhos (ADR 0036) |
| `TrocarSenhaCommand` | `POST /api/v1/contas/trocar-senha` | Exige a senha atual. Encerra as outras sessões e devolve um cookie novo. 10 por hora por conta |
| `ObterContaAtualQuery` | `GET /api/v1/contas/atual` | |
| `ObterVersaoDaSessaoQuery` | (sem rota) | Usada pela API em toda requisição autenticada, com cache de 30 s, para recusar sessão encerrada |

O formato e o tamanho do e-mail (até 254) são conferidos só no validator, não no domínio.

E-mail duplicado em corrida é barrado pelo índice único, e a resposta continua a mesma.

## E-mails

Os comandos acima não enviam nada: põem um pedido na fila em memória depois do commit (`IFilaDeEmails`). O `ProcessadorDeEmails` executa os pedidos fora da requisição: `EnviarConfirmacaoDeEmailCommand`, `EnviarRedefinicaoDeSenhaCommand` e `AvisarTentativaDeCadastroCommand`. É neles que a conta é procurada e o token é gerado. Se a API reiniciar, os pedidos pendentes se perdem e a pessoa pede outro link (ADR 0041).
