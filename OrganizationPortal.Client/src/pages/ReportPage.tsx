import { useEffect, useState } from 'react'
import { apiFetch } from '../api/http'
import type { DepartmentWorkload } from '../types'

export function ReportPage() {
  const [rows, setRows] = useState<DepartmentWorkload[]>([])
  const [error, setError] = useState<string | null>(null)

  useEffect(() => {
    async function load() {
      try {
        const data = await apiFetch<DepartmentWorkload[]>(
          '/api/reports/department-workload',
        )
        setRows(data)
      } catch (e) {
        setError(e instanceof Error ? e.message : 'Помилка')
      }
    }
    void load()
  }, [])

  const totalTasks = rows.reduce((sum, row) => sum + row.totalTasks, 0)
  const totalCompleted = rows.reduce((sum, row) => sum + row.completedTasks, 0)
  const totalInProgress = rows.reduce((sum, row) => sum + row.inProgressTasks, 0)
  const completionRate = totalTasks === 0 ? 0 : Math.round((totalCompleted / totalTasks) * 100)

  return (
    <div className="panel">
      <div className="section-head">
        <h1>Звіт: навантаження по відділах</h1>
      </div>
      <p className="muted">
        Дані з T-SQL через <code>FromSqlRaw</code> на бекенді (дубль скрипта в{' '}
        <code>SqlScripts/01_report_department_workload.sql</code>).
      </p>
      {error && <p className="error">{error}</p>}
      <div className="metric-grid">
        <div className="metric-card">
          <p className="muted">Всього задач</p>
          <strong>{totalTasks}</strong>
        </div>
        <div className="metric-card">
          <p className="muted">Завершено</p>
          <strong>{totalCompleted}</strong>
        </div>
        <div className="metric-card">
          <p className="muted">В процесі</p>
          <strong>{totalInProgress}</strong>
        </div>
        <div className="metric-card">
          <p className="muted">Виконання</p>
          <strong>{completionRate}%</strong>
          <div className="progress-line">
            <span style={{ width: `${completionRate}%` }} />
          </div>
        </div>
      </div>
      <div className="table-wrap">
        <table className="table">
          <thead>
            <tr>
              <th>Відділ</th>
              <th>Всього задач</th>
              <th>Завершено</th>
              <th>В процесі</th>
              <th>% виконання</th>
            </tr>
          </thead>
          <tbody>
            {rows.map((r) => {
              const rate = r.totalTasks === 0 ? 0 : Math.round((r.completedTasks / r.totalTasks) * 100)
              return (
                <tr key={r.departmentId}>
                  <td>{r.departmentName}</td>
                  <td>{r.totalTasks}</td>
                  <td>{r.completedTasks}</td>
                  <td>{r.inProgressTasks}</td>
                  <td>{rate}%</td>
                </tr>
              )
            })}
          </tbody>
        </table>
      </div>
    </div>
  )
}
