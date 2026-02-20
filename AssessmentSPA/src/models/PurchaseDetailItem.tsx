export interface PurchaseDetailItem {
    purchaseDetailItemAutoId: number;
    purchaseOrderNumber: string;
    lineNumber: number;
    itemNumber: number;
    itemName: string;
    itemDescription: string | null;
    purchasePrice: number;
    purchaseQuantity: number;
    lastModifiedByUser: string;
    lastModifiedDateTime: string | Date;
}