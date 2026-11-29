CREATE PROCEDURE [dbo].[GetOrderDiscountTotal]
    @From DATE,
    @To DATE
AS
BEGIN
    SET NOCOUNT ON;

    SELECT ISNULL(SUM(OrderDiscountAmount), 0) AS OrderDiscountTotal
    FROM [dbo].[tblSales]
    WHERE SalesDate BETWEEN @From AND @To;
END;
GO
