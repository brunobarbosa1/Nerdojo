-- Products belong to a tenant (ADR 0033). Generated only with `dotnet new mmddd --multitenant`;
-- it also shows how to turn an existing table tenant-scoped.
-- EF Core fills tenant_id (shadow property) and filters by it; the view filters by the session tenant.
ALTER TABLE catalog.products ADD COLUMN tenant_id uuid NOT NULL;

CREATE INDEX ix_products_tenant_id ON catalog.products (tenant_id);

-- Uniqueness is per tenant: two customer accounts may use the same SKU.
DROP INDEX catalog.ux_products_sku;
CREATE UNIQUE INDEX ux_products_tenant_id_sku ON catalog.products (tenant_id, sku);

CREATE OR REPLACE VIEW catalog.v_products AS
SELECT id,
       sku,
       name,
       price_amount,
       price_currency,
       status,
       created_at
FROM catalog.products
WHERE tenant_id = current_setting('app.tenant_id')::uuid;
