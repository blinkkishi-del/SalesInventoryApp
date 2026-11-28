CREATE PROCEDURE [dbo].[AddBrand]
    @BrandName VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @Msg NVARCHAR(200);
    BEGIN TRANSACTION;

    DECLARE @IsActive BIT = (
        SELECT IsActive FROM [dbo].[tblBrand] WITH (UPDLOCK, HOLDLOCK)
        WHERE BrandName = @BrandName);

    IF @IsActive = 1
    BEGIN
        SET @Msg = CONCAT('Brand ''', @BrandName, ''' already exists.');
        THROW 50001, @Msg, 1;
    END;

    IF @IsActive = 0
        UPDATE [dbo].[tblBrand] SET IsActive = 1 WHERE BrandName = @BrandName;
    ELSE
        INSERT INTO [dbo].[tblBrand] (BrandName) VALUES (@BrandName);

    COMMIT TRANSACTION;
END;
GO
