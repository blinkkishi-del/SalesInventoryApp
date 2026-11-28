CREATE PROCEDURE [dbo].[AddSale]
    @SalesDate DATE,
    @TotalAmount DECIMAL(15,2),
    @CashierUsername VARCHAR(50) = NULL,
    @OrderDiscountPercent DECIMAL(5,2) = 0,
    @OrderDiscountAmount DECIMAL(15,2) = 0
AS
BEGIN
    SET NOCOUNT ON;

    -- call inside the checkout transaction, then AddSaleDetail for each line
    INSERT INTO [dbo].[tblSales] (SalesDate, TotalAmount, CashierUsername, OrderDiscountPercent, OrderDiscountAmount)
    VALUES (@SalesDate, @TotalAmount, @CashierUsername, @OrderDiscountPercent, @OrderDiscountAmount);

    DECLARE @SalesId INT = CAST(SCOPE_IDENTITY() AS INT);
    DECLARE @ReceiptNo VARCHAR(20) = 'INV-' + FORMAT(@SalesId, '000000');

    UPDATE [dbo].[tblSales] SET ReceiptNo = @ReceiptNo WHERE SalesId = @SalesId;

    SELECT @SalesId AS SalesId, @ReceiptNo AS ReceiptNo;
END;
GO
