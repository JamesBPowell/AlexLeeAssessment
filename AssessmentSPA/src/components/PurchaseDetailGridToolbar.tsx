import {
    GridToolbarContainer,
    GridToolbarExport,
    GridToolbarFilterButton
} from '@mui/x-data-grid';
import {Typography, Box} from '@mui/material';

export const PurchaseDetailGridToolbar = () => {
    return (
        <GridToolbarContainer sx={{justifyContent: 'space-between', padding: '8px 16px'}}>
            <Typography variant="h6" component="div" sx={{fontWeight: 'bold', color: 'primary.main'}}>
                Purchase Details
            </Typography>
        </GridToolbarContainer>
    );
};