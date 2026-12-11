# 0024. Processamento em background com PeriodicTimer

Origem: README original §3.7 (Quartz.NET). **Modernizada.**

## Status

Substituído por [ADR 0034](0034-no-asynchronous-messaging.md)

## Decisão

`ModuleBackgroundProcessing` roda um laço com `PeriodicTimer` por módulo (intervalo padrão 2 s), chamando outbox → inbox → internal commands. Configurável por `ModuleProcessingOptions` (intervalo, lote, tentativas); `ModuleProcessingOptions.Disabled` desliga o laço (testes).

Jobs agendados de negócio (ex.: "expirar assinaturas toda meia-noite") são **comandos recorrentes**: um `BackgroundService` no módulo que envia o comando pelo pipeline em horário definido. Se a necessidade crescer (cron, persistência de agenda, clustering), avaliar Quartz.NET ou TickerQ com novo ADR.

## Consequências

- Sem dependência externa para o caso comum.
- Combinado com advisory locks, funciona com várias instâncias.
