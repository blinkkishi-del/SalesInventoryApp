CREATE PROCEDURE [dbo].[SetUserPassword]
    @Username NVARCHAR(50),
    @Password NVARCHAR(200)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE [dbo].[tblUsers] SET Password = @Password WHERE Username = @Username;

    IF @@ROWCOUNT = 0
        THROW 50001, 'Account not found.', 1;
END;
GO
