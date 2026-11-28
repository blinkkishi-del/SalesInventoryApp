CREATE PROCEDURE [dbo].[DelSupplier]
    @SupplierId VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE [dbo].[tblSupplier] SET IsActive = 0 WHERE SupplierId = @SupplierId;
END;
GO
