CREATE PROCEDURE [dbo].[GetInventoryList]
    @LowStockThreshold INT,
    @CriticalOnly BIT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        ProductId, ProductName, Model, Brand, Category, Supplier,
        Quantity, Amount,
        CASE WHEN Quantity <= @LowStockThreshold THEN 'Low Stock' ELSE 'In Stock' END AS StockHealth
    FROM [dbo].[tblProduct]
    WHERE IsActive = 1
      AND (@CriticalOnly = 0 OR Quantity <= @LowStockThreshold)
    ORDER BY CASE WHEN @CriticalOnly = 1 THEN Quantity END ASC, ProductName ASC;
END;
GO
