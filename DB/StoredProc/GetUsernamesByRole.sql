CREATE PROCEDURE [dbo].[GetUsernamesByRole]
    @Role NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Username
    FROM [dbo].[tblUsers]
    WHERE Role = @Role
    ORDER BY Username;
END;
GO
