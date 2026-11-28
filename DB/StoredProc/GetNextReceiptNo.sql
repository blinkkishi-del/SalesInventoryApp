CREATE PROCEDURE [dbo].[GetNextReceiptNo]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT CAST(ISNULL(CAST(last_value AS BIGINT) + CAST(increment_value AS BIGINT), CAST(seed_value AS BIGINT)) AS BIGINT) AS NextSalesId
    FROM sys.identity_columns
    WHERE object_id = OBJECT_ID('dbo.tblSales');
END;
GO
