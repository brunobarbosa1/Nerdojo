# 0019. Pipeline de comandos próprio no lugar do MediatR

Origem: README original §3.4 (mediator) e §3.6 (decorators de logging, validação e unit of work). **Nova decisão de implementação; o comportamento foi mantido.**

## Status

Aceito (ajustado por ADR 0034)

## Contexto

O original usava MediatR + decorators do Autofac. O MediatR passou a ter licença comercial em 2025, e o próprio README aponta a desvantagem do mediator: é difícil saber qual classe trata a requisição.

## Opções consideradas

1. MediatR (licença comercial).
2. Mediator com source generator / Wolverine: mais uma dependência com modelo próprio.
3. Pipeline próprio, pequeno e explícito.

## Decisão

Opção 3. `CommandProcessingPipeline` (BuildingBlocks.Infrastructure) executa, nesta ordem, para **todo** comando (público ou interno):

1. escopo de log (módulo, id do comando, correlation id);
2. validators FluentValidation do comando → `InvalidCommandException`;
3. o `ICommandHandler`;
4. marca o internal command como processado (mesma transação);
5. unit of work: despacha eventos de domínio (handlers + outbox) e `SaveChanges`.

Consultas passam por `ModuleRequestExecutor` direto para o `IQueryHandler`. Handlers são encontrados pela interface fechada (`ICommandHandler<TCommand>`), sem MediatR.

## Consequências

- Zero dependências de mediator; o fluxo inteiro cabe em um arquivo legível.
- Handlers nunca chamam `SaveChanges`, nunca validam formato, nunca logam entrada/saída: o pipeline faz.
- Um novo comportamento transversal entra no pipeline (com ADR), não em decorators espalhados.

## Ajustes posteriores

- [ADR 0034](0034-no-asynchronous-messaging.md): o pipeline não marca mais internal commands; o unit of work despacha eventos de domínio só para os handlers síncronos e chama `SaveChanges`.
