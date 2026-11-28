CREATE PROCEDURE [dbo].[GetRecentSales]
    @Count INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP (@Count)
        s.ReceiptNo,
        s.SalesDate,
        s.CashierUsername AS SoldBy,
        (SELECT ISNULL(SUM(sd.Quantity), 0) FROM [dbo].[tblSalesDetail] sd WHERE sd.SalesId = s.SalesId) AS Items,
        s.TotalAmount
    FROM [dbo].[tblSales] s
    ORDER BY s.SalesId DESC;
END;
GO
