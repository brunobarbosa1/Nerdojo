# 0018. PostgreSQL, um schema por módulo, nomes em snake_case

Origem: README original §3.1 (dados separados por schema) e §4 (SQL Server). **Nova escolha de banco.**

## Status

Aceito (ajustado por ADR 0034)

## Contexto

O original usava SQL Server. Para projetos pessoais, PostgreSQL é gratuito, roda bem em container e tem recursos úteis aqui (advisory locks, jsonb, índices parciais).

## Decisão

- Um banco PostgreSQL (17+) para a aplicação; **cada módulo tem seu schema** (nome do módulo em minúsculas). Nenhum módulo lê ou escreve no schema de outro.
- Write model com EF Core 10 + Npgsql; read model com Dapper + Npgsql.
- Nomes em **snake_case** (tabelas no plural, colunas, índices `ix_`/`ux_`, views `v_`), configurados explicitamente em cada `IEntityTypeConfiguration`.
- Datas sempre `timestamptz` em UTC (`SystemClock.Now`).
- Dados de outbox/inbox/internal commands em `jsonb`.

## Consequências

- Um módulo pode migrar para banco próprio trocando a connection string.
- Sem convenção automática de nomes: o mapeamento é explícito (bom para agentes, um pouco mais verboso).
- Testes de integração usam PostgreSQL real em Testcontainers (ADR 0027).

## Ajustes posteriores

- [ADR 0034](0034-no-asynchronous-messaging.md): não há mais dados de outbox, inbox ou internal commands.
