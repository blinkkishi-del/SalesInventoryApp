CREATE PROCEDURE [dbo].[AddOrUpdateOrderProduct]
    @ProductId VARCHAR(20),
    @ProductName NVARCHAR(100),
    @Quantity INT,
    @UnitPrice DECIMAL(18,2),
    @Cashier NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM [dbo].[tblOrderProduct]
               WHERE ProductId = @ProductId AND CashierUsername = @Cashier)
        UPDATE [dbo].[tblOrderProduct]
        SET Quantity = Quantity + @Quantity
        WHERE ProductId = @ProductId AND CashierUsername = @Cashier;
    ELSE
        INSERT INTO [dbo].[tblOrderProduct] (ProductId, ProductName, Quantity, UnitPrice, CashierUsername)
        VALUES (@ProductId, @ProductName, @Quantity, @UnitPrice, @Cashier);
END;
GO
