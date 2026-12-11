# 0008. Permitir que comandos retornem resultado

Origem: ADR 8 do repositório original. **Mantida.**

## Status

Aceito

## Contexto

CQS diz que comandos não retornam nada, mas é comum precisar do id do recurso criado na mesma requisição.

## Decisão

Existem `ICommand` (sem resultado) e `ICommand<TResult>`. Use `ICommand<TResult>` **apenas** para devolver o id de um agregado criado ou um resultado que só existe por causa do efeito colateral (ex.: token de autenticação).

## Consequências

- Duas variantes de handler e de pipeline.
- Não use resultado de comando como atalho para consulta: leia com uma Query.
