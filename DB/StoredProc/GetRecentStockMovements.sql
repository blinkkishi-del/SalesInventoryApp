CREATE PROCEDURE [dbo].[GetRecentStockMovements]
    @Count INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP (@Count) m.[When], m.Activity, m.ReferenceNo, p.ProductName, m.Qty, m.[By]
    FROM (
        SELECT StockInDate AS [When], 'Stock-In' AS Activity, ReferenceNo, ProductId,
               Quantity AS Qty, StockInBy AS [By]
        FROM [dbo].[tblStockIn]
        UNION ALL
        SELECT AdjustmentDate, 'Adjustment', ReferenceNo, ProductId,
               CASE WHEN Action = 'Remove' THEN -Quantity ELSE Quantity END, AdjustedBy
        FROM [dbo].[tblStockAdjustment]
    ) m
    INNER JOIN [dbo].[tblProduct] p ON p.ProductId = m.ProductId
    ORDER BY m.[When] DESC;
END;
GO
