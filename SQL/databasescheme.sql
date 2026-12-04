/*
  COMP1551 - Music Festival Management System
  Microsoft SQL Server schema.

  IMPORTANT: Re-running this script deletes and recreates the tables in
  MusicFestivalDB, so existing coursework data in those tables will be lost.
  It does NOT delete any other database.

  Run this script first, then run sampledata.sql.
*/

IF DB_ID(N'MusicFestivalDB') IS NULL
BEGIN
    EXEC(N'CREATE DATABASE MusicFestivalDB');
END;
GO

USE MusicFestivalDB;
GO

-- Rebuild in child-to-parent order to respect foreign key dependencies.
DROP TABLE IF EXISTS dbo.PerformerGenres;
DROP TABLE IF EXISTS dbo.VendorCategories;
DROP TABLE IF EXISTS dbo.Performers;
DROP TABLE IF EXISTS dbo.Crew;
DROP TABLE IF EXISTS dbo.Vendors;
DROP TABLE IF EXISTS dbo.Genres;
DROP TABLE IF EXISTS dbo.ProductCategories;
DROP TABLE IF EXISTS dbo.Persons;
GO

-- Shared contact information and a role for each person.
CREATE TABLE dbo.Persons
(
    PersonID INT IDENTITY(1,1) NOT NULL,
    [Name] NVARCHAR(100) NOT NULL,
    Telephone NVARCHAR(20) NOT NULL,
    Email NVARCHAR(255) NOT NULL,
    [Role] NVARCHAR(12) NOT NULL,
    -- A normalized email makes uniqueness insensitive to casing/outer spaces.
    NormalizedEmail AS LOWER(LTRIM(RTRIM(Email))) PERSISTED,
    CONSTRAINT PK_Persons PRIMARY KEY (PersonID),
    CONSTRAINT CK_Persons_Name CHECK (LEN(LTRIM(RTRIM([Name]))) > 0),
    CONSTRAINT CK_Persons_Telephone CHECK (LEN(LTRIM(RTRIM(Telephone))) > 0),
    CONSTRAINT CK_Persons_Email CHECK (LEN(LTRIM(RTRIM(Email))) > 0),
    CONSTRAINT CK_Persons_Role CHECK ([Role] IN (N'Performer', N'Crew', N'Vendor'))
);
GO

CREATE UNIQUE INDEX UX_Persons_NormalizedEmail ON dbo.Persons (NormalizedEmail);
GO

-- Specific details for performers.
CREATE TABLE dbo.Performers
(
    PersonID INT NOT NULL,
    Fee DECIMAL(12,2) NOT NULL,
    CONSTRAINT PK_Performers PRIMARY KEY (PersonID),
    CONSTRAINT FK_Performers_Persons FOREIGN KEY (PersonID)
        REFERENCES dbo.Persons (PersonID) ON DELETE CASCADE,
    CONSTRAINT CK_Performers_Fee CHECK (Fee >= 0)
);
GO

-- Genres are stored separately because each performer can have many genres.
CREATE TABLE dbo.Genres
(
    GenreID INT IDENTITY(1,1) NOT NULL,
    GenreName NVARCHAR(80) NOT NULL,
    CONSTRAINT PK_Genres PRIMARY KEY (GenreID),
    CONSTRAINT UQ_Genres_GenreName UNIQUE (GenreName),
    CONSTRAINT CK_Genres_Name CHECK (LEN(LTRIM(RTRIM(GenreName))) > 0)
);
GO

CREATE TABLE dbo.PerformerGenres
(
    PersonID INT NOT NULL,
    GenreID INT NOT NULL,
    CONSTRAINT PK_PerformerGenres PRIMARY KEY (PersonID, GenreID),
    CONSTRAINT FK_PerformerGenres_Performers FOREIGN KEY (PersonID)
        REFERENCES dbo.Performers (PersonID) ON DELETE CASCADE,
    CONSTRAINT FK_PerformerGenres_Genres FOREIGN KEY (GenreID)
        REFERENCES dbo.Genres (GenreID)
);
GO

-- Weekly hours must match the crew member's employment type.
CREATE TABLE dbo.Crew
(
    PersonID INT NOT NULL,
    HourlyRate DECIMAL(10,2) NOT NULL,
    EmploymentType NVARCHAR(8) NOT NULL,
    WeeklyHours INT NOT NULL,
    CONSTRAINT PK_Crew PRIMARY KEY (PersonID),
    CONSTRAINT FK_Crew_Persons FOREIGN KEY (PersonID)
        REFERENCES dbo.Persons (PersonID) ON DELETE CASCADE,
    CONSTRAINT CK_Crew_HourlyRate CHECK (HourlyRate >= 0),
    CONSTRAINT CK_Crew_EmploymentType CHECK (EmploymentType IN (N'FullTime', N'PartTime')),
    CONSTRAINT CK_Crew_WeeklyHours CHECK
    (
        (EmploymentType = N'FullTime' AND WeeklyHours BETWEEN 25 AND 40)
        OR
        (EmploymentType = N'PartTime' AND WeeklyHours BETWEEN 1 AND 24)
    )
);
GO

-- Vendor contact details stay in Persons; the stall/business name is here.
CREATE TABLE dbo.Vendors
(
    PersonID INT NOT NULL,
    VendorName NVARCHAR(120) NOT NULL,
    CONSTRAINT PK_Vendors PRIMARY KEY (PersonID),
    CONSTRAINT FK_Vendors_Persons FOREIGN KEY (PersonID)
        REFERENCES dbo.Persons (PersonID) ON DELETE CASCADE,
    CONSTRAINT CK_Vendors_Name CHECK (LEN(LTRIM(RTRIM(VendorName))) > 0)
);
GO

CREATE TABLE dbo.ProductCategories
(
    CategoryID INT IDENTITY(1,1) NOT NULL,
    CategoryName NVARCHAR(80) NOT NULL,
    CONSTRAINT PK_ProductCategories PRIMARY KEY (CategoryID),
    CONSTRAINT UQ_ProductCategories_CategoryName UNIQUE (CategoryName),
    CONSTRAINT CK_ProductCategories_Name CHECK (LEN(LTRIM(RTRIM(CategoryName))) > 0)
);
GO

CREATE TABLE dbo.VendorCategories
(
    PersonID INT NOT NULL,
    CategoryID INT NOT NULL,
    CONSTRAINT PK_VendorCategories PRIMARY KEY (PersonID, CategoryID),
    CONSTRAINT FK_VendorCategories_Vendors FOREIGN KEY (PersonID)
        REFERENCES dbo.Vendors (PersonID) ON DELETE CASCADE,
    CONSTRAINT FK_VendorCategories_Categories FOREIGN KEY (CategoryID)
        REFERENCES dbo.ProductCategories (CategoryID)
);
GO

PRINT N'Schema created: MusicFestivalDB (8 tables).';
GO
