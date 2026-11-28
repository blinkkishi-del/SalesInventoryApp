CREATE PROCEDURE [dbo].[UpBrand]
    @BrandId INT,
    @BrandName VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @Msg NVARCHAR(200);
    BEGIN TRANSACTION;

    DECLARE @OldName VARCHAR(50) = (
        SELECT BrandName FROM [dbo].[tblBrand]
        WHERE BrandId = @BrandId AND IsActive = 1);

    IF @OldName IS NULL
        THROW 50001, 'Brand not found.', 1;

    IF @OldName COLLATE Latin1_General_BIN <> @BrandName COLLATE Latin1_General_BIN
    BEGIN
        IF EXISTS (SELECT 1 FROM [dbo].[tblBrand] WHERE BrandName = @BrandName AND BrandId <> @BrandId)
        BEGIN
            SET @Msg = CONCAT('Brand ''', @BrandName, ''' already exists.');
            THROW 50001, @Msg, 1;
        END;

        UPDATE [dbo].[tblBrand] SET BrandName = @BrandName WHERE BrandId = @BrandId;

        -- keep products pointing at the renamed brand
        UPDATE [dbo].[tblProduct] SET Brand = @BrandName WHERE Brand = @OldName;
    END;

    COMMIT TRANSACTION;
END;
GO
