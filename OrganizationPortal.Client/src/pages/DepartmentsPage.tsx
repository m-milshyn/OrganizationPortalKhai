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
import { Textarea } from '../components/ui/textarea'
import { useAuth } from '../context/AuthContext'
import type { Department } from '../types'

type DepartmentForm = {
  name: string
  budget: string
  isActive: boolean
  description: string
  location: string
}

const emptyForm: DepartmentForm = {
  name: '',
  budget: '100000',
  isActive: true,
  description: '',
  location: '',
}

export function DepartmentsPage() {
  const { user } = useAuth()
  const [items, setItems] = useState<Department[]>([])
  const [error, setError] = useState<string | null>(null)
  const [loading, setLoading] = useState(false)
  const [drawerOpen, setDrawerOpen] = useState(false)
  const [editing, setEditing] = useState<Department | null>(null)
  const [form, setForm] = useState<DepartmentForm>(emptyForm)

  const isAdmin = user?.role === 'Admin'
  const title = useMemo(
    () => (editing ? 'Редагування відділу' : 'Створення відділу'),
    [editing],
  )

  async function load() {
    setError(null)
    setLoading(true)
    try {
      const data = await apiFetch<Department[]>('/api/departments')
      setItems(data)
    } catch (e) {
      setError(e instanceof Error ? e.message : 'Помилка')
    } finally {
      setLoading(false)
    }
  }

  useEffect(() => {
    void load()
  }, [])

  function openCreate() {
    setEditing(null)
    setForm(emptyForm)
    setDrawerOpen(true)
  }

  function openEdit(item: Department) {
    setEditing(item)
    setForm({
      name: item.name,
      budget: String(item.budget),
      isActive: item.isActive,
      description: item.description ?? '',
      location: item.location ?? '',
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
    try {
      const payload = {
        name: form.name.trim(),
        budget: Number(form.budget),
        isActive: form.isActive,
        description: form.description.trim() || null,
        location: form.location.trim() || null,
      }

      if (editing) {
        await apiFetch(`/api/departments/${editing.id}`, {
          method: 'PUT',
          body: JSON.stringify(payload),
        })
      } else {
        await apiFetch('/api/departments', {
          method: 'POST',
          body: JSON.stringify(payload),
        })
      }

      closeDrawer()
      await load()
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Помилка')
    }
  }

  async function removeDepartment(item: Department) {
    if (!window.confirm(`Видалити відділ "${item.name}"?`)) return
    try {
      await apiFetch(`/api/departments/${item.id}`, { method: 'DELETE' })
      await load()
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Помилка')
    }
  }

  return (
    <div className="panel">
      <div className="section-head">
        <h1>Відділи</h1>
        <div className="actions">
          <Button type="button" variant="outline" onClick={() => void load()}>
            Оновити
          </Button>
          {isAdmin && (
            <Button type="button" onClick={openCreate}>
              + Створити
            </Button>
          )}
        </div>
      </div>
      {error && <p className="error">{error}</p>}

      <div className="table-wrap">
        <Table className="table">
          <TableHeader>
            <TableRow>
              <TableHead>ID</TableHead>
              <TableHead>Назва</TableHead>
              <TableHead>Бюджет</TableHead>
              <TableHead>Активний</TableHead>
              <TableHead>Опис</TableHead>
              <TableHead>Локація</TableHead>
              <TableHead>Дії</TableHead>
            </TableRow>
          </TableHeader>
          <TableBody>
            {items.map((d) => (
              <TableRow key={d.id}>
                <TableCell>{d.id}</TableCell>
                <TableCell>{d.name}</TableCell>
                <TableCell>{d.budget.toLocaleString('uk-UA')}</TableCell>
                <TableCell>{d.isActive ? 'Так' : 'Ні'}</TableCell>
                <TableCell>{d.description ?? '—'}</TableCell>
                <TableCell>{d.location ?? '—'}</TableCell>
                <TableCell>
                  {isAdmin ? (
                    <div className="actions">
                      <Button type="button" variant="outline" onClick={() => openEdit(d)}>
                        Ред.
                      </Button>
                      <Button
                        type="button"
                        variant="destructive"
                        onClick={() => void removeDepartment(d)}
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
            {!loading && items.length === 0 && (
              <TableRow>
                <TableCell colSpan={7} className="muted">Немає даних</TableCell>
              </TableRow>
            )}
          </TableBody>
        </Table>
      </div>

      <EntityDrawer open={drawerOpen} title={title} onClose={closeDrawer}>
        <form className="form-grid" onSubmit={submitForm}>
          <label className="field">
            Назва
            <Input
              value={form.name}
              onChange={(e) => setForm((p) => ({ ...p, name: e.target.value }))}
              required
            />
          </label>
          <label className="field">
            Бюджет
            <Input
              type="number"
              min="0"
              value={form.budget}
              onChange={(e) => setForm((p) => ({ ...p, budget: e.target.value }))}
              required
            />
          </label>
          <label className="field full">
            Опис
            <Textarea
              value={form.description}
              onChange={(e) => setForm((p) => ({ ...p, description: e.target.value }))}
            />
          </label>
          <label className="field full">
            Локація
            <Input
              value={form.location}
              onChange={(e) => setForm((p) => ({ ...p, location: e.target.value }))}
            />
          </label>
          <label className="field">
            Активний
            <select
              value={String(form.isActive)}
              onChange={(e) =>
                setForm((p) => ({ ...p, isActive: e.target.value === 'true' }))
              }
            >
              <option value="true">Так</option>
              <option value="false">Ні</option>
            </select>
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
