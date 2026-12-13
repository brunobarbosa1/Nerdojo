<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="Frontend/design/nerdojo-marca/nerdojo-logo-branco.svg">
    <img src="Frontend/design/nerdojo-marca/nerdojo-logo-preto.svg" alt="Nerdojo" width="260">
  </picture>
</p>

<p align="center"><em>Todo mestre já foi faixa branca.</em></p>

O **Nerdojo** é um kanban de estudos. Cada pessoa tem o próprio quadro, com o que quer aprender, o que está estudando e o que já dominou.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="Frontend/design/animacoes/quadro-escuro.webp">
  <source media="(prefers-color-scheme: light)" srcset="Frontend/design/animacoes/quadro.webp">
  <img src="Frontend/design/animacoes/quadro.gif" alt="Quadro com as colunas Quero aprender, Estudando e Dominei, e um cartão sendo arrastado de Estudando para Dominei">
</picture>

## Telas

**Detalhe o que vai estudar e escolha as tags**

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="Frontend/design/animacoes/criar-cartao-escuro.webp">
  <img src="Frontend/design/animacoes/criar-cartao.webp" alt="Painel do cartão com título, coluna, tags e descrição, com duas tags sendo escolhidas na lista">
</picture>

**Filtre por assunto**

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="Frontend/design/animacoes/filtro-escuro.webp">
  <img src="Frontend/design/animacoes/filtro.webp" alt="Filtro por tags aberto, e o quadro mostrando só os cartões da tag marcada">
</picture>

**Entre no dojo**

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="Frontend/design/animacoes/entrar-escuro.webp">
  <img src="Frontend/design/animacoes/entrar.webp" alt="Tela de entrada, com um cartão indo de Quero aprender até Dominei">
</picture>

**No celular**

<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="Frontend/design/animacoes/celular-escuro.webp">
    <img src="Frontend/design/animacoes/celular.webp" alt="Quadro no celular, com a troca de coluna pelas abas e o painel do cartão abrindo de baixo para cima" width="360">
  </picture>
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

## Rodar na sua máquina

Precisa de Docker e Node 24.

```bash
cp .env.example .env               # preencha POSTGRES_PASSWORD=postgres e a chave JWT_SIGNING_KEY
docker compose up -d --build       # banco, API e Mailpit (http://localhost:8025)
cd Frontend && npm ci && npm run dev   # http://localhost:5173
```

## Colocar no ar

Precisa de um servidor Linux com Docker, as portas 80 e 443 abertas, um domínio com registro `A` para ele (sem `AAAA`) e uma conta em um provedor de e-mail.

**1. Configure.** No servidor, `cp .env.example .env && chmod 600 .env` e preencha tudo com valores próprios:

| Variável | Valor |
|---|---|
| `COMPOSE_FILE` | `docker-compose.yml` (tire o `#`) |
| `POSTGRES_PASSWORD`, `POSTGRES_API_PASSWORD` | `openssl rand -hex 32`, uma para cada |
| `JWT_SIGNING_KEY` | `openssl rand -base64 48` |
| `CERTIFICADO_DAS_CHAVES` | a saída do comando que está no `.env.example`, em uma linha. Se perder, gere outro; nunca guarde junto com os backups do banco |
| `APP_URL_PUBLICA` | `https://` e o seu domínio. Se mudar, refaça o build (`--build`): o endereço entra na prévia de links do site |
| `EMAIL_*` | os dados do provedor, com `EMAIL_SEGURANCA=Tls` ou `StartTls` |

**2. Emita o certificado**, com a porta 80 livre:

```bash
docker compose run --rm -p 80:80 certbot certonly --standalone --cert-name nerdojo -d SEU_DOMINIO
```

**3. Suba.** As migrações e o usuário do banco que a API usa ficam prontos antes dela.

```bash
docker compose up -d --build --wait
```

**4. Agende a renovação do certificado** no `crontab` do servidor, uma vez por dia, dentro da pasta do projeto:

```bash
docker compose run --rm certbot renew --webroot -w /var/www/acme --quiet && docker compose exec -T web nginx -s reload
```

**Atualizar.** Rode também uma vez por mês, mesmo sem mudança no código, para receber as correções das imagens. Antes, veja se o `.env.example` ganhou alguma variável: se faltar uma no `.env`, o `docker compose` para com o nome dela, antes de mexer no que está no ar.

```bash
git pull
docker compose pull --ignore-buildable && docker compose build --pull
docker compose up -d --wait
```

**Backup.** Agende também uma cópia do banco. Ela tem dados das pessoas e chaves: criptografe antes de guardar fora do servidor.

```bash
umask 077 && mkdir -p ~/backups
docker compose exec -T database sh -c 'pg_dump -U "$POSTGRES_USER" -Fc "$POSTGRES_DB"' > ~/backups/nerdojo.dump
```

Só o Nginx tem porta aberta. `./deploy/ensaio.sh` sobe essa mesma composição na sua máquina, com um certificado descartável, e confere a configuração.
