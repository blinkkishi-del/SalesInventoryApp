CREATE PROCEDURE [dbo].[GetAllSuppliers]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT SupplierId, SupplierName, Address, ContactPerson, PhoneNumber, EmailAddress
    FROM [dbo].[tblSupplier]
    WHERE IsActive = 1
    ORDER BY SupplierName ASC;
END;
GO
