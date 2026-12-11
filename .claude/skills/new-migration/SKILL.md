---
name: new-migration
description: Cria um script de migração SQL (PostgreSQL) para um módulo, no padrão de nomes, schema e views do projeto. Use para qualquer mudança de tabela, índice ou view.
argument-hint: <Modulo> <descricao_em_snake_case>
---

# Nova migração SQL

Caminhos relativos a `Backend/`. Leia antes: ADR 0018, 0025, 0033, `docs/conventions/infrastructure.md` (seção Migrações).

1. Próximo número: maior `NNNN` em `src/Modules/{Modulo}/Infrastructure/Database/Migrations/` + 1. Arquivo `NNNN_{verbo}_{objeto}.sql` em português (ex.: `0002_criar_tabela_tags.sql`).
2. **Nunca** altere um script já aplicado. Corrija com um novo.
3. Conteúdo:
   - sem comentários `--` ou `/* */` (ADR 0035, a guarda falha);
   - sempre qualificado com o schema do módulo (`{modulo}.tabela`);
   - tabelas e colunas em português, no plural e em snake_case; `uuid` para ids, `timestamptz`, `varchar(n)` alinhado ao validator;
   - FKs só dentro do mesmo schema;
   - índice único para cada unicidade de negócio; índices para FKs e filtros de consulta;
   - mudou coluna usada por consulta → `CREATE OR REPLACE VIEW {modulo}.v_...` no mesmo script (ou `DROP VIEW` + `CREATE VIEW` se mudar colunas da view);
   - módulo por tenant (`{Modulo}Startup.IsTenantScoped`, ADR 0033): toda tabela tem `tenant_id uuid NOT NULL` + índice, sem exceção (coleções de ids em coluna `uuid[]`, sem tabela owned); índices únicos começam por `tenant_id`; toda view termina com `WHERE tenant_id = current_setting('app.tenant_id')::uuid`. Não mapeie `tenant_id` no `EntityTypeConfiguration`: o `ModuleDbContext` faz isso;
   - coluna nova `NOT NULL` em tabela existente: adicione com `DEFAULT` ou em 3 passos (add null → update → set not null).
4. Atualize o `EntityTypeConfiguration` correspondente.
5. Aplique localmente: `dotnet run --project src/API/Service.Kanban.Study.API -- migrate` (com o `docker compose up -d` da raiz). Os testes de segurança aplicam todos os scripts num banco novo.
6. `/verify`.
