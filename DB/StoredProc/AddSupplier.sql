CREATE PROCEDURE [dbo].[AddSupplier]
    @SupplierName VARCHAR(100),
    @Address VARCHAR(200) = '',
    @ContactPerson VARCHAR(100) = '',
    @PhoneNumber VARCHAR(20) = '',
    @EmailAddress VARCHAR(100) = ''
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO [dbo].[tblSupplier] (SupplierId, SupplierName, Address, ContactPerson, PhoneNumber, EmailAddress)
    SELECT 'SUP-' + FORMAT(1 + ISNULL(MAX(TRY_CAST(SUBSTRING(SupplierId, 5, 16) AS INT)), 0), '000'),
           @SupplierName, @Address, @ContactPerson, @PhoneNumber, @EmailAddress
    FROM [dbo].[tblSupplier] WITH (UPDLOCK, HOLDLOCK)
    WHERE SupplierId LIKE 'SUP-%';
END;
GO
