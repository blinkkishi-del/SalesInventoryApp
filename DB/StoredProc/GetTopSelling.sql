CREATE PROCEDURE [dbo].[GetTopSelling]
    @From DATE,
    @To DATE
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP 10
        ROW_NUMBER() OVER (ORDER BY SUM(sd.Quantity) DESC, SUM(sd.TotalPrice) DESC) AS [Rank],
        sd.ProductId,
        p.ProductName,
        p.Model,
        p.Brand,
        SUM(sd.Quantity)   AS Quantity,
        SUM(sd.TotalPrice) AS TotalPrice
    FROM [dbo].[tblSales] s
    INNER JOIN [dbo].[tblSalesDetail] sd ON s.SalesId = sd.SalesId
    INNER JOIN [dbo].[tblProduct] p ON sd.ProductId = p.ProductId
    WHERE s.SalesDate BETWEEN @From AND @To
    GROUP BY sd.ProductId, p.ProductName, p.Model, p.Brand
    ORDER BY [Rank];
END;
GO
