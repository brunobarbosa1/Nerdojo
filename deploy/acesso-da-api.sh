#!/bin/sh
set -eu

: "${POSTGRES_API_PASSWORD:?defina POSTGRES_API_PASSWORD no .env (veja .env.example)}"
: "${CERTIFICADO_DAS_CHAVES:?defina CERTIFICADO_DAS_CHAVES no .env (veja .env.example)}"

psql --quiet --set=ON_ERROR_STOP=1 --set=senha="$POSTGRES_API_PASSWORD" --set=banco="$PGDATABASE" <<'SQL'
SET log_statement = 'none';
SET log_min_error_statement = panic;
SET log_min_duration_statement = -1;

SELECT NOT EXISTS (SELECT FROM pg_roles WHERE rolname = 'nerdojo_api') AS falta_criar \gset
\if :falta_criar
CREATE ROLE nerdojo_api;
\endif
ALTER ROLE nerdojo_api LOGIN PASSWORD :'senha' NOSUPERUSER NOCREATEDB NOCREATEROLE NOREPLICATION NOBYPASSRLS;

SELECT format('REVOKE ALL ON DATABASE %I FROM PUBLIC', datname) FROM pg_database \gexec
REVOKE ALL ON SCHEMA public FROM PUBLIC;
GRANT CONNECT ON DATABASE :"banco" TO nerdojo_api;

SELECT format(acesso, nspname)
FROM pg_namespace
CROSS JOIN (VALUES
    ('GRANT USAGE ON SCHEMA %I TO nerdojo_api'),
    ('GRANT SELECT, INSERT, UPDATE, DELETE ON ALL TABLES IN SCHEMA %I TO nerdojo_api'),
    ('GRANT USAGE ON ALL SEQUENCES IN SCHEMA %I TO nerdojo_api')) AS acessos (acesso)
WHERE nspname <> 'public' AND nspname <> 'information_schema' AND nspname NOT LIKE 'pg\_%' \gexec
SQL
