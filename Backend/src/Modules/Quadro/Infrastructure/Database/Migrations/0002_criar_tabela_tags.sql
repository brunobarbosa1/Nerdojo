CREATE TABLE quadro.tags (
    id        uuid        PRIMARY KEY,
    tenant_id uuid        NOT NULL,
    nome      varchar(30) NOT NULL,
    cor       varchar(20) NOT NULL
);

CREATE INDEX ix_tags_tenant_id ON quadro.tags (tenant_id);
CREATE UNIQUE INDEX ux_tags_tenant_id_nome ON quadro.tags (tenant_id, lower(nome));

CREATE VIEW quadro.v_tags AS
SELECT id, nome, cor
FROM quadro.tags
WHERE tenant_id = current_setting('app.tenant_id')::uuid;
