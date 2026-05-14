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
