import {GridFooterContainer, GridFooter} from '@mui/x-data-grid';
import {Button} from '@mui/material';
import AddIcon from '@mui/icons-material/Add';

export const PurchaseDetailGridFooter = (props: any) => {
    const {onAddRow} = props;

    return (
        <GridFooterContainer>
            <Button
                size="small"
                startIcon={<AddIcon/>}
                onClick={onAddRow}
                sx={{ml: 2}}
            >
                Add Record
            </Button>
            <GridFooter/>
        </GridFooterContainer>
    );
};