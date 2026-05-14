CREATE PROCEDURE ReadBrandById
    @BrandId INT
AS
BEGIN
    SELECT BrandId, BrandName, Category, Country, YearEstablished
    FROM Brand
    WHERE BrandId = @BrandId
END
