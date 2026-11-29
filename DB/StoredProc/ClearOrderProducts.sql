CREATE PROCEDURE [dbo].[ClearOrderProducts]
    @Cashier NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM [dbo].[tblOrderProduct] WHERE CashierUsername = @Cashier;
END;
GO
