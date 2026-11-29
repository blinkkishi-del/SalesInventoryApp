CREATE PROCEDURE [dbo].[SetUserActive]
    @Username NVARCHAR(50),
    @IsActive BIT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    IF @IsActive = 0
       AND EXISTS (SELECT 1 FROM [dbo].[tblUsers] WHERE Username = @Username AND Role = 'Admin')
       AND NOT EXISTS (SELECT 1 FROM [dbo].[tblUsers] WITH (UPDLOCK, HOLDLOCK)
                       WHERE Role = 'Admin' AND IsActive = 1 AND Username <> @Username)
        THROW 50001, 'You cannot deactivate the last active Admin account.', 1;

    UPDATE [dbo].[tblUsers] SET IsActive = @IsActive WHERE Username = @Username;

    IF @@ROWCOUNT = 0
        THROW 50001, 'Account not found.', 1;

    COMMIT TRANSACTION;
END;
GO
