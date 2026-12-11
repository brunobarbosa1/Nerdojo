# 0033. Multi-tenancy: banco compartilhado, tenant por módulo

**Nova.** Não existe no projeto original.

## Status

Aceito (ajustado por ADR 0034)

## Contexto

Produtos SaaS atendem várias contas de cliente (tenants) na mesma instalação. Os dados de uma conta nunca podem aparecer para outra, e esse isolamento não pode depender de cada handler lembrar de um `WHERE`.

## Decisão

- **Banco e schemas compartilhados, coluna `tenant_id`.** Um banco só, um schema por módulo (ADR 0018). Banco ou schema por tenant ficam fora do escopo.
- **Opção por módulo**, em `{Module}Startup.IsTenantScoped`. Módulos globais, como o de contas e usuários, ficam `false`. O template gera o Catalog tenant-scoped com `dotnet new mmddd --multitenant`, e módulos novos com `dotnet new mmddd-module --tenantScoped`.
- **O tenant nunca vem do cliente.** O host lê a claim `tenant_id` do token (`TenantResolutionMiddleware`). Rota, query string e corpo não têm `tenantId`.
- **Tenant ambiente** (`TenantScope`, um `AsyncLocal`). Ele é definido só nas bordas: middleware, processadores de background e testes. A partir daí flui pela fachada, pelo pipeline, pelo EF Core, pelo Dapper e pelo barramento em memória.
- **Escrita (EF Core):** toda entidade não owned de módulo tenant-scoped ganha a shadow property `TenantId` (coluna `tenant_id`), um filtro global pelo tenant atual e o tenant carimbado no insert. O domínio não conhece o tenant.
- **Leitura (Dapper):** a conexão grava o tenant na sessão (`app.tenant_id`), e toda view `v_*` de módulo tenant-scoped filtra com `WHERE tenant_id = current_setting('app.tenant_id')::uuid`. Sem tenant, a view falha, de propósito.
- **Background:** `outbox_messages`, `inbox_messages` e `internal_commands` têm `tenant_id`. Quem grava a linha guarda o tenant atual, e o processador restaura esse tenant ao processar a mensagem. Eventos de integração herdam o tenant de quem publicou.
- **Sem tenant, não roda:** a fachada de um módulo tenant-scoped lança `TenantNotResolvedException` (HTTP 403) antes de executar qualquer coisa.
- **Unicidade por tenant:** índices únicos de negócio incluem `tenant_id`, como `(tenant_id, sku)`.

## Consequências

- Isolamento por construção, e o código de domínio e de aplicação não muda.
- Cada módulo tenant-scoped tem `TenantIsolationTests`: leitura e alteração por outro tenant, unicidade por tenant, chamada sem tenant e a verificação de que toda view filtra por tenant.
- Tabelas de entidades owned não precisam de `tenant_id`, porque o dono já filtra. Se uma view ler essa tabela, ela faz join com a tabela do dono e filtra por lá.
- Um broker externo (no lugar do `InMemoryEventsBus`) precisará levar o `tenant_id` no cabeçalho da mensagem.
- Endurecimento futuro, se precisar: Row-Level Security no PostgreSQL com um usuário de aplicação sem privilégios de superusuário.

## Ajustes posteriores

- [ADR 0034](0034-no-asynchronous-messaging.md): não há mais processamento em background nem barramento. O tenant é definido só no middleware da API e nos testes. O módulo Quadro é tenant-scoped e o Contas é global; o template `mmddd-module` não é mais usado.
- Decisão de 2026-12-11 (fase B1): **toda tabela de módulo tenant-scoped tem `tenant_id uuid NOT NULL`, sem exceção para tabelas owned.** Isso substitui a dispensa da seção Consequências. Coleções pequenas de ids (como os `TagIds` do cartão) ficam numa coluna `uuid[]` da tabela do dono, sem tabela owned. Os testes `Tabelas_DoSchemaQuadro_TemTenantId` e `IndicesUnicos_DoSchemaQuadro_ComecamPorTenantId` (`TenantIsolationAssertions`) garantem a regra.
