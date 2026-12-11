CREATE TABLE contas.credenciais (
    id                     uuid         PRIMARY KEY REFERENCES contas.contas (id) DEFERRABLE INITIALLY DEFERRED,
    user_name              varchar(256) NOT NULL,
    normalized_user_name   varchar(256) NOT NULL,
    email                  varchar(256) NOT NULL,
    normalized_email       varchar(256) NOT NULL,
    email_confirmed        boolean      NOT NULL,
    password_hash          text         NOT NULL,
    security_stamp         text         NOT NULL,
    concurrency_stamp      text         NOT NULL,
    phone_number           text,
    phone_number_confirmed boolean      NOT NULL,
    two_factor_enabled     boolean      NOT NULL,
    lockout_end            timestamptz,
    lockout_enabled        boolean      NOT NULL,
    access_failed_count    integer      NOT NULL
);

CREATE UNIQUE INDEX ux_credenciais_normalized_user_name ON contas.credenciais (normalized_user_name);
CREATE UNIQUE INDEX ux_credenciais_normalized_email ON contas.credenciais (normalized_email);
