CREATE PROCEDURE [dbo].[UpCategory]
    @CategoryId INT,
    @CategoryName VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @Msg NVARCHAR(200);
    BEGIN TRANSACTION;

    DECLARE @OldName VARCHAR(50) = (
        SELECT CategoryName FROM [dbo].[tblCategory]
        WHERE CategoryId = @CategoryId AND IsActive = 1);

    IF @OldName IS NULL
        THROW 50001, 'Category not found.', 1;

    IF @OldName COLLATE Latin1_General_BIN <> @CategoryName COLLATE Latin1_General_BIN
    BEGIN
        IF EXISTS (SELECT 1 FROM [dbo].[tblCategory] WHERE CategoryName = @CategoryName AND CategoryId <> @CategoryId)
        BEGIN
            SET @Msg = CONCAT('Category ''', @CategoryName, ''' already exists.');
            THROW 50001, @Msg, 1;
        END;

        UPDATE [dbo].[tblCategory] SET CategoryName = @CategoryName WHERE CategoryId = @CategoryId;

        -- keep products pointing at the renamed category
        UPDATE [dbo].[tblProduct] SET Category = @CategoryName WHERE Category = @OldName;
    END;

    COMMIT TRANSACTION;
END;
GO
