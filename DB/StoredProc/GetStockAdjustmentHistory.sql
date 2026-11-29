CREATE PROCEDURE [dbo].[GetStockAdjustmentHistory]
    @From DATE,
    @To DATE
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        a.ReferenceNo,
        a.AdjustmentDate,
        a.ProductId,
        p.ProductName,
        a.Action,
        a.Quantity,
        a.Reason,
        a.Remarks,
        a.AdjustedBy
    FROM [dbo].[tblStockAdjustment] a
    INNER JOIN [dbo].[tblProduct] p ON a.ProductId = p.ProductId
    WHERE CAST(a.AdjustmentDate AS DATE) BETWEEN @From AND @To
    ORDER BY a.AdjustmentDate DESC;
END;
GO
