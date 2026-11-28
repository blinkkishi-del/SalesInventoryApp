CREATE PROCEDURE [dbo].[AddOrUpdateOrderProduct]
    @ProductName NVARCHAR(100),
    @Quantity INT,
    @UnitPrice DECIMAL(18,2),
    @Cashier NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM [dbo].[tblOrderProduct]
               WHERE ProductName = @ProductName AND CashierUsername = @Cashier)
        UPDATE [dbo].[tblOrderProduct]
        SET Quantity = Quantity + @Quantity
        WHERE ProductName = @ProductName AND CashierUsername = @Cashier;
    ELSE
        INSERT INTO [dbo].[tblOrderProduct] (ProductName, Quantity, UnitPrice, CashierUsername)
        VALUES (@ProductName, @Quantity, @UnitPrice, @Cashier);
END;
GO
