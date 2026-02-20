import {useState, useEffect} from "react";
import {Dialog, DialogTitle, DialogContent, TextField, DialogActions, Button, Box} from "@mui/material";
import {PurchaseDetailItem} from '../models/PurchaseDetailItem'

interface PurchaseDetailItemModalProps {
    open: boolean;
    onClose: () => void;
    onSave: (data: Partial<PurchaseDetailItem>) => void;
    initialData: PurchaseDetailItem | null;
}

export const PurchaseDetailItemModal = ({open, onClose, onSave, initialData}): PurchaseDetailItemModalProps => {
    const defaultData: Partial<PurchaseDetailItem> = {
        purchaseOrderNumber: 0,
        itemNumber: 0,
        itemName: '',
        itemDescription: null,
        purchasePrice: 0,
        purchaseQuantity: 0,
        lastModifiedByUser: 'SystemUser',
        lastModifiedDateTime: new Date(),
    };

    const [formData, setFormData] = useState<Partial<PurchaseDetailItem>>(defaultData);

    const isFormValid = (() => {
        const nameIsValid = (formData.itemName?.trim() ?? '') !== '';
        const userIsValid = (formData.lastModifiedByUser?.trim() ?? '') !== '';
        const poIsValid = (formData.purchaseOrderNumber ?? 0) > 0;
        const itemNumIsValid = (formData.itemNumber ?? 0) > 0;
        const priceIsValid = (formData.purchasePrice ?? -1) >= 0;
        const qtyIsValid = (formData.purchaseQuantity ?? 0) > 0;

        return nameIsValid && userIsValid && poIsValid && itemNumIsValid && priceIsValid && qtyIsValid;
    })();

    useEffect(() => {
        if (initialData) {
            setFormData(initialData);
        } else {
            setFormData(defaultData);
        }
    }, [initialData, open]);

    const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
        const {name, value, type} = e.target;
        // Ensure numbers stay numbers for the C# API
        setFormData(prev => ({
            ...prev,
            [name]: type === 'number' ? parseFloat(value) || 0 : value
        }));
    };

    return (
        <Dialog open={open} onClose={onClose}>
            <DialogTitle className="font-bold pb-4">
                {initialData ? 'Edit Purchase Detail' : 'Create New Purchase Detail'}
            </DialogTitle>

            <DialogContent className="!pt-8 pb-4">
                <Box className="grid grid-cols-2 gap-x-4 gap-y-6 overflow-visible">

                    <TextField
                        required
                        name="purchaseOrderNumber"
                        label="PO Number"
                        value={formData.purchaseOrderNumber}
                        onChange={handleChange}
                        error={formData.purchaseOrderNumber === 0}
                    />

                    <TextField
                        name="lineNumber"
                        label="Line Number"
                        value={formData.lineNumber ?? ''}
                        disabled // Read-only
                        placeholder="Auto-generated"
                        helperText="Assigned by system"
                    />

                    <TextField
                        required
                        name="itemNumber"
                        label="Item ID/Number"
                        type="number"
                        value={formData.itemNumber}
                        onChange={handleChange}
                        error={formData.itemNumber === 0}
                    />

                    <TextField
                        required
                        name="itemName"
                        label="Item Name"
                        value={formData.itemName}
                        onChange={handleChange}
                        error={formData.itemName === ''}
                    />

                    <Box className="col-span-2">
                        <TextField
                            name="itemDescription"
                            label="Description (Optional)"
                            value={formData.itemDescription || ''}
                            onChange={handleChange}
                            fullWidth
                            multiline
                            rows={2}
                            placeholder="Enter item details..."
                        />
                    </Box>

                    <TextField
                        required
                        name="purchasePrice"
                        label="Unit Price"
                        type="number"
                        value={formData.purchasePrice}
                        onChange={handleChange}
                    />

                    <TextField
                        required
                        name="purchaseQuantity"
                        label="Quantity"
                        type="number"
                        value={formData.purchaseQuantity}
                        onChange={handleChange}
                    />

                    <Box className="col-span-2 grid grid-cols-2 gap-4">
                        <TextField
                            required
                            name="lastModifiedByUser"
                            label="Modified By"
                            value={formData.lastModifiedByUser || ''}
                            onChange={handleChange}
                            size="small"
                            error={(formData.lastModifiedByUser?.trim() ?? '') === ''}
                        />
                        <TextField
                            label="Last Modified Date"
                            value={formData.lastModifiedDateTime ? new Date(formData.lastModifiedDateTime).toLocaleString() : 'New Record'}
                            disabled
                            size="small"
                        />
                    </Box>
                </Box>
            </DialogContent>

            <DialogActions className="p-4 border-t">
                <Button onClick={onClose}>Cancel</Button>
                <Button
                    onClick={() => onSave(formData)}
                    variant="contained"
                    disabled={!isFormValid}
                    className={`${!isFormValid ? 'bg-gray-300' : 'bg-blue-600'}`}
                >
                    {initialData ? 'Update' : 'Create'}
                </Button>
            </DialogActions>
        </Dialog>
    );
};