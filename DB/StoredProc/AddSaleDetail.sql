CREATE PROCEDURE [dbo].[AddSaleDetail]
    @SalesId INT,
    @ProductId VARCHAR(20),
    @Quantity INT,
    @TotalPrice DECIMAL(15,2),
    @DiscountAmount DECIMAL(15,2) = 0
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Msg NVARCHAR(200);

    UPDATE [dbo].[tblProduct]
    SET Quantity = Quantity - @Quantity
    WHERE ProductId = @ProductId
      AND IsActive = 1
      AND Quantity >= @Quantity;

    IF @@ROWCOUNT <> 1
    BEGIN
        SET @Msg = CONCAT('Not enough stock for product ', @ProductId, '.');
        THROW 50001, @Msg, 1;
    END;

    INSERT INTO [dbo].[tblSalesDetail] (SalesId, ProductId, Quantity, TotalPrice, DiscountAmount)
    VALUES (@SalesId, @ProductId, @Quantity, @TotalPrice, @DiscountAmount);
END;
GO
