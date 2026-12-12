#!/bin/sh
set -eu

cd "$(dirname "$0")/.."

export COMPOSE_PROJECT_NAME=nerdojo-ensaio
export COMPOSE_FILE=docker-compose.yml:deploy/docker-compose.ensaio.yml
export REDE_DO_SITE=172.31.241
export POSTGRES_PASSWORD="$(openssl rand -hex 32)"
export POSTGRES_API_PASSWORD="$(openssl rand -hex 32)"
export POSTGRES_DB=app
export POSTGRES_USER=postgres
export JWT_SIGNING_KEY="$(openssl rand -base64 48)"
export CERTIFICADO_DAS_CHAVES="$(openssl req -x509 -newkey rsa:3072 -nodes -days 36500 -subj /CN=chaves -keyout - -out - 2>/dev/null | base64 | tr -d '\n')"
export APP_URL_PUBLICA=https://ensaio.invalid
export EMAIL_SERVIDOR=mailpit
export EMAIL_PORTA=1025
export EMAIL_SEGURANCA=StartTls
export EMAIL_USUARIO=
export EMAIL_SENHA=
export EMAIL_REMETENTE=ensaio@ensaio.invalid

site=https://ensaio.invalid:8443
falhas=0

pedir() {
    curl --silent --insecure --max-time 10 --resolve ensaio.invalid:8443:127.0.0.1 "$@"
}

status() {
    pedir --output /dev/null --write-out '%{http_code}' "$@" || true
}

conferir() {
    if [ "$2" = "$3" ]; then
        echo "ok     $1"
    else
        echo "FALHA  $1: esperado '$2', veio '$3'"
        falhas=$((falhas + 1))
    fi
}

conferir_cabecalho() {
    if pedir --head "$site$1" | grep -iq "^$2"; then
        echo "ok     $1 tem $2"
    else
        echo "FALHA  $1 sem $2"
        falhas=$((falhas + 1))
    fi
}

no_banco() {
    docker compose exec -T -e PGPASSWORD="$POSTGRES_API_PASSWORD" database \
        psql --host database --username nerdojo_api --dbname app --tuples-only --no-align --command "$1" 2>&1 || true
}

limpar() {
    docker compose --profile certificado down --volumes --remove-orphans >/dev/null 2>&1
}

limpar
if [ "${MANTER:-}" != 1 ]; then
    trap limpar EXIT
fi

docker compose build --quiet
docker compose run --rm --no-deps --entrypoint sh certbot -c '
    mkdir -p /etc/letsencrypt/live/nerdojo
    openssl req -x509 -newkey rsa:2048 -nodes -days 1 -subj /CN=ensaio.invalid \
        -keyout /etc/letsencrypt/live/nerdojo/privkey.pem \
        -out /etc/letsencrypt/live/nerdojo/fullchain.pem' >/dev/null 2>&1
sem_senha="$(POSTGRES_API_PASSWORD= docker compose run --rm acesso 2>&1 || true)"
conferir "sem a senha da API, nada sobe" 1 "$(echo "$sem_senha" | grep -c 'defina POSTGRES_API_PASSWORD no .env' || true)"
sem_certificado="$(CERTIFICADO_DAS_CHAVES= docker compose run --rm acesso 2>&1 || true)"
conferir "sem o certificado das chaves, nada sobe" 1 "$(echo "$sem_certificado" | grep -c 'defina CERTIFICADO_DAS_CHAVES no .env' || true)"

if ! docker compose up --detach --wait --wait-timeout 120; then
    docker compose logs
    exit 1
fi

conferir "página inicial" 200 "$(status "$site/")"
conferir "rota do front" 200 "$(status "$site/entrar")"
conferir "prévia do link com URL absoluta" 1 "$(pedir "$site/" | grep -c 'property="og:image" content="https://ensaio.invalid/og.png"')"
conferir "imagem da prévia" "200 image/png" "$(pedir --output /dev/null --write-out '%{http_code} %{content_type}' "$site/og.png")"
conferir "arquivo que não existe mais" 404 "$(status "$site/assets/antigo.js")"
conferir "API sem sessão" 401 "$(status "$site/api/v1/quadro")"
conferir "corpo acima de 64 KB" 413 "$(head -c 70000 /dev/zero | status --data-binary @- "$site/api/v1/contas/login")"
conferir "Swagger fora do ar" 0 "$(pedir --path-as-is "$site/api/../openapi/v1.json" | grep -c '"paths"' || true)"
conferir "HTTP vai para HTTPS" "301 https://ensaio.invalid/entrar" \
    "$(curl --silent --output /dev/null --write-out '%{http_code} %{redirect_url}' http://127.0.0.1:8088/entrar)"
conferir "domínio desconhecido é recusado" 000 "$(status https://127.0.0.1:8443/)"

