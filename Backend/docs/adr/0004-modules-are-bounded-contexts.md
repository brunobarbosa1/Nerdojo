# 0004. Dividir o sistema em módulos, um por bounded context

Origem: ADR 4 do repositório original ("dividir em 4 módulos"). **Mantida e generalizada**: o original fixava Meetings, Administration, Payments e UserAccess.

## Status

Aceito (ajustado por ADR 0034)

## Contexto

Precisamos de autonomia entre partes do domínio. Um módulo único com submódulos é mais simples no começo, mas tende a perder fronteiras.

## Decisão

Cada **bounded context** (identificado na descoberta de domínio, skill `/kickoff`) vira **um módulo** em `src/Modules/{Module}` com quatro projetos:

| Projeto | Conteúdo | Quem pode referenciar |
|---|---|---|
| `Domain` | Modelo de domínio (agregados, VOs, eventos, regras) | Application do próprio módulo |
| `Application` | Casos de uso (comandos, consultas, handlers), contrato do módulo | Infrastructure do próprio módulo, API |
| `Infrastructure` | EF Core, repositórios, migrações, composition root | API (só `Configuration/Modules`) |
| `IntegrationEvents` | Contratos publicados para outros módulos | Qualquer módulo |

O módulo `Catalog` é um exemplo de referência e pode ser removido (skill `/kickoff`).

## Consequências

- Mais projetos e código de infraestrutura (mitigado pelos BuildingBlocks e pelo template `mmddd-module`).
- Cada módulo evolui de forma independente; dados também são separados (ADR 0018).
- Subdomínios genéricos (ex.: identidade) podem ser delegados a produtos prontos em vez de virar módulo.

## Ajustes posteriores

- [ADR 0034](0034-no-asynchronous-messaging.md): os módulos têm três projetos (`Domain`, `Application`, `Infrastructure`); o projeto `IntegrationEvents` saiu, e nenhum módulo referencia outro. O exemplo Catalog e o skill `/kickoff` foram removidos, e o template `mmddd-module` não é mais usado: o skill `/new-module` copia o esqueleto do módulo Quadro.
