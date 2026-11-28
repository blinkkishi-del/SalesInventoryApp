CREATE PROCEDURE [dbo].[GetProductsOrderedByStock]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT ProductId, ProductName, Model, Brand, Category, Supplier, Quantity, Amount
    FROM [dbo].[tblProduct]
    WHERE IsActive = 1
    ORDER BY
        CASE WHEN Quantity <= 0 THEN 1 ELSE 0 END,
        ProductName ASC;
END;
GO
