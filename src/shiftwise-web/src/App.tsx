import { useEffect, useState } from 'react'
import type { FormEvent } from 'react'
import CreateEmployeeForm from './components/CreateEmployeeForm'
import EmployeeList from './components/EmployeeList'
import CreateShiftForm from './components/CreateShiftForm'
import ShiftList from './components/ShiftList'
import './App.css'

type ScheduleEntry = {
  assignmentId: number
  employeeId: number
  employeeName: string
  shiftId: number
  start: string
  end: string
}

function App() {
  const [entries, setEntries] = useState<ScheduleEntry[]>([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)

  const [from, setFrom] = useState('')
  const [to, setTo] = useState('')
  const [filterError, setFilterError] = useState<string | null>(null)
  const [requestUrl, setRequestUrl] = useState('/api/schedule')
  const [employeeRefreshKey, setEmployeeRefreshKey] = useState(0)
  const [shiftRefreshKey, setShiftRefreshKey] = useState(0)

  useEffect(() => {
    const controller = new AbortController()

    async function loadSchedule() {
      try {
        const response = await fetch(requestUrl, {
          signal: controller.signal,
        })

        if (!response.ok) {
          throw new Error(`Could not load schedule (${response.status}).`)
        }

        const data: ScheduleEntry[] = await response.json()

        if (!controller.signal.aborted) {
          setEntries(data)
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

    void loadSchedule()

    return () => controller.abort()
  }, [requestUrl])

  function changeRequest(url: string) {
    if (url !== requestUrl) {
      setLoading(true)
      setError(null)
      setRequestUrl(url)
    }
  }

  function applyFilter(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()

    if (!from || !to) {
      setFilterError('Enter both a start and an end.')
      return
    }

    const start = new Date(from)
    const end = new Date(to)

    if (
      Number.isNaN(start.getTime()) ||
      Number.isNaN(end.getTime()) ||
      end <= start
    ) {
      setFilterError('The end must be after the start.')
      return
    }

    const query = new URLSearchParams({
      from: start.toISOString(),
      to: end.toISOString(),
    })

    setFilterError(null)
    changeRequest(`/api/schedule?${query}`)
  }

  function clearFilter() {
    setFrom('')
    setTo('')
    setFilterError(null)
    changeRequest('/api/schedule')
  }

  return (
    <main>
      <h1>ShiftWise</h1>
      <CreateEmployeeForm
        onCreated={() => setEmployeeRefreshKey((current) => current + 1)}
      />
      <EmployeeList refreshKey={employeeRefreshKey} />
            <CreateShiftForm
        onCreated={() => setShiftRefreshKey((current) => current + 1)}
      />
      <ShiftList refreshKey={shiftRefreshKey} />
      <h2>Schedule overview</h2>
      <p>Times and filter inputs use your browser’s local time zone.</p>

      <form className="schedule-filter" onSubmit={applyFilter}>
        <label>
          From
          <input
            type="datetime-local"
            value={from}
            onChange={(event) => setFrom(event.target.value)}
            required
          />
        </label>

        <label>
          To
          <input
            type="datetime-local"
            value={to}
            onChange={(event) => setTo(event.target.value)}
            required
          />
        </label>

        <button type="submit">Apply filter</button>

        <button type="button" className="secondary" onClick={clearFilter}>
          Show all
        </button>
      </form>

      {filterError && <p role="alert">{filterError}</p>}

      {loading ? (
        <p role="status">Loading schedule…</p>
      ) : error ? (
        <p role="alert">{error}</p>
      ) : entries.length === 0 ? (
        <p>No assignments found for this view.</p>
      ) : (
        <div className="table-container">
          <table>
            <thead>
              <tr>
                <th scope="col">Employee</th>
                <th scope="col">Start</th>
                <th scope="col">End</th>
              </tr>
            </thead>
            <tbody>
              {entries.map((entry) => (
                <tr key={entry.assignmentId}>
                  <td>{entry.employeeName}</td>
                  <td>{new Date(entry.start).toLocaleString()}</td>
                  <td>{new Date(entry.end).toLocaleString()}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </main>
  )
}

export default App