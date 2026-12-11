# 0029. Logging: abstrações nos módulos, Serilog no host

Origem: README original §3.6 (Serilog com enrichers por comando). **Modernizada.**

## Status

Aceito

## Decisão

- Módulos dependem só de `Microsoft.Extensions.Logging.Abstractions` (`ILogger<T>`). O host fornece o `ILoggerFactory`.
- O pipeline de comandos abre um escopo com `Module`, `CommandId` e `CorrelationId` em todo comando.
- O host usa Serilog (`AddSerilog`), console com `[{Module}]` no template; configuração por `Serilog` no appsettings.
- `X-Correlation-ID` entra/sai pelo `CorrelationIdMiddleware`.
- Regras de negócio quebradas e validação logam `Warning`; falhas inesperadas `Error`.

## Consequências

- Trocar Serilog por OpenTelemetry ou outro provedor não toca nos módulos.
