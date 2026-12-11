CREATE SCHEMA IF NOT EXISTS quadro;

CREATE TABLE quadro.outbox_messages (
    id             uuid        PRIMARY KEY,
    occurred_on    timestamptz NOT NULL,
    type           text        NOT NULL,
    data           jsonb       NOT NULL,
    tenant_id      uuid        NULL,
    processed_date timestamptz NULL,
    error          text        NULL,
    attempts       integer     NOT NULL DEFAULT 0
);

CREATE INDEX ix_outbox_messages_pending ON quadro.outbox_messages (occurred_on) WHERE processed_date IS NULL;

CREATE TABLE quadro.inbox_messages (
    id             uuid        PRIMARY KEY,
    occurred_on    timestamptz NOT NULL,
    type           text        NOT NULL,
    data           jsonb       NOT NULL,
    tenant_id      uuid        NULL,
    processed_date timestamptz NULL,
    error          text        NULL,
    attempts       integer     NOT NULL DEFAULT 0
);

CREATE INDEX ix_inbox_messages_pending ON quadro.inbox_messages (occurred_on) WHERE processed_date IS NULL;

CREATE TABLE quadro.internal_commands (
    id             uuid        PRIMARY KEY,
    enqueue_date   timestamptz NOT NULL,
    type           text        NOT NULL,
    data           jsonb       NOT NULL,
    tenant_id      uuid        NULL,
    processed_date timestamptz NULL,
    error          text        NULL,
    attempts       integer     NOT NULL DEFAULT 0
);

CREATE INDEX ix_internal_commands_pending ON quadro.internal_commands (enqueue_date) WHERE processed_date IS NULL;
