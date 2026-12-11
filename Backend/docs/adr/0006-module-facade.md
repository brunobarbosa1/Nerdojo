# 0006. Criar uma fachada entre a API e cada módulo

Origem: ADR 6 do repositório original. **Mantida** (com `CancellationToken` adicionado).

## Status

Aceito

## Contexto

Para maximizar a autonomia, cada módulo deve expor o mínimo possível.

## Decisão

Cada módulo expõe uma interface `I{Module}Module` em `Application/Contracts` com exatamente três métodos:

```csharp
Task ExecuteCommandAsync(ICommand command, CancellationToken cancellationToken = default);
Task<TResult> ExecuteCommandAsync<TResult>(ICommand<TResult> command, CancellationToken cancellationToken = default);
Task<TResult> ExecuteQueryAsync<TResult>(IQuery<TResult> query, CancellationToken cancellationToken = default);
```

A implementação (`{Module}Module` em Infrastructure) delega para `ModuleRequestExecutor`, que abre um escopo de DI por requisição no container do módulo. Cada módulo tem `{Module}Startup.Initialize(ModuleStartupContext)` e `StopAsync()`.

## Consequências

- A API só vê comandos, consultas e DTOs. Todo o resto é `internal`.
- Encapsulamento exige construtores e tipos internos, e testes que usam só a API pública.
