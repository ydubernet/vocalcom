import React, { useState } from 'react'
import TextField from '@mui/material/TextField'
import Button from '@mui/material/Button'
import Box from '@mui/material/Box'
import Snackbar from '@mui/material/Snackbar'
import Alert from '@mui/material/Alert'

export default function OrderForm({ onAdd }) {
  const [clientName, setClientName] = useState('')
  const [amount, setAmount] = useState('')
  const [error, setError] = useState(null)

  const submit = async (e) => {
    e.preventDefault(); setError(null)

    const payload = { clientName, amount: parseFloat(amount), status: 'Pending' }

    try {
      await onAdd(payload)
      setClientName(''); setAmount('')
    } catch (e) {
      // Robust extraction of backend error message(s) and always return a string
      const extractMessage = (err) => {
        const resp = err?.response?.data ?? err?.response ?? null
        const candidate = resp ?? err

        const flatten = (x) => {
          if (!x) return ''
          if (typeof x === 'string') return x
          if (Array.isArray(x)) return x.map(v => (typeof v === 'string' ? v : JSON.stringify(v))).join(' ')
          if (typeof x === 'object') {
            // If it's a dictionary of arrays (ProblemDetails.errors), join values
            try {
              const vals = Object.values(x).map(v => {
                if (Array.isArray(v)) return v.join(' ')
                if (typeof v === 'object') return JSON.stringify(v)
                return String(v)
              })
              return vals.join(' ')
            } catch {
              try { return JSON.stringify(x) } catch { return String(x) }
            }
          }
          return String(x)
        }

        // ProblemDetails from ASP.NET Core
        if (candidate && candidate.errors && typeof candidate.errors === 'object') {
          return flatten(candidate.errors) || (candidate.title ?? candidate.detail ?? JSON.stringify(candidate))
        }

        // Generic ProblemDetails fields
        if (candidate && (candidate.title || candidate.detail)) {
          return String(candidate.title ?? candidate.detail)
        }

        // Our middleware payload: { error: { message, details } }
        if (candidate && candidate.error) {
          const eobj = candidate.error
          if (eobj.details && eobj.details.errors) return flatten(eobj.details.errors)
          if (eobj.message) return String(eobj.message)
          return flatten(eobj.details) || JSON.stringify(eobj)
        }

        // If candidate is a simple string
        if (typeof candidate === 'string') return candidate

        // If candidate has message or title
        if (candidate && (candidate.message || candidate.error_description)) return String(candidate.message ?? candidate.error_description)

        // Fallback: stringify safely
        try {
          return typeof candidate === 'object' ? JSON.stringify(candidate) : String(candidate)
        } catch {
          return err?.message ?? 'An error occurred'
        }
      }

      const msg = extractMessage(e)
      setError(msg)
    }
  }

  return (
    <>
      <Box component="form" onSubmit={submit} sx={{mb:2, display:'flex', gap:1}}>
        <TextField label="Client name" value={clientName} onChange={e=>setClientName(e.target.value)} />
        <TextField label="Amount" value={amount} onChange={e=>setAmount(e.target.value)} />
        <Button type="submit" variant="contained">Add</Button>
      </Box>
      <Snackbar
        open={!!error}
        autoHideDuration={6000}
        onClose={() => setError(null)}
        anchorOrigin={{ vertical: 'bottom', horizontal: 'right' }}
      >
        <Alert onClose={() => setError(null)} severity="error" sx={{ width: '100%' }}>
          {error}
        </Alert>
      </Snackbar>
    </>
  )
}
