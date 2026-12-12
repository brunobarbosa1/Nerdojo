CREATE TABLE quadro.cartoes (
    id        uuid                    PRIMARY KEY,
    tenant_id uuid                    NOT NULL,
    titulo    varchar(100)            NOT NULL,
    descricao varchar(2000),
    coluna    varchar(20)             NOT NULL,
    posicao   varchar(50) COLLATE "C" NOT NULL,
    tag_ids   uuid[]                  NOT NULL
);

CREATE INDEX ix_cartoes_tenant_id_coluna_posicao ON quadro.cartoes (tenant_id, coluna, posicao);

CREATE VIEW quadro.v_cartoes AS
SELECT id, titulo, descricao, coluna, posicao, tag_ids
FROM quadro.cartoes
WHERE tenant_id = current_setting('app.tenant_id')::uuid;

CREATE OR REPLACE VIEW quadro.v_tags AS
SELECT tag.id,
       tag.nome,
       tag.cor,
       (SELECT count(*)::int
        FROM quadro.cartoes AS cartao
        WHERE cartao.tenant_id = tag.tenant_id
          AND cartao.tag_ids @> ARRAY[tag.id]) AS quantidade_de_cartoes
FROM quadro.tags AS tag
WHERE tag.tenant_id = current_setting('app.tenant_id')::uuid;
