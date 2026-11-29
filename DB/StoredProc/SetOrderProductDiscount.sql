CREATE PROCEDURE [dbo].[SetOrderProductDiscount]
    @ProductId VARCHAR(20),
    @DiscountPercent DECIMAL(5,2),
    @Cashier NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE [dbo].[tblOrderProduct]
    SET DiscountPercent = @DiscountPercent
    WHERE ProductId = @ProductId AND CashierUsername = @Cashier;
END;
GO
