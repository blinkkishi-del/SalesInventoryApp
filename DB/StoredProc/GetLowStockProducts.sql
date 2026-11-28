CREATE PROCEDURE [dbo].[GetLowStockProducts]
    @Threshold INT = 10
AS
BEGIN
    SET NOCOUNT ON;

    SELECT ProductId, ProductName, Model, Brand, Category, Supplier, Quantity, Amount
    FROM [dbo].[tblProduct]
    WHERE IsActive = 1 AND Quantity <= @Threshold
    ORDER BY Quantity ASC;
END;
GO
