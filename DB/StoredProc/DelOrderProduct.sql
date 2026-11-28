CREATE PROCEDURE [dbo].[DelOrderProduct]
    @ProductName NVARCHAR(100),
    @Cashier NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    -- removes one unit; deletes the line when it was the last one
    DECLARE @Qty INT = (
        SELECT TOP 1 Quantity FROM [dbo].[tblOrderProduct]
        WHERE ProductName = @ProductName AND CashierUsername = @Cashier);

    IF @Qty IS NULL RETURN;

    IF @Qty > 1
        UPDATE [dbo].[tblOrderProduct]
        SET Quantity = Quantity - 1
        WHERE ProductName = @ProductName AND CashierUsername = @Cashier;
    ELSE
        DELETE FROM [dbo].[tblOrderProduct]
        WHERE ProductName = @ProductName AND CashierUsername = @Cashier;
END;
GO
