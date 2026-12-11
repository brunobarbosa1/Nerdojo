# 0028. Event sourcing opcional, por módulo, com Marten

Origem: README original §3.15 (módulo Payments com SQL Stream Store). **Modernizada.**

## Status

Aceito

## Contexto

Event sourcing traz histórico completo e projeções flexíveis, mas aumenta muito a complexidade (versionamento de eventos, projeções eventualmente consistentes, snapshots). Nem todo projeto precisa. O SQL Stream Store não é mais mantido.

## Decisão

- O padrão de módulo é **estado persistido com EF Core** (o template e o Catalog seguem esse padrão).
- Event sourcing é decidido **por módulo**, com ADR próprio no projeto, e só quando houver motivo de negócio: auditoria legal, necessidade de reconstruir estado no tempo, domínio naturalmente orientado a eventos (pagamentos, ledger).
- Quando usado: **Marten** sobre o mesmo PostgreSQL, schema do módulo. A skill `/event-sourced-module` descreve a implementação: agregado com `Apply`/`When`, `IAggregateStore`, projeções inline/assíncronas para o read model, integração com o outbox.
- Não misturar dois modelos de persistência no mesmo módulo.

## Consequências

- O template continua simples para a maioria dos projetos.
- A opção existe com caminho documentado, sem infraestrutura morta no código.
