---
name: kickoff
description: Inicia um projeto novo gerado deste template - descoberta de domínio (visão, linguagem ubíqua, bounded contexts, event storming), criação dos módulos e remoção do módulo de exemplo Catalog. Use no início do projeto ou quando docs/domain estiver vazio.
---

# Kickoff de projeto

Objetivo: sair com `docs/domain/` preenchido, módulos criados e o exemplo removido, **antes** de escrever regras de negócio.

## 1. Entender o problema (entrevista)

Pergunte ao usuário, em blocos curtos (use perguntas de múltipla escolha quando couber), e não avance com lacunas importantes:

- Qual problema o sistema resolve? Quem usa? O que é sucesso?
- Quais são os processos de negócio principais, do gatilho ao resultado?
- Quais palavras o negócio usa? (Anote diferenças de sentido entre áreas: são pistas de bounded contexts.)
- Onde está a vantagem competitiva (core) e o que é commodity (genérico: identidade, pagamentos, e-mail)?
- Regras que **nunca** podem ser violadas (invariantes)?
- Integrações externas?
- Uma instalação atende várias contas de cliente (SaaS)? Se sim, quais módulos guardam dados de uma conta (tenant-scoped) e quais são globais? (ADR 0033)
- Já existe material de domínio (especificação, sistema antigo, briefing em `docs/domain/`)? Se sim, leia tudo antes e use as perguntas só para confirmar e preencher lacunas.

## 2. Escrever o domínio

Crie/atualize, em português:

- `docs/domain/vision.md`: problema, usuários, objetivos, fora de escopo.
- `docs/domain/glossary.md`: termo | definição | contexto. Remova as linhas do Catalog.
- `docs/domain/event-storming.md`: para cada processo, sequência em Mermaid `flowchart LR` com ator → comando → agregado → evento de domínio → política ("quando X, então Y") → próximo comando. Marque eventos que cruzam contextos.
- `docs/domain/context-map.md`: bounded contexts, tipo (core/supporting/generic), quem publica/consome quais eventos (Mermaid). Subdomínios genéricos: indique se serão um módulo ou um produto externo.
- `docs/domain/modules/{module}.md` para cada módulo: agregados, invariantes, comandos, consultas, eventos publicados/consumidos (mesmo formato de `catalog.md`) e se é tenant-scoped.

Mostre o mapa de contextos e a lista de módulos ao usuário e **peça confirmação** antes do passo 3.

## 3. Criar os módulos

Para cada bounded context aprovado, rode a skill `/new-module`. Comece pelo core domain.

## 4. Remover o exemplo Catalog

Depois que pelo menos um módulo real existir:

1. `dotnet sln Service.Kanban.Study.slnx remove` para os 7 projetos de `src/Modules/Catalog/**`.
2. Apague `src/Modules/Catalog/`, `src/API/Service.Kanban.Study.API/Modules/Catalog/` e `docs/domain/modules/catalog.md`.
3. Em `src/API/.../Configuration/Modules/ModulesConfiguration.cs`, remova as linhas do Catalog (usings, MigrationScripts, AddModules, InitializeModules, StopModulesAsync).
4. Remova as `ProjectReference` do Catalog em `src/API/...API.csproj` e `src/Tests/ArchTests/...ArchTests.csproj`.
5. Mantenha os BuildingBlocks e as convenções: as skills passam a apontar para o primeiro módulo real como referência. Atualize as menções a "Catalog" nas skills e em `docs/conventions` para o novo módulo de referência.
6. `/verify`.

## 5. Registrar decisões do projeto

Crie ADRs (`/new-adr`) para decisões específicas deste projeto: divisão de módulos (substitui o exemplo do ADR 0004), event sourcing em algum módulo (ADR 0028), provedor de identidade (ADR 0026), qualquer desvio do template.
