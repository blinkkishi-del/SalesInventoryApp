CREATE PROCEDURE [dbo].[GetAllUsers]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Username, FullName, Role, IsActive
    FROM [dbo].[tblUsers]
    WHERE Username IS NOT NULL
    ORDER BY Role, Username;
END;
GO
