CREATE PROCEDURE [dbo].[DelCategory]
    @CategoryId INT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Msg NVARCHAR(200);
    DECLARE @InUse INT = (
        SELECT COUNT(*) FROM [dbo].[tblProduct] p
        INNER JOIN [dbo].[tblCategory] x ON p.Category = x.CategoryName
        WHERE x.CategoryId = @CategoryId AND p.IsActive = 1);

    IF @InUse > 0
    BEGIN
        SET @Msg = CONCAT('This category is used by ', @InUse, ' product(s). Move them to another category first.');
        THROW 50001, @Msg, 1;
    END;

    UPDATE [dbo].[tblCategory] SET IsActive = 0 WHERE CategoryId = @CategoryId;
END;
GO
