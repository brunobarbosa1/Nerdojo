---
name: verify
description: Valida o trabalho antes de concluir - build Release sem avisos, testes de arquitetura e de segurança, e checklist de documentação. Use ao terminar qualquer mudança de código.
---

# Verificar

Rode dentro de `Backend/`, nesta ordem, e corrija cada falha antes de seguir:

```bash
dotnet build -c Release -nologo                                   # zero erros e zero avisos
dotnet test -c Release --no-build --filter "FullyQualifiedName~ArchTests"
dotnet test -c Release --no-build --filter "FullyQualifiedName~IntegrationTests"   # segurança; precisa de Docker. Se não houver, avise o usuário
```

Ao corrigir:

- Aviso de analyzer: corrija o código. Só suprima com justificativa no `.editorconfig` se a regra for comprovadamente inadequada, e diga ao usuário.
- Teste de arquitetura: a mensagem traz a regra e os tipos. Ajuste o código à convenção (`docs/conventions/*`). **Nunca** altere `ModuleArchitectureTestsBase` ou `SolutionArchitectureTests` para passar.
- `SourceFiles_HaveNoComments`: a mensagem lista `arquivo:linha`. Tire o comentário; se ele explicava uma decisão, leve-a para um ADR.
- Teste de segurança falhando por mapeamento: confira o `EntityTypeConfiguration` contra o SQL da migração.

Checklist final (responda para si mesmo):

- [ ] Banco mudou → nova migração criada (nenhuma existente editada)?
- [ ] Modelo mudou → `docs/domain/modules/{modulo}.md` e `glossary.md` atualizados?
- [ ] Decisão nova ou desvio → ADR criado?
- [ ] Action nova → `[HasPermission]` (ou `[AllowAnonymous]` justificado) e permissão em `{Modulo}Permissions`?
- [ ] Nomes em português com sufixo em inglês, sem comentários?
- [ ] Testes de segurança da seção 4 do plano que tocam esta mudança existem?

Reporte ao usuário o resultado de cada comando (passou/falhou) em poucas linhas.
