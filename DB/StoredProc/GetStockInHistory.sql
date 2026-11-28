CREATE PROCEDURE [dbo].[GetStockInHistory]
    @From DATE,
    @To DATE
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        si.ReferenceNo,
        si.StockInDate,
        si.ProductId,
        p.ProductName,
        p.Model,
        si.Quantity,
        s.SupplierName,
        si.StockInBy
    FROM [dbo].[tblStockIn] si
    INNER JOIN [dbo].[tblProduct] p ON si.ProductId = p.ProductId
    INNER JOIN [dbo].[tblSupplier] s ON si.SupplierId = s.SupplierId
    WHERE CAST(si.StockInDate AS DATE) BETWEEN @From AND @To
    ORDER BY si.StockInDate DESC;
END;
GO
