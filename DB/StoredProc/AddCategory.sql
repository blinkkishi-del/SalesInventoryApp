CREATE PROCEDURE [dbo].[AddCategory]
    @CategoryName VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @Msg NVARCHAR(200);
    BEGIN TRANSACTION;

    DECLARE @IsActive BIT = (
        SELECT IsActive FROM [dbo].[tblCategory] WITH (UPDLOCK, HOLDLOCK)
        WHERE CategoryName = @CategoryName);

    IF @IsActive = 1
    BEGIN
        SET @Msg = CONCAT('Category ''', @CategoryName, ''' already exists.');
        THROW 50001, @Msg, 1;
    END;

    IF @IsActive = 0
        UPDATE [dbo].[tblCategory] SET IsActive = 1 WHERE CategoryName = @CategoryName;
    ELSE
        INSERT INTO [dbo].[tblCategory] (CategoryName) VALUES (@CategoryName);

    COMMIT TRANSACTION;
END;
GO
