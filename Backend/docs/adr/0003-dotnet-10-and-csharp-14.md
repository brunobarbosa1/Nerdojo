# 0003. Usar .NET 10 (LTS) e C# 14

Origem: ADR 3 do repositório original (.NET Core / C#). **Modernizada**: o original estava em .NET 8.

## Status

Aceito

## Contexto

Um monólito usa uma única plataforma. Em dezembro de 2026, o .NET 10 é a versão LTS (suporte de 3 anos) e o .NET 11 é STS (2 anos). Os templates pessoais devem priorizar estabilidade e suporte longo.

## Decisão

- `net10.0` em todos os projetos (`Directory.Build.props`), SDK fixado em `global.json` com `rollForward: latestFeature`.
- C# 14 (padrão do SDK). Recursos usados: file-scoped namespaces, primary constructors (serviços de aplicação/infraestrutura), records, collection expressions, raw string literals.
- Nullable reference types habilitado em toda a solução.
- Pacotes gerenciados centralmente em `Directory.Packages.props`.

## Consequências

- Migrar para o próximo LTS (.NET 12) é trocar `TargetFramework` e `global.json` e revisar pacotes.
- Recursos de C# 15 (ex.: union types) só entram com um novo ADR.
