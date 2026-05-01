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
import type { Employee, Project, ProjectTask } from '../types'

type TaskForm = {
  title: string
  description: string
  priority: string
  status: string
  projectId: string
  assignedEmployeeId: string
  startDate: string
  dueDate: string
}

const emptyForm: TaskForm = {
  title: '',
  description: '',
  priority: 'Середній',
  status: 'Новий',
  projectId: '',
  assignedEmployeeId: '',
  startDate: '',
  dueDate: '',
}

export function TasksPage() {
  const { user } = useAuth()
  const [items, setItems] = useState<ProjectTask[]>([])
  const [projects, setProjects] = useState<Project[]>([])
  const [employees, setEmployees] = useState<Employee[]>([])
  const [error, setError] = useState<string | null>(null)
  const [drawerOpen, setDrawerOpen] = useState(false)
  const [editing, setEditing] = useState<ProjectTask | null>(null)
  const [form, setForm] = useState<TaskForm>(emptyForm)

  const canManage = user?.role === 'Admin' || user?.role === 'Manager'
  const title = useMemo(
    () => (editing ? 'Редагування задачі' : 'Створення задачі'),
    [editing],
  )

  async function loadTasks() {
    setError(null)
    try {
      const data = await apiFetch<ProjectTask[]>('/api/tasks')
      setItems(data)
    } catch (e) {
      setError(e instanceof Error ? e.message : 'Помилка')
    }
  }

  async function loadLookups() {
    try {
      const [projectsRes, employeesRes] = await Promise.all([
        apiFetch<Project[]>('/api/projects'),
        apiFetch<Employee[]>('/api/employees'),
      ])
      setProjects(projectsRes)
      setEmployees(employeesRes)
    } catch (e) {
      setError(e instanceof Error ? e.message : 'Помилка')
    }
  }

  useEffect(() => {
    void loadTasks()
    void loadLookups()
  }, [])

  function openCreate() {
    setEditing(null)
    setForm({
      ...emptyForm,
      projectId: projects.length > 0 ? String(projects[0].id) : '',
    })
    setDrawerOpen(true)
  }

  function openEdit(item: ProjectTask) {
    setEditing(item)
    setForm({
      title: item.title,
      description: item.description ?? '',
      priority: item.priority,
      status: item.status,
      projectId: String(item.projectId),
      assignedEmployeeId: item.assignedEmployeeId ? String(item.assignedEmployeeId) : '',
      startDate: item.startDate ? item.startDate.slice(0, 10) : '',
      dueDate: item.dueDate ? item.dueDate.slice(0, 10) : '',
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
    if (!canManage) return

    try {
      const payload = {
        title: form.title.trim(),
        description: form.description.trim() || null,
        priority: form.priority,
        status: form.status,
        startDate: form.startDate ? new Date(form.startDate).toISOString() : null,
        dueDate: form.dueDate ? new Date(form.dueDate).toISOString() : null,
        completedDate: form.status === 'Завершено' ? new Date().toISOString() : null,
        projectId: Number(form.projectId),
        assignedEmployeeId: form.assignedEmployeeId ? Number(form.assignedEmployeeId) : null,
      }

      if (editing) {
        await apiFetch(`/api/tasks/${editing.id}`, {
          method: 'PUT',
          body: JSON.stringify(payload),
        })
      } else {
        await apiFetch('/api/tasks', {
          method: 'POST',
          body: JSON.stringify(payload),
        })
      }

      closeDrawer()
      await loadTasks()
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Помилка')
    }
  }

  async function removeTask(item: ProjectTask) {
    if (!window.confirm(`Видалити задачу "${item.title}"?`)) return
    try {
      await apiFetch(`/api/tasks/${item.id}`, { method: 'DELETE' })
      await loadTasks()
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Помилка')
    }
  }

  return (
    <div className="panel">
      <div className="section-head">
        <h1>Задачі</h1>
        <div className="actions">
          <Button type="button" variant="outline" onClick={() => void loadTasks()}>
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
              <TableHead>Задача</TableHead>
              <TableHead>Проєкт</TableHead>
              <TableHead>Пріоритет</TableHead>
              <TableHead>Статус</TableHead>
              <TableHead>Виконавець</TableHead>
              <TableHead>Дії</TableHead>
            </TableRow>
          </TableHeader>
          <TableBody>
            {items.map((t) => (
              <TableRow key={t.id}>
                <TableCell>{t.id}</TableCell>
                <TableCell>{t.title}</TableCell>
                <TableCell>{t.projectName}</TableCell>
                <TableCell>{t.priority}</TableCell>
                <TableCell>
                  <Badge variant="secondary">{t.status}</Badge>
                </TableCell>
                <TableCell>{t.assignedEmployeeName ?? '—'}</TableCell>
                <TableCell>
                  {canManage ? (
                    <div className="actions">
                      <Button type="button" variant="outline" onClick={() => openEdit(t)}>
                        Ред.
                      </Button>
                      <Button
                        type="button"
                        variant="destructive"
                        onClick={() => void removeTask(t)}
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
              value={form.title}
              onChange={(e) => setForm((p) => ({ ...p, title: e.target.value }))}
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
          <label className="field">
            Пріоритет
            <select
              value={form.priority}
              onChange={(e) => setForm((p) => ({ ...p, priority: e.target.value }))}
            >
              <option value="Низький">Низький</option>
              <option value="Середній">Середній</option>
              <option value="Високий">Високий</option>
              <option value="Критичний">Критичний</option>
            </select>
          </label>
          <label className="field">
            Статус
            <select
              value={form.status}
              onChange={(e) => setForm((p) => ({ ...p, status: e.target.value }))}
            >
              <option value="Новий">Новий</option>
              <option value="В процесі">В процесі</option>
              <option value="Завершено">Завершено</option>
              <option value="Скасовано">Скасовано</option>
            </select>
          </label>
          <label className="field">
            Проєкт
            <select
              value={form.projectId}
              onChange={(e) => setForm((p) => ({ ...p, projectId: e.target.value }))}
              required
            >
              <option value="">Оберіть проєкт</option>
              {projects.map((p) => (
                <option key={p.id} value={p.id}>{p.name}</option>
              ))}
            </select>
          </label>
          <label className="field">
            Виконавець
            <select
              value={form.assignedEmployeeId}
              onChange={(e) =>
                setForm((p) => ({ ...p, assignedEmployeeId: e.target.value }))
              }
            >
              <option value="">Не призначено</option>
              {employees.map((e) => (
                <option key={e.id} value={e.id}>
                  {e.firstName} {e.lastName}
                </option>
              ))}
            </select>
          </label>
          <label className="field">
            Початок
            <Input
              type="date"
              value={form.startDate}
              onChange={(e) => setForm((p) => ({ ...p, startDate: e.target.value }))}
            />
          </label>
          <label className="field">
            Дедлайн
            <Input
              type="date"
              value={form.dueDate}
              onChange={(e) => setForm((p) => ({ ...p, dueDate: e.target.value }))}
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
