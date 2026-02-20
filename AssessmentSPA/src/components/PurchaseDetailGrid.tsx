import {useEffect, useState} from "react";
import {DataGrid, GridColDef} from "@mui/x-data-grid";
import {PurchaseDetailItemModal} from "./PurchaseDetailItemModal";
import {PurchaseDetailGridFooter} from "./PurchaseDetailGridFooter";
import {PurchaseDetailGridToolbar} from "./PurchaseDetailGridToolbar";

export const PurchaseDetailGrid = () => {

    const [count, setCount] = useState(0);
    const [rows, setRows] = useState<PurchaseDetailItem[]>([]);
    const [loading, setLoading] = useState(true);
    const [selectedRow, setSelectedRow] = useState<any | null>(null);
    const [isModalOpen, setIsModalOpen] = useState(false);

    const columns: GridColDef<PurchaseDetailItem[]>[] = [
        {
            field: 'purchaseDetailItemAutoId',
            headerName: 'ID',
            width: 100,
            editable: false,
            filterable: true,
        },
        {
            field: 'purchaseOrderNumber',
            headerName: 'PO #',
            type: 'number',
            width: 100,
            editable: true,
            filterable: true,
        },
        {
            field: 'lineNumber',
            headerName: 'Line #',
            type: 'number',
            width: 100,
            editable: true,
            filterable: true,
        },
        {
            field: 'itemNumber',
            headerName: 'Item #',
            type: 'number',
            width: 100,
            editable: true,
            filterable: true,
        },
        {
            field: 'itemName',
            headerName: 'Item Name',
            width: 150,
            editable: true,
            filterable: true,
        },
        {
            field: 'itemDescription',
            headerName: 'Item Description',
            width: 200,
            editable: true,
            filterable: true,
        },
        {
            field: 'purchasePrice',
            headerName: 'Purchase Price',
            type: 'number',
            width: 120,
            editable: true,
            filterable: true,
        },
        {
            field: 'purchaseQuantity',
            headerName: 'Qty',
            type: 'number',
            width: 100,
            editable: true,
            filterable: true,
        },
        {
            field: 'lastModifiedByUser',
            headerName: 'Last Modified By',
            width: 125,
            editable: true,
            filterable: true,
        },
        {
            field: 'lastModifiedDateTime',
            headerName: 'Last Modified',
            type: 'dateTime',
            width: 200,
            editable: true,
            filterable: true,
            valueGetter: (value) => new Date(value)
        }
    ];

    const loadData = async () => {
        try {
            setLoading(true);
            const res = await fetch('https://localhost:7029/api/purchasedetailitems');
            if (!res.ok) throw new Error('Failed');
            const data = await res.json();

            setRows(data);
        } catch (error) {
            console.error("Error fetching rows:", error);
        } finally {
            setLoading(false);
        }
    };

    const handleSave = async (formData) => {
        setIsModalOpen(false);
        setLoading(true);
        const payload = {
            ...formData,
            purchaseQuantity: Number(formData.purchaseQuantity),
            purchasePrice: Number(formData.purchasePrice),
            itemNumber: Number(formData.itemNumber),
            lastModifiedDateTime: new Date().toISOString(),
            itemDescription: formData.itemDescription?.trim() === "" ? null : formData.itemDescription,
        };

        const isEditing = !!selectedRow;
        const url = isEditing
            ? `https://localhost:7029/api/purchasedetailitems/${selectedRow.purchaseDetailItemAutoId}`
            : 'https://localhost:7029/api/purchasedetailitems';

        try {
            const response = await fetch(url, {
                method: isEditing ? 'PUT' : 'POST',
                headers: {'Content-Type': 'application/json'},
                body: JSON.stringify(payload),
            });

            if (response.ok) await loadData();
        } catch (error) {
            console.error("Save error:", error);
        } finally {
            setLoading(false);
            setSelectedRow(null);
        }
    };

    useEffect(() => {
        loadData();
    }, []);

    return (
        <div className="w-1/2 m-auto">
            <DataGrid
                rows={rows}
                columns={columns}
                loading={loading}
                getRowId={(row) => row.purchaseDetailItemAutoId}
                onRowDoubleClick={(params) => {
                    setSelectedRow(params.row);
                    setIsModalOpen(true);
                }}
                showToolbar={true}
                slots={{footer: PurchaseDetailGridFooter, toolbar: PurchaseDetailGridToolbar}}
                slotProps={{
                    footer: {
                        onAddRow: () => {
                            setSelectedRow(null);
                            setIsModalOpen(true);
                        }
                    }
                }}
            />
            <PurchaseDetailItemModal
                open={isModalOpen}
                initialData={selectedRow}
                onClose={() => {
                    setIsModalOpen(false);
                    setSelectedRow(null);
                }}
                onSave={handleSave}
            />
        </div>
    )
}