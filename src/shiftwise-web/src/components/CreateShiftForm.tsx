import { useState } from 'react'
import type { FormEvent } from 'react'

type Shift = {
  id: number
  start: string
  end: string
}

type Props = {
  onCreated: () => void
}


export default function CreateShiftForm({ onCreated }: Props) {
  const [start, setStart] = useState('')
  const [end, setEnd] = useState('')
  const [saving, setSaving] = useState(false)
  const [error, setError] = useState<string | null>(null)
  const [success, setSuccess] = useState<string | null>(null)

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    setError(null)
    setSuccess(null)

    const startDate = new Date(start)
    const endDate = new Date(end)

    if (
      !Number.isFinite(startDate.getTime()) ||
      !Number.isFinite(endDate.getTime())
    ) {
      setError('Enter a valid start and end time.')
      return
    }

    if (endDate <= startDate) {
      setError('Shift end must be after its start.')
      return
    }

    setSaving(true)

    try {
      const response = await fetch('/api/shifts', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({
          start: startDate.toISOString(),
          end: endDate.toISOString(),
        }),
      })

      if (!response.ok) {
        throw new Error(`Could not create shift (${response.status}).`)
      }

      const shift: Shift = await response.json()

      setSuccess(`Created shift with ID ${shift.id}.`)
      setStart('')
      setEnd('')
      onCreated()
    } catch (error) {
      setError(
        error instanceof Error
          ? error.message
          : 'An unexpected error occurred.',
      )
    } finally {
      setSaving(false)
    }
  }

  return (
    <section aria-labelledby="create-shift-heading">
      <h2 id="create-shift-heading">Create shift</h2>
      <p>Enter times in your browser’s local timezone.</p>

      <form className="schedule-filter" onSubmit={handleSubmit}>
        <label htmlFor="shift-start">
          Start
          <input
            id="shift-start"
            type="datetime-local"
            value={start}
            onChange={(event) => {
              setStart(event.target.value)
              setError(null)
              setSuccess(null)
            }}
            required
            disabled={saving}
          />
        </label>

        <label htmlFor="shift-end">
          End
          <input
            id="shift-end"
            type="datetime-local"
            value={end}
            onChange={(event) => {
              setEnd(event.target.value)
              setError(null)
              setSuccess(null)
            }}
            required
            disabled={saving}
          />
        </label>

        <button type="submit" disabled={saving}>
          {saving ? 'Saving…' : 'Create shift'}
        </button>
      </form>

      {error && <p role="alert">{error}</p>}
      {success && <p role="status">{success}</p>}
    </section>
  )
}