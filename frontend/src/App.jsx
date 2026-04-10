import React, { useEffect, useMemo, useState } from 'react'
import axios from 'axios'
import Container from '@mui/material/Container'
import Typography from '@mui/material/Typography'
import OrdersTable from './components/OrdersTable'
import OrderForm from './components/OrderForm'

const API = import.meta.env.VITE_API_URL ?? 'http://localhost:5000/api'

export default function App() {
  const [orders, setOrders] = useState([])
  const [error, setError] = useState(null)

  const fetchOrders = async () => {
    try {
      const res = await axios.get(`${API}/orders`)
      setOrders(res.data)
    } catch (e) {
      setError(e.response?.data ?? e.message)
    }
  }

  useEffect(() => { fetchOrders() }, [])

  const memoOrders = useMemo(() => orders, [orders])

  const addOrder = async (o) => {
    try {
      await axios.post(`${API}/orders`, o);
      fetchOrders()
    } catch (e) {
      setError(e.response?.data ?? e.message)
      throw e
    }
  }

  const updateStatus = async (id, status) => {
    try { await axios.put(`${API}/orders/${id}`, { status }); fetchOrders() } catch (e) { setError(e.response?.data ?? e.message) }
  }

  const remove = async (id) => {
    try { await axios.delete(`${API}/orders/${id}`); fetchOrders() } catch (e) { setError(e.response?.data ?? e.message) }
  }

  return (
    <Container sx={{py:4}}>
      <Typography variant="h4" gutterBottom>Orders</Typography>
      {error && <Typography color="error">{String(error)}</Typography>}
      <OrderForm onAdd={addOrder} />
      <OrdersTable orders={memoOrders} onUpdate={updateStatus} onDelete={remove} />
    </Container>
  )
}
