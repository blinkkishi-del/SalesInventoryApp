CREATE PROCEDURE [dbo].[DelOrderProduct]
    @ProductId VARCHAR(20),
    @Cashier NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    -- removes one unit; deletes the line when it was the last one
    DECLARE @Qty INT = (
        SELECT TOP 1 Quantity FROM [dbo].[tblOrderProduct]
        WHERE ProductId = @ProductId AND CashierUsername = @Cashier);

    IF @Qty IS NULL RETURN;

    IF @Qty > 1
        UPDATE [dbo].[tblOrderProduct]
        SET Quantity = Quantity - 1
        WHERE ProductId = @ProductId AND CashierUsername = @Cashier;
    ELSE
        DELETE FROM [dbo].[tblOrderProduct]
        WHERE ProductId = @ProductId AND CashierUsername = @Cashier;
END;
GO
