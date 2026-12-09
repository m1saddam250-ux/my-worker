IF DB_ID(N'IdentityDemoDB') IS NULL
    CREATE DATABASE IdentityDemoDB;
GO
USE IdentityDemoDB;
GO
IF OBJECT_ID(N'dbo.PersonCards', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PersonCards
    (
        CardId INT IDENTITY(1,1) PRIMARY KEY,
        RecordNumber NVARCHAR(40) NOT NULL UNIQUE,
        FirstName NVARCHAR(80) NOT NULL,
        FatherName NVARCHAR(80) NOT NULL,
        GrandfatherName NVARCHAR(80) NULL,
        Surname NVARCHAR(80) NOT NULL,
        BirthDate DATE NULL,
        BirthPlace NVARCHAR(120) NULL,
        Gender NVARCHAR(10) NULL,
        BloodType NVARCHAR(5) NULL,
        IssueDate DATE NULL,
        IssuePlace NVARCHAR(120) NULL,
        Photo VARBINARY(MAX) NULL,
        CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_PersonCards_CreatedAt DEFAULT SYSDATETIME()
    );
    CREATE INDEX IX_PersonCards_Name ON dbo.PersonCards(FirstName, FatherName, Surname);
END
GO
