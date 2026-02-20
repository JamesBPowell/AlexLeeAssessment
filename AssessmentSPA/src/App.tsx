import {useState, useEffect} from 'react'
import {DataGrid, GridColDef} from '@mui/x-data-grid';
import {PurchaseDetailGrid} from './components/PurchaseDetailGrid'

export default function App() {
  return (
      <div>
        <PurchaseDetailGrid />
      </div>
  );
}