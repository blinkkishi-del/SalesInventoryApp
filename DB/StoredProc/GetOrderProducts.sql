CREATE PROCEDURE [dbo].[GetOrderProducts]
    @Cashier NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT ProductName, Quantity, UnitPrice, DiscountPercent
    FROM [dbo].[tblOrderProduct]
    WHERE CashierUsername = @Cashier
    ORDER BY OrderId DESC;
END;
GO
