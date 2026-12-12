# 0041. E-mail transacional com fila em memória, confirmação de e-mail e redefinição de senha

Data: 2026-12-12

## Status

Aceito (aprovado pelo usuário em 2026-12-12)

## Contexto

O quadro vai ser um produto aberto. Faltava o que toda conta com senha própria precisa: saber que o e-mail é de quem se cadastrou, recuperar e trocar a senha, e encerrar as sessões quando a senha muda. O [ADR 0036](0036-cookie-jwt-authentication-with-identity-in-contas.md) aceitava duas limitações que deixam de ser aceitáveis: o cadastro respondia 409 e revelava quem tem conta, e o logout não revogava o token.

O envio de e-mail saiu do template no [ADR 0034](0034-no-asynchronous-messaging.md), que diz que qualquer efeito fora da transação exigiria trazer o outbox de volta.

## Opções consideradas

**Como enviar sem revelar se o e-mail existe:**

1. **Enviar dentro da requisição.** Contras: um SMTP leva centenas de milissegundos, e só quando a conta existe; o tempo de resposta revela a conta.
2. **Outbox no PostgreSQL com processamento em segundo plano.** Prós: nenhum pedido se perde. Contras: traz tabela, polling, trava e limpeza; e os pedidos pendentes ficariam gravados no banco.
3. **Fila em memória dentro da API (`Channel` + `BackgroundService`).** Prós: pequena, sem polling e sem tabela. Contras: o que está na fila se perde se a API reiniciar.

**Biblioteca de SMTP:** `System.Net.Mail.SmtpClient` ou MailKit. A própria documentação da Microsoft diz para não usar o `SmtpClient` em código novo e recomenda o MailKit.

**Transporte do token no link:** query string (`?token=`) ou fragmento (`#token=`). O navegador não manda o fragmento para o servidor, então ele não aparece em log de proxy nem no header `Referer`.

## Decisão

### Fila de e-mails

Opção 3. Não é mensageria entre módulos, que continua proibida pelo ADR 0034: a fila é interna do módulo Contas, e quem consome é o próprio módulo. Este ADR abre **uma exceção** à frase "qualquer efeito fora da transação vai exigir reintroduzir o outbox", e só para e-mails que a pessoa pode pedir de novo.

- **Perda aceita:** se a API reiniciar, ou se a fila (1000 pedidos) encher, o pedido se perde. A pessoa pede outro link na mesma tela. Se um dia existir e-mail que não possa ser perdido (cobrança, por exemplo), ele não pode usar esta fila.
- A fila guarda **comandos do módulo** (`EnviarConfirmacaoDeEmailCommand`, `EnviarRedefinicaoDeSenhaCommand`, `AvisarTentativaDeCadastroCommand`), só com o e-mail. Quatro consumidores os executam pelo mesmo pipeline dos outros comandos. **Procurar a conta e gerar o token acontecem no consumidor**, fora da requisição: o tempo de resposta de "esqueci a senha" e "reenviar" não depende de a conta existir.
- O pedido entra na fila só depois do commit (`IAfterCommitActions`, executadas pelo pipeline), para o consumidor nunca procurar uma conta que ainda não foi gravada.
- Três tentativas por pedido, com 5 e 30 segundos entre elas. A espera acontece **fora** do consumidor, com até 1000 pedidos esperando: se ocupasse a vaga, quatro endereços que sempre falham parariam os e-mails de todos. Recusa definitiva (resposta 5xx do SMTP ou endereço que o MimeKit não aceita) não é repetida. Cada tentativa gera um token novo; nenhum token é guardado.
- O log traz o nome do comando e o tipo do erro, nunca o e-mail, o link ou o token. O erro do SMTP é trocado por `EnvioDeEmailFalhouException`, porque a mensagem original pode trazer o endereço.
- O e-mail não traz o nome da conta: quem se cadastra com o e-mail de outra pessoa escolhe esse nome, e ele viraria spam assinado por nós.

### SMTP e links

- MailKit, com servidor, porta, segurança, usuário, senha e remetente em `Email:*`, por variável de ambiente.
- Fora de Development a conexão é criptografada (`Tls` ou `StartTls`). A única exceção é um servidor na própria máquina (loopback), onde nada passa pela rede.
- Os links usam `App:UrlPublica`, nunca o header `Host`. Fora de Development ela é `https`.
- A API não sobe com essas configurações ausentes ou inválidas.
- Em desenvolvimento, o Mailpit recebe os e-mails (`docker-compose.override.yml`, só em `127.0.0.1`).

### Tokens

