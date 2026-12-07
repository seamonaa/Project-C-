-- Run this entire script in SQL Server Management Studio (SSMS)
IF DB_ID('CRUDDB') IS NULL
    CREATE DATABASE CRUDDB;
GO

USE CRUDDB;
GO

IF OBJECT_ID('dbo.Students', 'U') IS NOT NULL
    DROP TABLE dbo.Students;
GO

CREATE TABLE dbo.Students
(
    RowNo INT IDENTITY(1,1) PRIMARY KEY,
    ID VARCHAR(50) NULL,
    [Name] VARCHAR(100) NULL,
    Age INT NULL
);
GO

-- Optional sample data (delete these INSERT statements if you want an empty table)
INSERT INTO dbo.Students (ID, [Name], Age)
VALUES ('ST-001', 'Rahim', 21),
       ('ST-002', 'Karim', 22),
       (NULL, NULL, NULL);
GO

SELECT RowNo, ID, [Name], Age FROM dbo.Students;
GO
