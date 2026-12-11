---
name: new-migration
description: Cria um script de migração SQL (PostgreSQL) para um módulo, no padrão de nomes, schema e views do projeto. Use para qualquer mudança de tabela, índice ou view.
argument-hint: <Module> <descricao_em_snake_case>
---

# Nova migração SQL

Leia antes: ADR 0018, 0025, `docs/conventions/infrastructure.md` (seção Migrações).

1. Próximo número: maior `NNNN` em `src/Modules/{Module}/Infrastructure/Database/Migrations/` + 1. Arquivo `NNNN_{verbo}_{objeto}.sql` (ex.: `0003_add_product_description.sql`).
2. **Nunca** altere um script existente (pode já estar aplicado em algum banco). Corrija com um novo.
3. Conteúdo:
   - sempre qualificado com o schema do módulo (`{module}.tabela`);
   - tabelas no plural, snake_case; `uuid` para ids, `timestamptz`, `numeric(18,2)`, `varchar(n)` alinhado ao validator;
   - FKs só dentro do mesmo schema;
   - índice único para cada unicidade de negócio; índices para FKs e filtros de consulta;
   - mudou coluna usada por consulta → `CREATE OR REPLACE VIEW {module}.v_...` no mesmo script (ou `DROP VIEW` + `CREATE VIEW` se mudar colunas da view);
   - módulo tenant-scoped (`{Module}Startup.IsTenantScoped`, ADR 0033): toda tabela de agregado ou de entidade filha não owned tem `tenant_id uuid NOT NULL` + índice; índices únicos começam por `tenant_id`; toda view termina com `WHERE tenant_id = current_setting('app.tenant_id')::uuid`. Não mapeie `tenant_id` no `EntityTypeConfiguration`: o `ModuleDbContext` faz isso;
   - coluna nova `NOT NULL` em tabela existente: adicione com `DEFAULT` ou em 3 passos (add null → update → set not null).
4. Atualize o `EntityTypeConfiguration` correspondente.
5. Aplique localmente: `dotnet run --project src/API/Service.Kanban.Study.API -- migrate` (com `docker compose up -d`). Os testes de integração aplicam todos os scripts num banco novo.
6. `/verify`.
