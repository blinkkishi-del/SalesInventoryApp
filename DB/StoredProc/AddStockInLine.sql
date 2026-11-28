CREATE PROCEDURE [dbo].[AddStockInLine]
    @ReferenceNo VARCHAR(20),
    @ProductId VARCHAR(20),
    @SupplierId VARCHAR(20),
    @Quantity INT,
    @StockInBy VARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Msg NVARCHAR(200);

    INSERT INTO [dbo].[tblStockIn] (ReferenceNo, ProductId, SupplierId, Quantity, StockInBy)
    VALUES (@ReferenceNo, @ProductId, @SupplierId, @Quantity, @StockInBy);

    UPDATE [dbo].[tblProduct]
    SET Quantity = Quantity + @Quantity
    WHERE ProductId = @ProductId AND IsActive = 1;

    IF @@ROWCOUNT <> 1
    BEGIN
        SET @Msg = CONCAT('Product ', @ProductId, ' no longer exists.');
        THROW 50001, @Msg, 1;
    END;
END;
GO
