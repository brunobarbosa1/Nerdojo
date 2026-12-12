ALTER TABLE quadro.cartoes
    ADD COLUMN criado_em timestamptz NOT NULL DEFAULT now(),
    ADD COLUMN movido_em timestamptz NOT NULL DEFAULT now();

ALTER TABLE quadro.cartoes
    ALTER COLUMN criado_em DROP DEFAULT,
    ALTER COLUMN movido_em DROP DEFAULT;

CREATE OR REPLACE VIEW quadro.v_cartoes AS
SELECT id, titulo, descricao, coluna, posicao, tag_ids, criado_em, movido_em
FROM quadro.cartoes
WHERE tenant_id = current_setting('app.tenant_id')::uuid;

UPDATE quadro.tags
SET cor = CASE cor
        WHEN 'amarelo' THEN 'ambar'
        WHEN 'roxo' THEN 'violeta'
        WHEN 'cinza' THEN 'ciano'
    END
WHERE cor IN ('amarelo', 'roxo', 'cinza');
