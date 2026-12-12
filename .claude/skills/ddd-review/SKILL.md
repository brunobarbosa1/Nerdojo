---
name: ddd-review
description: Revisa as mudanças atuais (git diff) contra os ADRs, as convenções de DDD e o estilo de classe do projeto, apontando violações com arquivo, linha e correção. Use antes de commitar ou quando o usuário pedir revisão.
---

# Revisão DDD / arquitetura

Para diffs grandes, delegue ao subagente `ddd-reviewer` (contexto limpo). Para diffs pequenos, faça aqui:

1. `git diff` (e `git diff --staged`). Liste arquivos por camada e módulo.
2. Para cada arquivo, confira contra a convenção da camada (`Backend/docs/conventions/*`). Pontos que os testes **não** pegam e merecem atenção:
   - **Domínio anêmico**: lógica de decisão em handler ou controller que deveria ser método do agregado ou Rule.
   - **Linguagem**: nomes que não estão em `docs/domain/glossary.md`; termo de negócio em inglês ou sufixo de padrão em português; nomes técnicos (`Update`, `SetStatus`, `Manager`) no domínio (ADR 0035).
   - **Fronteira de agregado**: um comando alterando dois agregados sem evento de domínio; agregado grande demais; coleção sem limite.
   - **Eventos**: efeito fora da transação (e-mail, outro módulo) feito direto no handler; não há outbox (ADR 0034).
   - **Módulos**: qualquer dependência entre Contas e Quadro além do `tenant_id`.
   - **Tenant**: `tenantId` em comando, query, request ou agregado; view sem filtro de `app.tenant_id`; índice único sem `tenant_id` (ADR 0033).
   - **Leitura**: consulta lendo tabela em vez de view, ou usando EF Core; SQL concatenado.
   - **Banco**: migração existente editada; coluna sem limite alinhado ao validator; unicidade sem índice único.
   - **Testes**: teste de segurança da seção 4 do plano faltando; teste unitário ou de funcionalidade criado (não deveria existir, ADR 0035; única exceção: `PosicaoTests`, ADR 0039).
   - **Decisões**: desvio de ADR sem ADR novo.
3. Responda com uma tabela `Severidade | Arquivo:linha | Problema | Correção sugerida` (Severidade: bloqueante / importante / sugestão), seguida de um resumo de uma linha. Não reescreva código que não foi pedido.
