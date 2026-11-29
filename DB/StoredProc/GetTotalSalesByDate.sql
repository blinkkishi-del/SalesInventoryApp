CREATE PROCEDURE [dbo].[GetTotalSalesByDate]
    @Date DATE
AS
BEGIN
    SET NOCOUNT ON;

    SELECT ISNULL(SUM(TotalAmount), 0) AS TotalSales
    FROM [dbo].[tblSales]
    WHERE CAST(SalesDate AS DATE) = @Date;
END;
GO
