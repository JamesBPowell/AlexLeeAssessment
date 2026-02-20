CREATE PROCEDURE dbo.GET_PURCHASE_DETAILS_WITH_LINE_NUMBERS AS
SELECT
    PurchaseDetailItemAutoId,
    PurchaseOrderNumber,
    ROW_NUMBER() OVER (
        PARTITION BY PurchaseOrderNumber, ItemNumber
        ORDER BY PurchaseDetailItemAutoId
        ) AS LineNumber,
    ItemNumber,
    ItemName,
    ItemDescription,
    PurchasePrice,
    PurchaseQuantity,
    LastModifiedByUser,
    LastModifiedDateTime
FROM
    dbo.PurchaseDetailItem;