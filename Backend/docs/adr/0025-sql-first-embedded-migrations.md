# 0025. Migrações SQL-first embarcadas em cada módulo

Origem: README original §3.16 (DbUp + projeto SSDT). **Modernizada.**

## Status

Aceito (ajustado por ADR 0034)

## Contexto

O read model depende de views e SQL escrito à mão; migrações do EF Core geram DDL a partir do modelo de escrita e não cobrem bem views. SSDT é específico de SQL Server.

## Decisão

- Cada módulo tem `Infrastructure/Database/Migrations/NNNN_descricao.sql`, embarcados no assembly (`LogicalName="migrations/..."`).
- `DatabaseMigrator` (BuildingBlocks) aplica os scripts pendentes de todos os módulos, cada um na sua transação, registrando em `public.schema_migrations` (`{Module}/{arquivo}`), com advisory lock contra execuções concorrentes.
- Executar: em Development, `Database:MigrateOnStartup=true`; em outros ambientes, `dotnet run --project src/API/... -- migrate` (aplica e sai).
- Scripts são **imutáveis** depois de aplicados: corrija com um novo script.
- O script `0001` de todo módulo cria o schema e as tabelas de outbox/inbox/internal commands.

## Consequências

- O SQL é revisado como código; views versionadas junto com tabelas.
- O mapeamento EF precisa bater com o SQL (os testes de integração pegam divergências).
- Não usar `dotnet ef migrations`.

## Ajustes posteriores

- [ADR 0034](0034-no-asynchronous-messaging.md): o script `0001` de cada módulo cria só o schema (`0001_criar_schema.sql`, nome em português pelo [ADR 0035](0035-portuguese-domain-language-no-comments-and-security-tests.md)).
