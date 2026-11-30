CREATE PROCEDURE [dbo].[GetNextStockInReferenceNo]
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Prefix VARCHAR(12) = 'SI-' + CONVERT(CHAR(8), GETDATE(), 112) + '-';
    DECLARE @Last VARCHAR(20) = (
        SELECT MAX(ReferenceNo) FROM [dbo].[tblStockIn] WITH (UPDLOCK, HOLDLOCK)
        WHERE ReferenceNo LIKE @Prefix + '%');
    DECLARE @Next INT = ISNULL(TRY_CAST(SUBSTRING(@Last, LEN(@Prefix) + 1, 10) AS INT), 0) + 1;

    SELECT @Prefix + FORMAT(@Next, '0000') AS ReferenceNo;
END;
GO
