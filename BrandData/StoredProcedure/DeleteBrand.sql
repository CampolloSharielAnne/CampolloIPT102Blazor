CREATE PROCEDURE DeleteBrand
    @BrandId INT
AS
BEGIN
    DELETE FROM Brand WHERE BrandId = @BrandId
END
