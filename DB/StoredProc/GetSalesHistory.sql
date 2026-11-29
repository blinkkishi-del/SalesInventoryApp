CREATE PROCEDURE [dbo].[GetSalesHistory]
    @From DATE,
    @To DATE,
    @Cashier VARCHAR(50) = NULL,
    @Keyword NVARCHAR(100) = ''
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        s.ReceiptNo,
        s.SalesDate,
        s.CashierUsername AS SoldBy,
        sd.ProductId,
        p.ProductName,
        sd.Quantity,
        sd.DiscountAmount,
        sd.TotalPrice,
        s.OrderDiscountAmount AS OrderDiscount,
        s.TotalAmount + s.OrderDiscountAmount AS ReceiptSubtotal
    FROM [dbo].[tblSales] s
    INNER JOIN [dbo].[tblSalesDetail] sd ON s.SalesId = sd.SalesId
    INNER JOIN [dbo].[tblProduct] p ON sd.ProductId = p.ProductId
    WHERE s.SalesDate BETWEEN @From AND @To
      AND (@Cashier IS NULL OR s.CashierUsername = @Cashier)
      AND (@Keyword = '' OR p.ProductName LIKE '%' + @Keyword + '%')
    ORDER BY s.SalesId DESC;
END;
GO
