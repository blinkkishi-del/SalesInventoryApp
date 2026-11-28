CREATE PROCEDURE [dbo].[SetOrderProductDiscount]
    @ProductName NVARCHAR(100),
    @DiscountPercent DECIMAL(5,2),
    @Cashier NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE [dbo].[tblOrderProduct]
    SET DiscountPercent = @DiscountPercent
    WHERE ProductName = @ProductName AND CashierUsername = @Cashier;
END;
GO
