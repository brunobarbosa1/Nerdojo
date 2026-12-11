-- Module infrastructure: schema + outbox, inbox and internal commands (ADR 0018, 0020).
-- tenant_id: tenant the message belongs to, restored when it is processed (ADR 0033). NULL = no tenant.
CREATE SCHEMA IF NOT EXISTS catalog;

CREATE TABLE catalog.outbox_messages (
    id             uuid        PRIMARY KEY,
    occurred_on    timestamptz NOT NULL,
    type           text        NOT NULL,
    data           jsonb       NOT NULL,
    tenant_id      uuid        NULL,
    processed_date timestamptz NULL,
    error          text        NULL,
    attempts       integer     NOT NULL DEFAULT 0
);

CREATE INDEX ix_outbox_messages_pending ON catalog.outbox_messages (occurred_on) WHERE processed_date IS NULL;

CREATE TABLE catalog.inbox_messages (
    id             uuid        PRIMARY KEY,
    occurred_on    timestamptz NOT NULL,
    type           text        NOT NULL,
    data           jsonb       NOT NULL,
    tenant_id      uuid        NULL,
    processed_date timestamptz NULL,
    error          text        NULL,
    attempts       integer     NOT NULL DEFAULT 0
);

CREATE INDEX ix_inbox_messages_pending ON catalog.inbox_messages (occurred_on) WHERE processed_date IS NULL;

CREATE TABLE catalog.internal_commands (
    id             uuid        PRIMARY KEY,
    enqueue_date   timestamptz NOT NULL,
    type           text        NOT NULL,
    data           jsonb       NOT NULL,
    tenant_id      uuid        NULL,
    processed_date timestamptz NULL,
    error          text        NULL,
    attempts       integer     NOT NULL DEFAULT 0
);

CREATE INDEX ix_internal_commands_pending ON catalog.internal_commands (enqueue_date) WHERE processed_date IS NULL;
