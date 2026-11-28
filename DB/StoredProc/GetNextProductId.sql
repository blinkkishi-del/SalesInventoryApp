CREATE PROCEDURE [dbo].[GetNextProductId]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 'APP-' + FORMAT(1 + ISNULL(MAX(TRY_CAST(SUBSTRING(ProductId, 5, 16) AS INT)), 0), '000') AS ProductId
    FROM [dbo].[tblProduct]
    WHERE ProductId LIKE 'APP-%';
END;
GO
