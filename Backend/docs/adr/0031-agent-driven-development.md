# 0031. Desenvolvimento guiado por agentes: instrução + verificação executável

Origem: nova.

## Status

Aceito (ajustado por ADR 0034 e ADR 0035)

## Contexto

Este template é usado com Claude Code. Agentes seguem bem instruções curtas e exemplos reais, e se corrigem bem quando recebem um erro concreto. Instruções longas sem verificação são ignoradas aos poucos.

## Decisão

Três camadas:

1. **Contexto**: `CLAUDE.md` curto (regras inegociáveis + mapa), `docs/conventions/*` (estilo detalhado), `docs/adr/*` (porquês), `docs/domain/*` (linguagem ubíqua e mapa de contextos do projeto).
2. **Procedimentos**: skills em `.claude/skills/` para cada tarefa recorrente (`/kickoff`, `/new-module`, `/new-aggregate`, `/new-command`, `/new-query`, `/new-domain-event`, `/new-integration-event`, `/new-business-rule`, `/new-value-object`, `/new-migration`, `/new-adr`, `/ddd-review`, `/verify`, `/event-sourced-module`). Cada skill aponta para um arquivo real do módulo Catalog como modelo.
3. **Verificação**: testes de arquitetura (ADR 0017) + hook `Stop` do Claude Code que roda build e testes de arquitetura quando há `.cs` alterado e devolve as falhas ao agente. Subagente `ddd-reviewer` revisa diffs contra convenções e ADRs.
   - O hook (`.claude/hooks/verify-architecture.sh`, na raiz do monorepo) entra em `Backend/`, onde fica a solução, e só verifica quando o `git status` mostra `.cs`, `.csproj`, `.props`, `.sql` ou `.slnx` alterados.
   - Em falha, sai com código 2: o Claude Code mostra os erros ao agente, que continua trabalhando.
   - Depois de 3 falhas seguidas na mesma sessão, o hook desiste e pede que o agente rode `/verify` e reporte as falhas ao usuário, para não entrar em laço infinito.

## Consequências

- O agente começa todo projeto sabendo como implementar; desvios viram erro de teste, não discussão.
- Manter skills, convenções e testes coerentes entre si é parte do trabalho: mudou uma convenção → atualize a skill e o teste no mesmo PR, com ADR.

## Ajustes posteriores

- [ADR 0034](0034-no-asynchronous-messaging.md): os skills `/kickoff`, `/new-integration-event` e `/event-sourced-module` foram removidos, e os skills apontam para os módulos Contas e Quadro como modelo.
- [ADR 0035](0035-portuguese-domain-language-no-comments-and-security-tests.md): o agente `security-reviewer` revisa o diff ao fim de cada fase.
