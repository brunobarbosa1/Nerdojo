# 0023. System.Text.Json para serialização

Origem: README original §4 (Newtonsoft.Json). **Modernizada.**

## Status

Aceito (ajustado por ADR 0034)

## Decisão

Outbox, inbox e internal commands usam `System.Text.Json` com uma única configuração (`JsonSerialization.Options`, padrão General). Records posicionais são desserializados pelo construtor; propriedades `init` das bases são preenchidas depois.

## Consequências

- Sem dependência externa; desempenho melhor.
- Tipos serializados precisam de construtor público cujos parâmetros batem com as propriedades (já é o caso dos records). Não usar construtor privado nesses tipos.
- Renomear uma notificação, internal command ou integration event quebra mensagens pendentes: processe a fila antes do deploy ou mantenha o nome antigo.

## Ajustes posteriores

- [ADR 0034](0034-no-asynchronous-messaging.md): outbox, inbox e internal commands saíram, e com eles `JsonSerialization`. System.Text.Json continua sendo o serializador da API.
