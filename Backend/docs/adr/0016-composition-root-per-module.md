# 0016. Um container de DI (composition root) por módulo

Origem: ADR 16 do repositório original. **Modernizada**: Autofac substituído pelo container nativo (`Microsoft.Extensions.DependencyInjection`).

## Status

Aceito (ajustado por ADR 0034)

## Contexto

Um container único acopla o host a todas as dependências de todos os módulos.

## Decisão

- Cada módulo constrói seu próprio `ServiceProvider` em `{Module}Startup.Initialize` e o guarda em `{Module}CompositionRoot` (estático, interno).
- O registro é **por convenção** (`AddModuleInfrastructure<TContext>`): handlers, validators, notificações, implementações de interfaces do Domain/Application (repositórios, serviços de domínio, portas). Novos tipos funcionam sem tocar em código de composição.
- `ValidateOnBuild` e `ValidateScopes` ligados: dependência faltando quebra na inicialização, não em produção.
- Por que não Autofac: o container nativo cobre o necessário; os decorators do original viraram um pipeline explícito (ADR 0019).

## Consequências

- Autonomia de módulo; adicionar dependência a um módulo não afeta os outros.
- Classes registradas precisam de construtor público (a classe pode ser `internal`).
- O host registra apenas a fachada `I{Module}Module`.

## Ajustes posteriores

- [ADR 0034](0034-no-asynchronous-messaging.md): o registro por convenção não inclui mais notificações nem integration event handlers.
