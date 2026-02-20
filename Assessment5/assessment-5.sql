-- First attempt, should work in PostGres but doesn't in SQL Server
WITH purchaseDetails as (SELECT PurchaseDetailItemAutoId,
                                PurchaseOrderNumber,
                                ItemNumber,
                                ItemName,
                                ItemDescription,
                                PurchasePrice,
                                PurchaseQuantity,
                                LastModifiedByUser,
                                LastModifiedDateTime
                         FROM dbo.PurchaseDetailItem)
SELECT PurchaseDetailItemAutoId,
       PurchaseOrderNumber,
       ItemNumber,
       ItemName,
       ItemDescription,
       PurchasePrice,
       PurchaseQuantity,
       LastModifiedByUser,
       LastModifiedDateTime
FROM purchaseDetails pd
WHERE (pd.PurchaseOrderNumber, pd.ItemNumber, pd.PurchasePrice, pd.PurchaseQuantity) IN (SELECT PurchaseOrderNumber,
                                                                                                ItemNumber,
                                                                                                PurchasePrice,
                                                                                                PurchaseQuantity
                                                                                         FROM purchaseDetails
                                                                                         GROUP BY PurchaseOrderNumber,
                                                                                                  ItemNumber,
                                                                                                  PurchasePrice,
                                                                                                  PurchaseQuantity
                                                                                         HAVING COUNT(*) > 1);
-- Second attempt - much faster!
WITH purchaseDetails AS (
    SELECT PurchaseDetailItemAutoId,
           PurchaseOrderNumber,
           ItemNumber,
           ItemName,
           ItemDescription,
           PurchasePrice,
           PurchaseQuantity,
           LastModifiedByUser,
           LastModifiedDateTime,
           COUNT(*) OVER (
               PARTITION BY PurchaseOrderNumber, ItemNumber, PurchasePrice, PurchaseQuantity
               ) AS DuplicateCount
    FROM dbo.PurchaseDetailItem
)
SELECT *
FROM purchaseDetails
WHERE DuplicateCount > 1