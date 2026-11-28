CREATE PROCEDURE [dbo].[GetSoldItemsSummary]
    @From DATE,
    @To DATE
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        sd.ProductId,
        p.ProductName,
        p.Model,
        SUM(sd.Quantity)       AS Quantity,
        SUM(sd.DiscountAmount) AS DiscountAmount,
        SUM(sd.TotalPrice)     AS TotalPrice
    FROM [dbo].[tblSales] s
    INNER JOIN [dbo].[tblSalesDetail] sd ON s.SalesId = sd.SalesId
    INNER JOIN [dbo].[tblProduct] p ON sd.ProductId = p.ProductId
    WHERE s.SalesDate BETWEEN @From AND @To
    GROUP BY sd.ProductId, p.ProductName, p.Model
    ORDER BY p.ProductName ASC;
END;
GO
