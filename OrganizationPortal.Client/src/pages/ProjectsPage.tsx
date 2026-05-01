import { useEffect, useMemo, useState } from 'react'
import type { FormEvent } from 'react'
import { apiFetch } from '../api/http'
import { EntityDrawer } from '../components/EntityDrawer'
import { Badge } from '../components/ui/badge'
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
import type { Department, Project } from '../types'

type ProjectForm = {
  name: string
  description: string
  budget: string
  startDate: string
  endDate: string
  status: string
  departmentId: string
}

const emptyForm: ProjectForm = {
  name: '',
  description: '',
  budget: '100000',
  startDate: new Date().toISOString().slice(0, 10),
  endDate: '',
  status: 'Новий',
  departmentId: '',
}

export function ProjectsPage() {
  const { user } = useAuth()
  const [items, setItems] = useState<Project[]>([])
  const [departments, setDepartments] = useState<Department[]>([])
  const [error, setError] = useState<string | null>(null)
  const [drawerOpen, setDrawerOpen] = useState(false)
  const [editing, setEditing] = useState<Project | null>(null)
  const [form, setForm] = useState<ProjectForm>(emptyForm)

  const canManage = user?.role === 'Admin' || user?.role === 'Manager'
  const title = useMemo(
    () => (editing ? 'Редагування проєкту' : 'Створення проєкту'),
    [editing],
  )

  async function loadProjects() {
    setError(null)
    try {
      const data = await apiFetch<Project[]>('/api/projects')
      setItems(data)
    } catch (e) {
      setError(e instanceof Error ? e.message : 'Помилка')
    }
  }

  async function loadDepartments() {
    try {
      const data = await apiFetch<Department[]>('/api/departments')
      setDepartments(data)
    } catch (e) {
      setError(e instanceof Error ? e.message : 'Помилка')
    }
  }

  useEffect(() => {
    void loadProjects()
    void loadDepartments()
  }, [])

  function openCreate() {
    setEditing(null)
    setForm({
      ...emptyForm,
      departmentId: user?.role === 'Manager' && user.departmentId ? String(user.departmentId) : '',
    })
    setDrawerOpen(true)
  }

  function openEdit(item: Project) {
    setEditing(item)
    setForm({
      name: item.name,
      description: item.description ?? '',
      budget: String(item.budget),
      startDate: item.startDate.slice(0, 10),
      endDate: item.endDate ? item.endDate.slice(0, 10) : '',
      status: item.status,
      departmentId: item.departmentId ? String(item.departmentId) : '',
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
      const departmentId =
        user?.role === 'Manager'
          ? user.departmentId
          : form.departmentId
            ? Number(form.departmentId)
            : null

      const payload = {
        name: form.name.trim(),
        description: form.description.trim() || null,
        budget: Number(form.budget),
        startDate: new Date(form.startDate).toISOString(),
        endDate: form.endDate ? new Date(form.endDate).toISOString() : null,
        status: form.status,
        departmentId,
      }

      if (editing) {
        await apiFetch(`/api/projects/${editing.id}`, {
          method: 'PUT',
          body: JSON.stringify(payload),
        })
      } else {
        await apiFetch('/api/projects', {
          method: 'POST',
          body: JSON.stringify(payload),
        })
      }

      closeDrawer()
      await loadProjects()
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Помилка')
    }
  }

  async function removeProject(project: Project) {
    if (!window.confirm(`Видалити проєкт "${project.name}"?`)) return
    try {
      await apiFetch(`/api/projects/${project.id}`, { method: 'DELETE' })
      await loadProjects()
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Помилка')
    }
  }

  return (
    <div className="panel">
      <div className="section-head">
        <h1>Проєкти</h1>
        <div className="actions">
          <Button type="button" variant="outline" onClick={() => void loadProjects()}>
            Оновити
          </Button>
          {canManage && (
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
              <TableHead>Статус</TableHead>
              <TableHead>Відділ</TableHead>
              <TableHead>Період</TableHead>
              <TableHead>Бюджет</TableHead>
              <TableHead>Дії</TableHead>
            </TableRow>
          </TableHeader>
          <TableBody>
            {items.map((p) => (
              <TableRow key={p.id}>
                <TableCell>{p.id}</TableCell>
                <TableCell>{p.name}</TableCell>
                <TableCell>
                  <Badge variant="secondary">{p.status}</Badge>
                </TableCell>
                <TableCell>{p.departmentName ?? '—'}</TableCell>
                <TableCell>
                  {p.startDate.slice(0, 10)} → {p.endDate ? p.endDate.slice(0, 10) : '—'}
                </TableCell>
                <TableCell>{p.budget.toLocaleString('uk-UA')}</TableCell>
                <TableCell>
                  {canManage ? (
                    <div className="actions">
                      <Button type="button" variant="outline" onClick={() => openEdit(p)}>
                        Ред.
                      </Button>
                      <Button
                        type="button"
                        variant="destructive"
                        onClick={() => void removeProject(p)}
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
          </TableBody>
        </Table>
      </div>

      <EntityDrawer open={drawerOpen} title={title} onClose={closeDrawer}>
        <form className="form-grid" onSubmit={submitForm}>
          <label className="field full">
            Назва
            <Input
              value={form.name}
              onChange={(e) => setForm((v) => ({ ...v, name: e.target.value }))}
              required
            />
          </label>
          <label className="field full">
            Опис
            <Textarea
              value={form.description}
              onChange={(e) => setForm((v) => ({ ...v, description: e.target.value }))}
            />
          </label>
          <label className="field">
            Бюджет
            <Input
              type="number"
              min="0"
              value={form.budget}
              onChange={(e) => setForm((v) => ({ ...v, budget: e.target.value }))}
              required
            />
          </label>
          <label className="field">
            Статус
            <select
              value={form.status}
              onChange={(e) => setForm((v) => ({ ...v, status: e.target.value }))}
            >
              <option value="Новий">Новий</option>
              <option value="В процесі">В процесі</option>
              <option value="Активний">Активний</option>
              <option value="Завершено">Завершено</option>
              <option value="Скасовано">Скасовано</option>
            </select>
          </label>
          <label className="field">
            Дата старту
            <Input
              type="date"
              value={form.startDate}
              onChange={(e) => setForm((v) => ({ ...v, startDate: e.target.value }))}
              required
            />
          </label>
          <label className="field">
            Дата завершення
            <Input
              type="date"
              value={form.endDate}
              onChange={(e) => setForm((v) => ({ ...v, endDate: e.target.value }))}
            />
          </label>
          <label className="field full">
            Відділ
            <select
              value={form.departmentId}
              disabled={user?.role === 'Manager'}
              onChange={(e) => setForm((v) => ({ ...v, departmentId: e.target.value }))}
            >
              <option value="">Не задано</option>
              {departments.map((d) => (
                <option key={d.id} value={d.id}>{d.name}</option>
              ))}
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
