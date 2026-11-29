CREATE PROCEDURE [dbo].[AddSupplier]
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

    IF EXISTS (SELECT 1 FROM [dbo].[tblSupplier] WITH (UPDLOCK, HOLDLOCK)
               WHERE SupplierName = @SupplierName AND IsActive = 1)
    BEGIN
        SET @Msg = CONCAT('Supplier ''', @SupplierName, ''' already exists.');
        THROW 50001, @Msg, 1;
    END;

    INSERT INTO [dbo].[tblSupplier] (SupplierId, SupplierName, Address, ContactPerson, PhoneNumber, EmailAddress)
    SELECT 'SUP-' + FORMAT(1 + ISNULL(MAX(TRY_CAST(SUBSTRING(SupplierId, 5, 16) AS INT)), 0), '000'),
           @SupplierName, @Address, @ContactPerson, @PhoneNumber, @EmailAddress
    FROM [dbo].[tblSupplier] WITH (UPDLOCK, HOLDLOCK)
    WHERE SupplierId LIKE 'SUP-%';

    COMMIT TRANSACTION;
END;
GO
