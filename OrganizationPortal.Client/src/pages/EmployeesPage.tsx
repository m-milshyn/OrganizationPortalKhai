import { useEffect, useMemo, useState } from 'react'
import type { FormEvent } from 'react'
import { apiFetch } from '../api/http'
import { EntityDrawer } from '../components/EntityDrawer'
import { Button } from '../components/ui/button'
import { Input } from '../components/ui/input'
import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from '../components/ui/table'
import { useAuth } from '../context/AuthContext'
import type { Department, Employee, Position } from '../types'

type EmployeeForm = {
  firstName: string
  lastName: string
  email: string
  salary: string
  hireDate: string
  departmentId: string
  positionId: string
  phoneNumber: string
}

const emptyForm: EmployeeForm = {
  firstName: '',
  lastName: '',
  email: '',
  salary: '50000',
  hireDate: new Date().toISOString().slice(0, 10),
  departmentId: '',
  positionId: '',
  phoneNumber: '',
}

export function EmployeesPage() {
  const { user } = useAuth()
  const [items, setItems] = useState<Employee[]>([])
  const [departments, setDepartments] = useState<Department[]>([])
  const [positions, setPositions] = useState<Position[]>([])
  const [q, setQ] = useState('')
  const [departmentIdFilter, setDepartmentIdFilter] = useState('')
  const [drawerOpen, setDrawerOpen] = useState(false)
  const [editing, setEditing] = useState<Employee | null>(null)
  const [form, setForm] = useState<EmployeeForm>(emptyForm)
  const [error, setError] = useState<string | null>(null)

  const isAdmin = user?.role === 'Admin'
  const title = useMemo(
    () => (editing ? 'Редагування співробітника' : 'Створення співробітника'),
    [editing],
  )

  async function loadEmployees() {
    setError(null)
    try {
      const params = new URLSearchParams()
      if (q.trim()) params.set('q', q.trim())
      if (departmentIdFilter.trim()) params.set('departmentId', departmentIdFilter.trim())
      const qs = params.toString()
      const data = await apiFetch<Employee[]>(
        `/api/employees${qs ? `?${qs}` : ''}`,
      )
      setItems(data)
    } catch (e) {
      setError(e instanceof Error ? e.message : 'Помилка')
    }
  }

  async function loadLookups() {
    try {
      const [deps, poss] = await Promise.all([
        apiFetch<Department[]>('/api/departments'),
        apiFetch<Position[]>('/api/positions'),
      ])
      setDepartments(deps)
      setPositions(poss)
    } catch (e) {
      setError(e instanceof Error ? e.message : 'Помилка')
    }
  }

  useEffect(() => {
    void loadEmployees()
    void loadLookups()
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [])

  async function onSearch(e: FormEvent<HTMLFormElement>) {
    e.preventDefault()
    await loadEmployees()
  }

  function openCreate() {
    setEditing(null)
    setForm(emptyForm)
    setDrawerOpen(true)
  }

  function openEdit(employee: Employee) {
    setEditing(employee)
    setForm({
      firstName: employee.firstName,
      lastName: employee.lastName,
      email: employee.email,
      salary: String(employee.salary),
      hireDate: employee.hireDate.slice(0, 10),
      departmentId: employee.departmentId ? String(employee.departmentId) : '',
      positionId: employee.positionId ? String(employee.positionId) : '',
      phoneNumber: employee.phoneNumber ?? '',
    })
    setDrawerOpen(true)
  }

  function closeDrawer() {
    setDrawerOpen(false)
    setEditing(null)
    setForm(emptyForm)
  }

  async function submitForm(e: FormEvent<HTMLFormElement>) {
    e.preventDefault()
    const payload = {
      firstName: form.firstName.trim(),
      lastName: form.lastName.trim(),
      email: form.email.trim(),
      salary: Number(form.salary),
      hireDate: new Date(form.hireDate).toISOString(),
      departmentId: form.departmentId ? Number(form.departmentId) : null,
      positionId: form.positionId ? Number(form.positionId) : null,
      phoneNumber: form.phoneNumber.trim() || null,
    }

    try {
      if (editing) {
        await apiFetch(`/api/employees/${editing.id}`, {
          method: 'PUT',
          body: JSON.stringify(payload),
        })
      } else {
        await apiFetch('/api/employees', {
          method: 'POST',
          body: JSON.stringify(payload),
        })
      }
      closeDrawer()
      await loadEmployees()
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Помилка')
    }
  }

  async function removeEmployee(employee: Employee) {
    if (!window.confirm(`Видалити співробітника "${employee.firstName} ${employee.lastName}"?`)) return
    try {
      await apiFetch(`/api/employees/${employee.id}`, { method: 'DELETE' })
      await loadEmployees()
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Помилка')
    }
  }

  return (
    <div className="panel">
      <div className="section-head">
        <h1>Співробітники</h1>
        <div className="actions">
          <Button type="button" variant="outline" onClick={() => void loadEmployees()}>
            Оновити
          </Button>
          {isAdmin && (
            <Button type="button" onClick={openCreate}>
              + Створити
            </Button>
          )}
        </div>
      </div>
      <form onSubmit={onSearch} className="toolbar">
        <label className="field">
          Пошук
          <Input
            value={q}
            onChange={(e) => setQ(e.target.value)}
            placeholder="ПІБ або email (напр. Ольга Волкова)"
          />
        </label>
        <label className="field">
          Відділ
          <select
            value={departmentIdFilter}
            onChange={(e) => setDepartmentIdFilter(e.target.value)}
          >
            <option value="">Усі відділи</option>
            {departments.map((d) => (
              <option key={d.id} value={d.id}>
                {d.name}
              </option>
            ))}
          </select>
        </label>
        <Button type="submit">Знайти</Button>
      </form>

      {error && <p className="error">{error}</p>}

      <div className="table-wrap">
        <Table className="table">
          <TableHeader>
            <TableRow>
              <TableHead>ID</TableHead>
              <TableHead>ПІБ</TableHead>
              <TableHead>Email</TableHead>
              <TableHead>Відділ</TableHead>
              <TableHead>Посада</TableHead>
              <TableHead>ЗП</TableHead>
              <TableHead>Дії</TableHead>
            </TableRow>
          </TableHeader>
          <TableBody>
            {items.map((e) => (
              <TableRow key={e.id}>
                <TableCell>{e.id}</TableCell>
                <TableCell>{e.firstName} {e.lastName}</TableCell>
                <TableCell>{e.email}</TableCell>
                <TableCell>{e.departmentName ?? '—'}</TableCell>
                <TableCell>{e.positionTitle ?? '—'}</TableCell>
                <TableCell>{e.salary.toLocaleString('uk-UA')}</TableCell>
                <TableCell>
                  {isAdmin ? (
                    <div className="actions">
                      <Button type="button" variant="outline" onClick={() => openEdit(e)}>
                        Ред.
                      </Button>
                      <Button
                        type="button"
                        variant="destructive"
                        onClick={() => void removeEmployee(e)}
                      >
                        Видал.
                      </Button>
                    </div>
                  ) : (
                    <span className="muted">read-only</span>
                  )}
                </TableCell>
              </TableRow>
            ))}
            {items.length === 0 && (
              <TableRow>
                <TableCell colSpan={7} className="muted">Немає співробітників за заданим фільтром</TableCell>
              </TableRow>
            )}
          </TableBody>
        </Table>
      </div>

      <EntityDrawer open={drawerOpen} title={title} onClose={closeDrawer}>
        <form className="form-grid" onSubmit={submitForm}>
          <label className="field">
            Ім'я
            <Input
              value={form.firstName}
              onChange={(e) => setForm((p) => ({ ...p, firstName: e.target.value }))}
              required
            />
          </label>
          <label className="field">
            Прізвище
            <Input
              value={form.lastName}
              onChange={(e) => setForm((p) => ({ ...p, lastName: e.target.value }))}
              required
            />
          </label>
          <label className="field full">
            Email
            <Input
              type="email"
              value={form.email}
              onChange={(e) => setForm((p) => ({ ...p, email: e.target.value }))}
              required
            />
          </label>
          <label className="field">
            Зарплата
            <Input
              type="number"
              min="0"
              value={form.salary}
              onChange={(e) => setForm((p) => ({ ...p, salary: e.target.value }))}
              required
            />
          </label>
          <label className="field">
            Дата найму
            <Input
              type="date"
              value={form.hireDate}
              onChange={(e) => setForm((p) => ({ ...p, hireDate: e.target.value }))}
              required
            />
          </label>
          <label className="field">
            Відділ
            <select
              value={form.departmentId}
              onChange={(e) => setForm((p) => ({ ...p, departmentId: e.target.value }))}
            >
              <option value="">Не задано</option>
              {departments.map((d) => (
                <option key={d.id} value={d.id}>{d.name}</option>
              ))}
            </select>
          </label>
          <label className="field">
            Посада
            <select
              value={form.positionId}
              onChange={(e) => setForm((p) => ({ ...p, positionId: e.target.value }))}
            >
              <option value="">Не задано</option>
              {positions.map((p) => (
                <option key={p.id} value={p.id}>{p.title}</option>
              ))}
            </select>
          </label>
          <label className="field full">
            Телефон
            <Input
              value={form.phoneNumber}
              onChange={(e) => setForm((p) => ({ ...p, phoneNumber: e.target.value }))}
            />
          </label>
          <div className="field full">
            <div className="actions">
              <Button type="submit">
                {editing ? 'Зберегти зміни' : 'Створити'}
              </Button>
              <Button type="button" variant="outline" onClick={closeDrawer}>
                Скасувати
              </Button>
            </div>
          </div>
        </form>
      </EntityDrawer>
    </div>
  )
}
