CREATE PROCEDURE [dbo].[GetLast7DaysSales]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        CAST(d.SalesDate AS DATE)     AS SaleDay,
        ISNULL(SUM(d.TotalAmount), 0) AS DayTotal
    FROM (
        SELECT CAST(SalesDate AS DATE) AS SalesDate, TotalAmount
        FROM [dbo].[tblSales]
        WHERE SalesDate >= CAST(DATEADD(DAY, -6, GETDATE()) AS DATE)
    ) d
    GROUP BY CAST(d.SalesDate AS DATE)
    ORDER BY SaleDay ASC;
END;
GO
