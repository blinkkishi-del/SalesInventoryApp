CREATE PROCEDURE [dbo].[GetAllBrands]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT BrandId, BrandName
    FROM [dbo].[tblBrand]
    WHERE IsActive = 1
    ORDER BY BrandName ASC;
END;
GO
