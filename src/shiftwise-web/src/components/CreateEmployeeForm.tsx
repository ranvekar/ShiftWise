import { useState } from 'react'
import type { FormEvent } from 'react'

type Employee = {
  id: number
  name: string
}

type Props = {
  onCreated: () => void
}

export default function CreateEmployeeForm({ onCreated }: Props) {
  const [name, setName] = useState('')
  const [saving, setSaving] = useState(false)
  const [error, setError] = useState<string | null>(null)
  const [success, setSuccess] = useState<string | null>(null)

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()

    const trimmedName = name.trim()

    setError(null)
    setSuccess(null)

    if (!trimmedName || trimmedName.length > 100) {
      setError('Enter a name between 1 and 100 characters.')
      return
    }

    setSaving(true)

    try {
      const response = await fetch('/api/employees', {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
        },
        body: JSON.stringify({ name: trimmedName }),
      })

      if (!response.ok) {
        throw new Error(
          `Could not create employee (${response.status}).`,
        )
      }

      const employee: Employee = await response.json()

      setSuccess(`Created ${employee.name} with ID ${employee.id}.`)
      setName('')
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
    <section aria-labelledby="create-employee-heading">
      <h2 id="create-employee-heading">Create employee</h2>

      <form className="schedule-filter" onSubmit={handleSubmit}>
        <label htmlFor="employee-name">
          Employee name
          <input
            id="employee-name"
            type="text"
            value={name}
            onChange={(event) => {
              setName(event.target.value)
              setError(null)
              setSuccess(null)
            }}
            maxLength={100}
            required
            disabled={saving}
          />
        </label>

        <button type="submit" disabled={saving}>
          {saving ? 'Saving…' : 'Create employee'}
        </button>
      </form>

      {error && <p role="alert">{error}</p>}
      {success && <p role="status">{success}</p>}
    </section>
  )
}