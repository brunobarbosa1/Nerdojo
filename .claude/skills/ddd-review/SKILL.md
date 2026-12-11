---
name: ddd-review
description: Revisa as mudanças atuais (git diff) contra os ADRs, as convenções de DDD e o estilo de classe do projeto, apontando violações com arquivo, linha e correção. Use antes de commitar ou quando o usuário pedir revisão.
---

# Revisão DDD / arquitetura

Para diffs grandes, delegue ao subagente `ddd-reviewer` (contexto limpo). Para diffs pequenos, faça aqui:

1. `git diff` (e `git diff --staged`). Liste arquivos por camada/módulo.
2. Para cada arquivo, confira contra a convenção da camada (`docs/conventions/*`). Pontos que os testes **não** pegam e merecem atenção:
   - **Domínio anêmico**: lógica de decisão em handler/endpoint que deveria ser método do agregado ou Rule.
   - **Linguagem**: nomes que não estão em `docs/domain/glossary.md`; nomes técnicos (`Update`, `SetStatus`, `Manager`) no domínio.
   - **Fronteira de agregado**: um comando alterando dois agregados; agregado grande demais; coleção sem limite.
   - **Eventos**: efeito externo feito direto no handler em vez de via notificação/outbox; integration event com tipos de domínio ou faltando dados para os consumidores.
   - **Consistência**: handler de notificação ou de integration event alterando agregado (deve agendar internal command).
   - **Leitura**: consulta lendo tabela em vez de view, ou usando EF Core; SQL concatenado.
   - **Banco**: migração existente editada; coluna sem limite alinhado ao validator; unicidade sem índice único.
   - **Testes**: método público novo sem teste de sucesso; Rule nova sem teste de regra quebrada; caso de uso novo sem teste de integração.
   - **Decisões**: desvio de ADR sem ADR novo.
3. Responda com uma tabela `Severidade | Arquivo:linha | Problema | Correção sugerida` (Severidade: bloqueante / importante / sugestão), seguida de um resumo de uma linha. Não reescreva código que não foi pedido.
