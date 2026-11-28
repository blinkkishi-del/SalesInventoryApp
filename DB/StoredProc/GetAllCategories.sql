CREATE PROCEDURE [dbo].[GetAllCategories]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT CategoryId, CategoryName
    FROM [dbo].[tblCategory]
    WHERE IsActive = 1
    ORDER BY CategoryName ASC;
END;
GO
