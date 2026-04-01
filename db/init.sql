-- PrintTracker initial schema for PostgreSQL
-- This is a reference script. The app auto-migrates via EF Core on startup.

CREATE TABLE IF NOT EXISTS "Users" (
    "Id"            SERIAL PRIMARY KEY,
    "Email"         VARCHAR(256) NOT NULL UNIQUE,
    "Nickname"      VARCHAR(100) NOT NULL,
    "PasswordHash"  TEXT NOT NULL,
    "Role"          VARCHAR(20) NOT NULL DEFAULT 'User',
    "IsActive"      BOOLEAN NOT NULL DEFAULT TRUE,
    "CreatedAt"     TIMESTAMP WITH TIME ZONE NOT NULL DEFAULT NOW()
);

CREATE TABLE IF NOT EXISTS "Orders" (
    "Id"              SERIAL PRIMARY KEY,
    "Name"            VARCHAR(300) NOT NULL,
    "ScreenshotPath"  VARCHAR(500),
    "ModelFileLink"   VARCHAR(1000),
    "Description"     TEXT,
    "TotalItems"      INTEGER NOT NULL DEFAULT 0,
    "IsActive"        BOOLEAN NOT NULL DEFAULT TRUE,
    "CreatedAt"       TIMESTAMP WITH TIME ZONE NOT NULL DEFAULT NOW(),
    "EtaDate"         TIMESTAMP WITH TIME ZONE
);

CREATE INDEX IF NOT EXISTS "IX_Orders_IsActive" ON "Orders" ("IsActive");

CREATE TABLE IF NOT EXISTS "Commitments" (
    "Id"              SERIAL PRIMARY KEY,
    "OrderId"         INTEGER NOT NULL REFERENCES "Orders"("Id") ON DELETE CASCADE,
    "UserId"          INTEGER NOT NULL REFERENCES "Users"("Id") ON DELETE CASCADE,
    "ItemsCommitted"  INTEGER NOT NULL DEFAULT 0,
    "ItemsPrinted"    INTEGER NOT NULL DEFAULT 0,
    "ItemsSent"       INTEGER NOT NULL DEFAULT 0,
    "TrackingIds"     VARCHAR(2000),
    "CreatedAt"       TIMESTAMP WITH TIME ZONE NOT NULL DEFAULT NOW(),
    "UpdatedAt"       TIMESTAMP WITH TIME ZONE NOT NULL DEFAULT NOW()
);

-- Seed default admin (password: Admin123!)
INSERT INTO "Users" ("Email", "Nickname", "PasswordHash", "Role", "IsActive", "CreatedAt")
VALUES ('admin@printtracker.local', 'Admin',
        '$2a$11$placeholder_hash_replaced_by_ef_migration',
        'Admin', TRUE, '2026-01-01T00:00:00Z')
ON CONFLICT ("Email") DO NOTHING;