for caminho in / /assets/antigo.js /api/v1/quadro; do
    conferir_cabecalho "$caminho" "strict-transport-security: max-age=31536000"
    conferir_cabecalho "$caminho" "x-content-type-options: nosniff"
    conferir_cabecalho "$caminho" "referrer-policy: no-referrer"
done
conferir_cabecalho / "content-security-policy: default-src 'none'; script-src 'self';"
conferir_cabecalho /api/v1/quadro "content-security-policy: default-src 'none'; frame-ancestors 'none'"
conferir_cabecalho /api/v1/quadro "cache-control: no-store"

entrar() {
    status --header "X-Forwarded-For: 203.0.113.$1" --json '{"email":"ninguem@ensaio.invalid","senha":"senha-de-ensaio"}' \
        "$site/api/v1/contas/login"
}
ultimo=
for tentativa in $(seq 1 12); do
    ultimo="$(entrar "$tentativa")"
done
conferir "X-Forwarded-For forjado não escapa do limite" 429 "$ultimo"
de_outro_ip="$(docker run --rm --network "${COMPOSE_PROJECT_NAME}_borda" --entrypoint curl "${COMPOSE_PROJECT_NAME}-web" \
    --silent --insecure --resolve "ensaio.invalid:443:$REDE_DO_SITE.10" --output /dev/null --write-out '%{http_code}' \
    --json '{"email":"ninguem@ensaio.invalid","senha":"senha-de-ensaio"}' https://ensaio.invalid/api/v1/contas/login)"
conferir "o limite de um IP não atinge outro" 401 "$de_outro_ip"
conferir "Host diferente do certificado não chega à API" 421 "$(status --http2 --header 'Host: outro.invalid' "$site/api/v1/quadro")"
conferir "a API confia no Nginx" 0 "$(docker compose logs api | grep -c 'shares the same per-IP limits' || true)"

conferir "banco e API sem porta publicada" "" "$(docker compose ps --format '{{.Service}} {{.Ports}}' | grep -E '^(database|api) .*->' || true)"
conferir "cadastro grava com o usuário da API" 202 "$(status --json '{"nome":"Ensaio","email":"pessoa@ensaio.invalid","senha":"senha-de-ensaio"}' "$site/api/v1/contas/cadastro")"
conferir "conta gravada" 1 "$(no_banco 'SELECT count(*) FROM contas.contas')"
chaves=0
for _ in $(seq 1 20); do
    chaves="$(no_banco 'SELECT count(*) FROM contas.chaves_de_protecao')"
    [ "$chaves" = 0 ] || break
    sleep 1
done
conferir "chaves dos links cifradas no banco" "1 0" "$chaves $(no_banco "SELECT count(*) FROM contas.chaves_de_protecao WHERE xml NOT LIKE '%EncryptedData%'")"
conferir "banco recusa e-mail repetido" 1 "$(no_banco "INSERT INTO contas.contas SELECT gen_random_uuid(), nome, email, criada_em FROM contas.contas" | grep -c 'duplicate key' || true)"
conferir "e-mail fora dos logs" 0 "$(docker compose logs database api web | grep -c 'pessoa@ensaio.invalid' || true)"
export POSTGRES_API_PASSWORD="$(openssl rand -hex 32)"
docker compose up --detach --wait --wait-timeout 120 >/dev/null 2>&1
conferir "API usa a senha nova num banco que já existia" 401 "$(entrar 1)"
api_no_ar="$(docker compose ps --quiet api)"
env -u CERTIFICADO_DAS_CHAVES docker compose --env-file /dev/null up --detach --wait --wait-timeout 60 >/dev/null 2>&1 || true
conferir "atualização sem a variável nova mantém a API que está no ar" "$api_no_ar 401" "$(docker compose ps --quiet api) $(entrar 1)"
conferir "banco recusa senha errada" 1 "$(POSTGRES_API_PASSWORD=errada no_banco 'SELECT 1' | grep -c 'password authentication failed' || true)"
conferir "senha da API fora dos logs" 0 "$(docker compose logs | grep -c "$POSTGRES_API_PASSWORD" || true)"
conferir "usuário da API não é superusuário" f "$(no_banco 'SELECT rolsuper OR rolcreatedb OR rolcreaterole FROM pg_roles WHERE rolname = current_user')"
conferir "usuário da API não altera tabelas" "ERROR:  must be owner of table cartoes" "$(no_banco 'DROP TABLE quadro.cartoes')"
conferir "usuário da API não vê as migrações" "ERROR:  permission denied for schema public" \
    "$(no_banco 'SELECT 1 FROM public.schema_migrations' | head -n 1)"

echo "$falhas falha(s)"
test "$falhas" -eq 0
