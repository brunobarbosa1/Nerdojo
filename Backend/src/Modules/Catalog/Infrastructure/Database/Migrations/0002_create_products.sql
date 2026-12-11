-- Write model: tables mapped by EF Core. Read model: views queried by Dapper (ADR 0009).
CREATE TABLE catalog.products (
    id             uuid          PRIMARY KEY,
    sku            varchar(32)   NOT NULL,
    name           varchar(200)  NOT NULL,
    price_amount   numeric(18,2) NOT NULL,
    price_currency varchar(3)    NOT NULL,
    status         varchar(32)   NOT NULL,
    created_at     timestamptz   NOT NULL
);

CREATE UNIQUE INDEX ux_products_sku ON catalog.products (sku);

CREATE TABLE catalog.product_price_changes (
    id                 uuid          PRIMARY KEY,
    product_id         uuid          NOT NULL REFERENCES catalog.products (id),
    old_price_amount   numeric(18,2) NOT NULL,
    old_price_currency varchar(3)    NOT NULL,
    new_price_amount   numeric(18,2) NOT NULL,
    new_price_currency varchar(3)    NOT NULL,
    changed_at         timestamptz   NOT NULL
);

CREATE INDEX ix_product_price_changes_product_id ON catalog.product_price_changes (product_id);

CREATE VIEW catalog.v_products AS
SELECT id,
       sku,
       name,
       price_amount,
       price_currency,
       status,
       created_at
FROM catalog.products;
