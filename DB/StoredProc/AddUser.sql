CREATE PROCEDURE [dbo].[AddUser]
    @Username NVARCHAR(50),
    @Password NVARCHAR(200),
    @Role NVARCHAR(50),
    @FullName NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @Msg NVARCHAR(200);
    BEGIN TRANSACTION;

    IF EXISTS (SELECT 1 FROM [dbo].[tblUsers] WITH (UPDLOCK, HOLDLOCK) WHERE Username = @Username)
    BEGIN
        SET @Msg = CONCAT('Username ''', @Username, ''' is already taken.');
        THROW 50001, @Msg, 1;
    END;

    INSERT INTO [dbo].[tblUsers] (Username, Password, Role, FullName, IsActive)
    VALUES (@Username, @Password, @Role, @FullName, 1);

    COMMIT TRANSACTION;
END;
GO
