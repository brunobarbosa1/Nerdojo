# Módulo Contas

Global (sem tenant), schema `contas`. Cadastro, login e sessão. O id da conta é o tenant dos outros módulos (ADR 0033).

## Agregado `Conta`

| Método | O que faz | Regras | Evento |
|---|---|---|---|
| `Cadastrar(nome, email, verificador)` | Cria a conta com nome sem espaços nas pontas e e-mail normalizado | `NomeDaContaDeveTerEntre2E80CaracteresRule`, `EmailNaoPodeEstarEmUsoRule` | `ContaCadastradaDomainEvent` |

`Senha` é um value object que só valida o tamanho (`SenhaDeveTerEntre8E128CaracteresRule`). Ela não é guardada: a tabela `contas.credenciais` tem só o hash, feito pelo ASP.NET Core Identity (ADR 0036).

## Casos de uso

| Caso de uso | Rota | Observação |
|---|---|---|
| `CadastrarContaCommand` | `POST /api/v1/contas/cadastro` | Já entra logado. 5 por hora por IP |
| `EntrarCommand` | `POST /api/v1/contas/login` | Erro único para e-mail inexistente e senha errada. 10 por minuto por IP |
| (sem command) | `POST /api/v1/contas/logout` | Apaga o cookie; não revoga o token (ADR 0036) |
| `ObterContaAtualQuery` | `GET /api/v1/contas/atual` | |

O formato e o tamanho do e-mail (até 254) são conferidos só no validator, não no domínio.

E-mail duplicado em corrida é barrado pelo índice único e responde 409.
