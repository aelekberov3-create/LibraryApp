IF DB_ID(N'LibraryDB') IS NULL
    CREATE DATABASE LibraryDB;
GO

USE LibraryDB;
GO

IF OBJECT_ID(N'dbo.Authors', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Authors
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Authors PRIMARY KEY,
        FullName NVARCHAR(150) NOT NULL,
        Country NVARCHAR(100) NULL
    );
END;
GO

IF OBJECT_ID(N'dbo.Books', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Books
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Books PRIMARY KEY,
        Title NVARCHAR(200) NOT NULL,
        Isbn NVARCHAR(20) NOT NULL,
        PublishedYear INT NULL,
        AuthorId INT NOT NULL,
        CONSTRAINT FK_Books_Authors FOREIGN KEY (AuthorId) REFERENCES dbo.Authors(Id)
    );
END;
GO

IF OBJECT_ID(N'dbo.Members', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Members
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Members PRIMARY KEY,
        FullName NVARCHAR(150) NOT NULL,
        Email NVARCHAR(254) NOT NULL,
        CONSTRAINT UQ_Members_Email UNIQUE (Email)
    );
END;
GO

IF OBJECT_ID(N'dbo.Loans', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Loans
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Loans PRIMARY KEY,
        BookId INT NOT NULL,
        MemberId INT NOT NULL,
        LoanDate DATE NOT NULL,
        DueDate DATE NOT NULL,
        ReturnedAt DATE NULL,
        CONSTRAINT FK_Loans_Books FOREIGN KEY (BookId) REFERENCES dbo.Books(Id),
        CONSTRAINT FK_Loans_Members FOREIGN KEY (MemberId) REFERENCES dbo.Members(Id)
    );
END;
GO
