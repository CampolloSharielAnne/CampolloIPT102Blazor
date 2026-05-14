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
