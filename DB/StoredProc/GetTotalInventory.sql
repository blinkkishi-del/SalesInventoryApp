CREATE PROCEDURE [dbo].[GetTotalInventory]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT ISNULL(SUM(Quantity), 0) AS TotalInventory
    FROM [dbo].[tblProduct]
    WHERE IsActive = 1;
END;
GO
