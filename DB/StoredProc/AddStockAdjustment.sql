CREATE PROCEDURE [dbo].[AddStockAdjustment]
    @ProductId VARCHAR(20),
    @Action VARCHAR(10),
    @Quantity INT,
    @Reason VARCHAR(50),
    @Remarks VARCHAR(200) = NULL,
    @AdjustedBy VARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    IF @Action = 'Remove'
    BEGIN
        UPDATE [dbo].[tblProduct]
        SET Quantity = Quantity - @Quantity
        WHERE ProductId = @ProductId AND IsActive = 1 AND Quantity >= @Quantity;

        IF @@ROWCOUNT <> 1
            THROW 50001, 'Not enough stock to remove that quantity.', 1;
    END
    ELSE
    BEGIN
        UPDATE [dbo].[tblProduct]
        SET Quantity = Quantity + @Quantity
        WHERE ProductId = @ProductId AND IsActive = 1;

        IF @@ROWCOUNT <> 1
            THROW 50001, 'Product no longer exists.', 1;
    END;

    DECLARE @Prefix VARCHAR(12) = 'SA-' + CONVERT(CHAR(8), GETDATE(), 112) + '-';
    DECLARE @Last VARCHAR(20) = (
        SELECT MAX(ReferenceNo) FROM [dbo].[tblStockAdjustment] WITH (UPDLOCK, HOLDLOCK)
        WHERE ReferenceNo LIKE @Prefix + '%');
    DECLARE @ReferenceNo VARCHAR(20) =
        @Prefix + FORMAT(ISNULL(TRY_CAST(SUBSTRING(@Last, LEN(@Prefix) + 1, 10) AS INT), 0) + 1, '0000');

    INSERT INTO [dbo].[tblStockAdjustment] (ReferenceNo, ProductId, Action, Quantity, Reason, Remarks, AdjustedBy)
    VALUES (@ReferenceNo, @ProductId, @Action, @Quantity, @Reason, @Remarks, @AdjustedBy);

    COMMIT TRANSACTION;

    SELECT @ReferenceNo AS ReferenceNo;
END;
GO
