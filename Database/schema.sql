-- SQL Server schema for a future hosted version. This is not connected to index.html.
IF DB_ID(N'IdentityCardsDB') IS NULL CREATE DATABASE IdentityCardsDB;
GO
USE IdentityCardsDB;
GO
IF OBJECT_ID(N'dbo.PersonCards', N'U') IS NULL
CREATE TABLE dbo.PersonCards (
 Id INT IDENTITY(1,1) PRIMARY KEY,
 CardNumber NVARCHAR(50) NOT NULL UNIQUE,
 FullName NVARCHAR(200) NOT NULL,
 Organization NVARCHAR(200) NULL,
 JobTitle NVARCHAR(150) NULL,
 IssueDate DATE NULL,
 ExpiryDate DATE NULL,
 Photo VARBINARY(MAX) NULL,
 CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
);
GO
