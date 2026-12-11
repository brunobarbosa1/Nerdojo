CREATE TABLE contas.contas (
    id        uuid         PRIMARY KEY,
    nome      varchar(80)  NOT NULL,
    email     varchar(254) NOT NULL,
    criada_em timestamptz  NOT NULL
);

CREATE UNIQUE INDEX ux_contas_email ON contas.contas (email);

CREATE VIEW contas.v_contas AS
SELECT id, nome, email, criada_em
FROM contas.contas;
