CREATE PROCEDURE [dbo].[DelSupplier]
    @SupplierId VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Msg NVARCHAR(200);
    DECLARE @InUse INT = (
        SELECT COUNT(*) FROM [dbo].[tblProduct] p
        INNER JOIN [dbo].[tblSupplier] s ON p.Supplier = s.SupplierName
        WHERE s.SupplierId = @SupplierId AND p.IsActive = 1);

    IF @InUse > 0
    BEGIN
        SET @Msg = CONCAT('This supplier is used by ', @InUse, ' product(s). Move them to another supplier first.');
        THROW 50001, @Msg, 1;
    END;

    UPDATE [dbo].[tblSupplier] SET IsActive = 0 WHERE SupplierId = @SupplierId;
END;
GO
