import React from 'react'
import Table from '@mui/material/Table'
import TableBody from '@mui/material/TableBody'
import TableCell from '@mui/material/TableCell'
import TableContainer from '@mui/material/TableContainer'
import TableHead from '@mui/material/TableHead'
import TableRow from '@mui/material/TableRow'
import Button from '@mui/material/Button'
import Paper from '@mui/material/Paper'

export default function OrdersTable({ orders, onUpdate, onDelete }) {
  return (
    <TableContainer component={Paper}>
      <Table>
        <TableHead>
          <TableRow>
            <TableCell>Client</TableCell>
            <TableCell>Amount</TableCell>
            <TableCell>Status</TableCell>
            <TableCell>Actions</TableCell>
          </TableRow>
        </TableHead>
        <TableBody>
          {orders.map(o => (
            <TableRow key={o.id}>
              <TableCell>{o.clientName}</TableCell>
              <TableCell>{o.amount}</TableCell>
              <TableCell>{o.status}</TableCell>
              <TableCell>
                <Button size="small" color="success" onClick={() => onUpdate(o.id, 'Completed')}>Complete</Button>
                <Button size="small" onClick={() => onUpdate(o.id, 'Pending')}>Pending</Button>
                <Button size="small" color="warning" onClick={() => onUpdate(o.id, 'Canceled')}>Cancel</Button>
                <Button size="small" color="error" onClick={() => onDelete(o.id)}>Delete</Button>
              </TableCell>
            </TableRow>
          ))}
        </TableBody>
      </Table>
    </TableContainer>
  )
}
