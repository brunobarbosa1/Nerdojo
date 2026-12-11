# 0023. System.Text.Json para serialização

Origem: README original §4 (Newtonsoft.Json). **Modernizada.**

## Status

Aceito

## Decisão

Outbox, inbox e internal commands usam `System.Text.Json` com uma única configuração (`JsonSerialization.Options`, padrão General). Records posicionais são desserializados pelo construtor; propriedades `init` das bases são preenchidas depois.

## Consequências

- Sem dependência externa; desempenho melhor.
- Tipos serializados precisam de construtor público cujos parâmetros batem com as propriedades (já é o caso dos records). Não usar construtor privado nesses tipos.
- Renomear uma notificação, internal command ou integration event quebra mensagens pendentes: processe a fila antes do deploy ou mantenha o nome antigo.
