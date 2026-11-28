CREATE PROCEDURE [dbo].[UpSupplier]
    @SupplierId VARCHAR(20),
    @SupplierName VARCHAR(100),
    @Address VARCHAR(200) = '',
    @ContactPerson VARCHAR(100) = '',
    @PhoneNumber VARCHAR(20) = '',
    @EmailAddress VARCHAR(100) = ''
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @Msg NVARCHAR(200);
    BEGIN TRANSACTION;

    DECLARE @OldName VARCHAR(100) = (
        SELECT SupplierName FROM [dbo].[tblSupplier]
        WHERE SupplierId = @SupplierId AND IsActive = 1);

    IF @OldName IS NULL
        THROW 50001, 'Supplier not found.', 1;

    IF EXISTS (SELECT 1 FROM [dbo].[tblSupplier]
               WHERE SupplierName = @SupplierName AND SupplierId <> @SupplierId AND IsActive = 1)
    BEGIN
        SET @Msg = CONCAT('Supplier ''', @SupplierName, ''' already exists.');
        THROW 50001, @Msg, 1;
    END;

    UPDATE [dbo].[tblSupplier]
    SET SupplierName = @SupplierName,
        Address = @Address,
        ContactPerson = @ContactPerson,
        PhoneNumber = @PhoneNumber,
        EmailAddress = @EmailAddress
    WHERE SupplierId = @SupplierId AND IsActive = 1;

    -- keep products pointing at the renamed supplier
    IF @OldName COLLATE Latin1_General_BIN <> @SupplierName COLLATE Latin1_General_BIN
        UPDATE [dbo].[tblProduct] SET Supplier = @SupplierName WHERE Supplier = @OldName;

    COMMIT TRANSACTION;
END;
GO