- Tokens do Identity (`DataProtectorTokenProvider`), em dois provedores: confirmação, 24 horas, e redefinição, 1 hora. O token contém o security stamp.
- **Uso único:** confirmar e redefinir trocam o security stamp, o que invalida todos os tokens emitidos antes. Dois usos ao mesmo tempo são barrados pelo `concurrency_stamp`: um vence, e o outro recebe 409.
- As chaves do Data Protection ficam no PostgreSQL (`contas.chaves_de_protecao`, pacote `Microsoft.AspNetCore.DataProtection.EntityFrameworkCore`), porque o contêiner tem sistema de arquivos somente leitura e os links precisam continuar válidos depois de reiniciar.
- **Limitação:** as chaves ficam legíveis para quem lê o banco. Quem tem essas chaves e o security stamp, que está no mesmo banco, consegue fabricar um link. O banco já é o ativo a proteger.

### Contas

| Rota | Resposta |
|---|---|
| `POST contas/cadastro` | `202` sempre igual, sem cookie. Se o e-mail já tem conta, o dono recebe um aviso |
| `POST contas/confirmar-email` | `204`, ou o mesmo `400` para link inválido, usado ou vencido e para senha errada |
| `POST contas/reenviar-confirmacao`, `POST contas/esqueci-a-senha` | `202` sempre igual |
| `POST contas/redefinir-senha` | `204`, sem login automático, ou `400` |
| `POST contas/trocar-senha` | `204` com cookie novo, ou `409` se a senha atual não confere |

- **Confirmar pede a senha da conta.** Sem isso, alguém cadastra o e-mail de outra pessoa com uma senha que só ele conhece, a pessoa clica no link achando que é dela, e os dois ficam com a mesma conta. Quem não sabe a senha usa "esqueci a senha", que troca a senha e também confirma o e-mail.
- Confirmar e redefinir recebem `conta` no corpo, porque quem clica no link não tem sessão. Isso não é o tenant vindo do cliente, que o [ADR 0033](0033-multi-tenancy-shared-database.md) proíbe: o valor só localiza a credencial, dentro do módulo Contas, que é global; quem autoriza é o token assinado, que vale para uma conta só; e nenhuma sessão é aberta. A consulta da versão da sessão também recebe `Conta`, com o valor da claim `sub` já validada.
- O e-mail aceito é só ASCII, sem ponto no início, no fim ou repetido nas partes. Variações Unicode do domínio (`ｇmail.com`) chegam à mesma caixa e dariam um limite por e-mail novo a cada uma. O custo é recusar domínio internacionalizado escrito com acento.
- Login antes de confirmar dá a mesma resposta do login inválido.
- O cadastro calcula o hash da senha nos dois casos. Dois cadastros do mesmo e-mail ao mesmo tempo também respondem `202` os dois: o índice único decide, e o segundo é ignorado.
- O 409 da senha atual errada não é um 401, para o front não confundir com sessão encerrada.

### Limites

| Rota | Por IP | Por e-mail ou conta |
|---|---|---|
| Cadastro | 5 por hora | 3 por hora por e-mail |
| Reenviar e esqueci a senha | 10 por hora, somados | 3 por hora por e-mail, em cada rota |
| Confirmar e redefinir | 10 por minuto, somados | 10 por hora por conta, em cada rota |
| Trocar senha | — | 10 por hora por conta |

**Na API inteira:** no máximo `Email:MaximoPorHora` envios por hora (padrão 200), contados em memória na hora de enviar (`LimiteDeEnvios`). Um quarto fica reservado para a redefinição de senha de contas com e-mail confirmado. Acima do limite, o pedido é descartado com erro no log, e a resposta da rota não muda. A vaga só é devolvida quando é certo que nada saiu: falha ao conectar ou recusa passageira (4xx).

O limite por e-mail conta o e-mail digitado, com ou sem conta, então o 429 também não revela nada. Ele fica num filtro da API (o rate limiter nativo roda antes de o corpo ser lido) e em memória, por instância.

## Consequências

- Saem as limitações de enumeração no cadastro e de logout sem revogação do ADR 0036, que foi atualizado.
- Alguém pode gastar o limite de "esqueci a senha" de um e-mail alheio. O dono continua recebendo os links desses pedidos, e qualquer um deles serve.
- Resta uma diferença de poucos milissegundos no cadastro entre gravar e não gravar a conta, pequena perto do hash e limitada a 5 medidas por hora por IP.
- Contas criadas antes da B6 ficam sem confirmação e não entram até pedir um link em "reenviar confirmação".
- Com mais de uma instância da API, cada uma tem a própria fila e os próprios limites em memória.
- O projeto de infraestrutura do módulo Contas passa a referenciar o framework compartilhado do ASP.NET Core, que traz o `DataProtectorTokenProvider` e o `BackgroundService`. Domínio e aplicação continuam sem ele.
- Pacotes novos: `MailKit`, `Microsoft.AspNetCore.DataProtection.EntityFrameworkCore`.
