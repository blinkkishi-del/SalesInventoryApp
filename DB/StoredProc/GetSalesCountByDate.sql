CREATE PROCEDURE [dbo].[GetSalesCountByDate]
    @Date DATE
AS
BEGIN
    SET NOCOUNT ON;

    SELECT COUNT(*) AS SalesCount FROM [dbo].[tblSales] WHERE SalesDate = @Date;
END;
GO
