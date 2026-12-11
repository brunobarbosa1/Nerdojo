# Módulo Catalog (exemplo de referência)

Existe para mostrar cada padrão funcionando de ponta a ponta. Remova quando o primeiro módulo real existir (skill `/kickoff`).

| Item | Conteúdo |
|---|---|
| Agregado | `Product` (filha: `PriceChange`) |
| Value objects | `Sku`, `ProductStatus`, `Money` (SharedKernel) |
| Invariantes | SKU único; nome obrigatório; SKU com formato válido; produto descontinuado não muda; dinheiro não negativo e moeda ISO |
| Comandos | `CreateProduct`, `ChangeProductPrice`, `DiscontinueProduct`; interno `SendProductCreatedEmail` |
| Consultas | `GetProductDetails`, `GetProducts` |
| Eventos de domínio | `ProductCreated`, `ProductPriceChanged`, `ProductDiscontinued` |
| Integration events publicados | `ProductCreatedIntegrationEvent`, `ProductDiscontinuedIntegrationEvent` |
| Integration events consumidos | nenhum |
