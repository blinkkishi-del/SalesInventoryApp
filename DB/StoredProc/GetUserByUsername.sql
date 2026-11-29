CREATE PROCEDURE [dbo].[GetUserByUsername]
    @Username NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Username, Password, Role, FullName, IsActive
    FROM [dbo].[tblUsers]
    WHERE Username = @Username;
END;
GO
