CREATE PROCEDURE GetAllBrands
AS
BEGIN
    SELECT BrandId, BrandName, Category, Country, YearEstablished
    FROM Brand
    ORDER BY BrandName
END
