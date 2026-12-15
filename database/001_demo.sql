-- Run only in a dedicated, empty demo database.
SET XACT_ABORT ON;
IF DB_NAME() <> N'AutoSphereDemo' THROW 50001, 'Incorrect demo database', 1;
BEGIN TRANSACTION;
IF SCHEMA_ID('demo') IS NULL EXEC('CREATE SCHEMA demo');
IF OBJECT_ID('demo.Parts', 'U') IS NULL
    CREATE TABLE demo.Parts (Id bigint IDENTITY PRIMARY KEY, Code nvarchar(120) NOT NULL);
IF NOT EXISTS (SELECT 1 FROM demo.Parts)
    INSERT demo.Parts (Code) VALUES (N'KIT-01');
COMMIT;
