# Visão geral da arquitetura

## Contêineres (C4 nível 2)

```mermaid
flowchart LR
    browser[Navegador<br/>front React] -->|cookie httpOnly __Host-access_token| proxy
    proxy[Nginx<br/>front estático + proxy /api] --> api
    subgraph host[Processo único: Service.Kanban.Study.API]
        api[API<br/>Controllers, permissões, tenant da claim]
        api --> contas[Módulo Contas<br/>global]
        api --> quadro[Módulo Quadro<br/>por tenant]
    end
    contas --> db[(PostgreSQL<br/>schema contas)]
    quadro --> db2[(PostgreSQL<br/>schema quadro)]
```

Os módulos não conversam entre si (ADR 0034). O único dado em comum é o `tenant_id` (= `ContaId`), que a API tira da claim do token e passa adiante como tenant ambiente (ADR 0033). O Nginx só existe em produção (ADR 0042); em desenvolvimento, o Vite faz o proxy de `/api`.

## Dentro de um módulo (C4 nível 3)

```mermaid
flowchart TB
    subgraph Module[Módulo]
        facade[I{Modulo}Module<br/>Application/Contracts]
        subgraph Write[Escrita]
            pipeline[CommandProcessingPipeline<br/>log → validação → trava da conta → handler → UoW]
            handler[CommandHandler]
            agg[Agregado<br/>Domain]
            repo[Repository<br/>EF Core]
            deh[DomainEventHandler<br/>mesma transação]
        end
        subgraph Read[Leitura]
            qh[QueryHandler<br/>Dapper + SQL]
            views[(views v_*<br/>filtradas por tenant)]
        end
    end
    facade --> pipeline --> handler --> agg
    handler --> repo
    pipeline -->|eventos de domínio| deh
    facade --> qh --> views
```

## Fluxo de um comando com evento de domínio

```mermaid
sequenceDiagram
    participant API
    participant Pipeline as Pipeline (Quadro)
    participant Tag as Tag (agregado)
    participant Handler as TagExcluidaDomainEventHandler
    participant DB as PostgreSQL (quadro)

    API->>Pipeline: ExcluirTagCommand (tenant da claim)
    Pipeline->>Pipeline: validators
    Pipeline->>DB: BEGIN + trava da conta (ADR 0038)
    Pipeline->>Tag: tag.Excluir() → TagExcluidaDomainEvent
    Pipeline->>Handler: despacha o evento (unit of work)
    Handler->>Handler: cartao.RemoverTag(tagId) em cada cartão
    Pipeline->>DB: SaveChanges + COMMIT (1 transação: tag e cartões)
    Pipeline-->>API: 204
```

## Mapa de dependências entre projetos

```
API ──► Modules.{M}.Application (contratos, comandos, consultas)
API ──► Modules.{M}.Infrastructure (só Configuration/Modules)
Modules.{M}.Infrastructure ──► Modules.{M}.Application ──► Modules.{M}.Domain ──► BuildingBlocks.Domain
Modules.{M}.Infrastructure ──► BuildingBlocks.Infrastructure ──► BuildingBlocks.Application
Modules.{M} ──X── Modules.{Outro}   (proibido: Modules_DoNotDependOn_OtherModules)
```
