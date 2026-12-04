/*
  COMP1551 - Music Festival Management System
  Microsoft SQL Server sample data.

  Run databasescheme.sql FIRST. Run sampledata.sql ONCE after rebuilding.
  This script creates 2 performers (2 genres each), 2 crew and 2 vendors
  (3 product categories each), as required by the coursework.
*/

USE MusicFestivalDB;
GO

SET XACT_ABORT ON;
BEGIN TRANSACTION;

-- Person details: 2 performers, 2 crew, 2 vendors.
-- Addresses are fictional examples, not real contacts.
INSERT INTO dbo.Persons ([Name], Telephone, Email, [Role]) VALUES
    (N'Aurora Lee',   N'0900000001', N'aurora.lee@example.com',    N'Performer'),
    (N'Minh Tran',    N'0900000002', N'minh.tran@example.com',     N'Performer'),
    (N'Jamie Nguyen', N'0900000003', N'jamie.nguyen@example.com', N'Crew'),
    (N'Chris Pham',   N'0900000004', N'chris.pham@example.com',   N'Crew'),
    (N'Alex Vo',      N'0900000005', N'alex.vo@example.com',      N'Vendor'),
    (N'Robin Le',     N'0900000006', N'robin.le@example.com',     N'Vendor');

-- Performers and their fees.
INSERT INTO dbo.Performers (PersonID, Fee)
SELECT p.PersonID, v.Fee
FROM (VALUES
    (N'aurora.lee@example.com', CAST(2500.00 AS DECIMAL(12,2))),
    (N'minh.tran@example.com',  CAST(1800.00 AS DECIMAL(12,2)))
) AS v (Email, Fee)
JOIN dbo.Persons AS p ON p.Email = v.Email;

INSERT INTO dbo.Genres (GenreName) VALUES
    (N'Pop'), (N'Electronic'), (N'Rock'), (N'Indie');

-- Exactly two genres per sample performer.
INSERT INTO dbo.PerformerGenres (PersonID, GenreID)
SELECT p.PersonID, g.GenreID
FROM (VALUES
    (N'aurora.lee@example.com', N'Pop'),
    (N'aurora.lee@example.com', N'Electronic'),
    (N'minh.tran@example.com',  N'Rock'),
    (N'minh.tran@example.com',  N'Indie')
) AS v (Email, GenreName)
JOIN dbo.Persons AS p ON p.Email = v.Email
JOIN dbo.Genres AS g ON g.GenreName = v.GenreName;

-- One FullTime crew member and one PartTime crew member.
INSERT INTO dbo.Crew (PersonID, HourlyRate, EmploymentType, WeeklyHours)
SELECT p.PersonID, v.HourlyRate, v.EmploymentType, v.WeeklyHours
FROM (VALUES
    (N'jamie.nguyen@example.com', CAST(20.00 AS DECIMAL(10,2)), N'FullTime', 35),
    (N'chris.pham@example.com',   CAST(15.50 AS DECIMAL(10,2)), N'PartTime', 20)
) AS v (Email, HourlyRate, EmploymentType, WeeklyHours)
JOIN dbo.Persons AS p ON p.Email = v.Email;

-- Vendors and stall/business names.
INSERT INTO dbo.Vendors (PersonID, VendorName)
SELECT p.PersonID, v.VendorName
FROM (VALUES
    (N'alex.vo@example.com',  N'Street Bites'),
    (N'robin.le@example.com', N'Festival Merch')
) AS v (Email, VendorName)
JOIN dbo.Persons AS p ON p.Email = v.Email;

INSERT INTO dbo.ProductCategories (CategoryName) VALUES
    (N'Food'), (N'Drinks'), (N'Snacks'), (N'Merchandise'), (N'Accessories');

-- Exactly three product categories per sample vendor.
INSERT INTO dbo.VendorCategories (PersonID, CategoryID)
SELECT p.PersonID, c.CategoryID
FROM (VALUES
    (N'alex.vo@example.com',  N'Food'),
    (N'alex.vo@example.com',  N'Drinks'),
    (N'alex.vo@example.com',  N'Snacks'),
    (N'robin.le@example.com', N'Merchandise'),
    (N'robin.le@example.com', N'Accessories'),
    (N'robin.le@example.com', N'Drinks')
) AS v (Email, CategoryName)
JOIN dbo.Persons AS p ON p.Email = v.Email
JOIN dbo.ProductCategories AS c ON c.CategoryName = v.CategoryName;

COMMIT TRANSACTION;
GO

-- Test 1: there should be 2 persons for each role (6 total).
SELECT [Role], COUNT(*) AS NumberOfRecords
FROM dbo.Persons
GROUP BY [Role]
ORDER BY [Role];

-- Test 2: each of the 2 performers should have exactly 2 genres.
SELECT p.PersonID, p.[Name], COUNT(pg.GenreID) AS NumberOfGenres
FROM dbo.Persons AS p
JOIN dbo.Performers AS pf ON pf.PersonID = p.PersonID
LEFT JOIN dbo.PerformerGenres AS pg ON pg.PersonID = pf.PersonID
GROUP BY p.PersonID, p.[Name]
ORDER BY p.PersonID;

-- Test 3: each of the 2 vendors should have exactly 3 categories.
SELECT p.PersonID, v.VendorName, COUNT(vc.CategoryID) AS NumberOfCategories
FROM dbo.Persons AS p
JOIN dbo.Vendors AS v ON v.PersonID = p.PersonID
LEFT JOIN dbo.VendorCategories AS vc ON vc.PersonID = v.PersonID
GROUP BY p.PersonID, v.VendorName
ORDER BY p.PersonID;
GO
