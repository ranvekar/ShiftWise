import { useEffect, useState } from 'react'

type Shift = {
  id: number
  start: string
  end: string
}

type Props = {
  refreshKey: number
}

export default function ShiftList({ refreshKey }: Props) {
  const [shifts, setShifts] = useState<Shift[]>([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)

  useEffect(() => {
    const controller = new AbortController()

    async function loadShifts() {
      try {
        const response = await fetch('/api/shifts', {
          signal: controller.signal,
        })

        if (!response.ok) {
          throw new Error(`Could not load shifts (${response.status}).`)
        }

        const data: Shift[] = await response.json()

        if (!controller.signal.aborted) {
          setShifts(data)
          setError(null)
        }
      } catch (error) {
        if (!controller.signal.aborted) {
          setError(
            error instanceof Error
              ? error.message
              : 'An unexpected error occurred.',
          )
        }
      } finally {
        if (!controller.signal.aborted) {
          setLoading(false)
        }
      }
    }

    void loadShifts()

    return () => controller.abort()
  }, [refreshKey])

  return (
    <section aria-labelledby="shifts-heading">
      <h2 id="shifts-heading">Shifts</h2>

      {loading ? (
        <p role="status">Loading shifts…</p>
      ) : error ? (
        <p role="alert">{error}</p>
      ) : shifts.length === 0 ? (
        <p>No shifts created yet.</p>
      ) : (
        <div className="table-container">
          <table>
            <thead>
              <tr>
                <th scope="col">ID</th>
                <th scope="col">Start</th>
                <th scope="col">End</th>
              </tr>
            </thead>
            <tbody>
              {shifts.map((shift) => (
                <tr key={shift.id}>
                  <td>{shift.id}</td>
                  <td>{new Date(shift.start).toLocaleString()}</td>
                  <td>{new Date(shift.end).toLocaleString()}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </section>
  )
}