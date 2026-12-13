import { useEffect, useState } from 'react'

type Employee = {
  id: number
  name: string
}

type Props = {
  refreshKey: number
}

export default function EmployeeList({ refreshKey }: Props) {
  const [employees, setEmployees] = useState<Employee[]>([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)

  useEffect(() => {
    const controller = new AbortController()

    async function loadEmployees() {
      try {
        const response = await fetch('/api/employees', {
          signal: controller.signal,
        })

        if (!response.ok) {
          throw new Error(
            `Could not load employees (${response.status}).`,
          )
        }

        const data: Employee[] = await response.json()

        if (!controller.signal.aborted) {
          setEmployees(data)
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

    void loadEmployees()

    return () => controller.abort()
  }, [refreshKey])

  return (
    <section aria-labelledby="employees-heading">
      <h2 id="employees-heading">Employees</h2>

      {loading ? (
        <p role="status">Loading employees…</p>
      ) : error ? (
        <p role="alert">{error}</p>
      ) : employees.length === 0 ? (
        <p>No employees yet.</p>
      ) : (
        <ul>
          {employees.map((employee) => (
            <li key={employee.id}>
              {employee.name} — ID {employee.id}
            </li>
          ))}
        </ul>
      )}
    </section>
  )
}