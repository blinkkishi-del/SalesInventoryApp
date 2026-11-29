CREATE PROCEDURE [dbo].[DelBrand]
    @BrandId INT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Msg NVARCHAR(200);
    DECLARE @InUse INT = (
        SELECT COUNT(*) FROM [dbo].[tblProduct] p
        INNER JOIN [dbo].[tblBrand] x ON p.Brand = x.BrandName
        WHERE x.BrandId = @BrandId AND p.IsActive = 1);

    IF @InUse > 0
    BEGIN
        SET @Msg = CONCAT('This brand is used by ', @InUse, ' product(s). Move them to another brand first.');
        THROW 50001, @Msg, 1;
    END;

    UPDATE [dbo].[tblBrand] SET IsActive = 0 WHERE BrandId = @BrandId;
END;
GO
