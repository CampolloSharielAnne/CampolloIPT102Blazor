-- Create Database
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'CampolloIPT102')
BEGIN
    CREATE DATABASE CampolloIPT102
END
GO

USE CampolloIPT102
GO

-- Create Table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Brand')
BEGIN
    CREATE TABLE Brand (
        BrandId INT IDENTITY(1,1) PRIMARY KEY,
        BrandName NVARCHAR(100) NOT NULL,
        Category NVARCHAR(100) NOT NULL,
        Country NVARCHAR(100) NOT NULL,
        YearEstablished INT NOT NULL
    )
END
GO

-- Create Stored Procedures
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'CreateBrand')
    DROP PROCEDURE CreateBrand
GO

CREATE PROCEDURE CreateBrand
    @BrandName NVARCHAR(100),
    @Category NVARCHAR(100),
    @Country NVARCHAR(100),
    @YearEstablished INT
AS
BEGIN
    INSERT INTO Brand (BrandName, Category, Country, YearEstablished)
    VALUES (@BrandName, @Category, @Country, @YearEstablished)
END
GO

IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'UpdateBrand')
    DROP PROCEDURE UpdateBrand
GO

CREATE PROCEDURE UpdateBrand
    @BrandId INT,
    @BrandName NVARCHAR(100),
    @Category NVARCHAR(100),
    @Country NVARCHAR(100),
    @YearEstablished INT
AS
BEGIN
    UPDATE Brand
    SET BrandName = @BrandName,
        Category = @Category,
        Country = @Country,
        YearEstablished = @YearEstablished
    WHERE BrandId = @BrandId
END
GO

IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'DeleteBrand')
    DROP PROCEDURE DeleteBrand
GO

CREATE PROCEDURE DeleteBrand
    @BrandId INT
AS
BEGIN
    DELETE FROM Brand WHERE BrandId = @BrandId
END
GO

IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'GetAllBrands')
    DROP PROCEDURE GetAllBrands
GO

CREATE PROCEDURE GetAllBrands
AS
BEGIN
    SELECT BrandId, BrandName, Category, Country, YearEstablished
    FROM Brand
    ORDER BY BrandName
END
GO

IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'ReadBrandById')
    DROP PROCEDURE ReadBrandById
GO

CREATE PROCEDURE ReadBrandById
    @BrandId INT
AS
BEGIN
    SELECT BrandId, BrandName, Category, Country, YearEstablished
    FROM Brand
    WHERE BrandId = @BrandId
END
GO
