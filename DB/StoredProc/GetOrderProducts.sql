CREATE PROCEDURE [dbo].[GetOrderProducts]
    @Cashier NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    -- products that share a name also show their model
    SELECT
        o.ProductId,
        CASE WHEN EXISTS (SELECT 1 FROM [dbo].[tblProduct] x
                          WHERE x.ProductName = o.ProductName AND x.ProductId <> o.ProductId AND x.IsActive = 1)
             THEN CONCAT(o.ProductName, ' (', p.Model, ')')
             ELSE o.ProductName END AS ProductName,
        o.Quantity, o.UnitPrice, o.DiscountPercent
    FROM [dbo].[tblOrderProduct] o
    LEFT JOIN [dbo].[tblProduct] p ON p.ProductId = o.ProductId
    WHERE o.CashierUsername = @Cashier
    ORDER BY o.OrderId DESC;
END;
GO
