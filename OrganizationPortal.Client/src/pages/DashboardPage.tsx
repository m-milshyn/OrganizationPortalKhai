import { Link } from 'react-router-dom'
import { Button } from '../components/ui/button'
import { useAuth } from '../context/AuthContext'

export function DashboardPage() {
  const { user, loading } = useAuth()

  if (loading) return <p>Завантаження…</p>

  if (!user) {
    return (
      <div className="panel">
        <h1>Ласкаво просимо до Organization Portal</h1>
        <p>Увійдіть для доступу до даних організації.</p>
        <div className="actions">
          <Button asChild variant="outline">
            <Link to="/login">Вхід</Link>
          </Button>
          <Button asChild>
            <Link to="/register">Реєстрація</Link>
          </Button>
        </div>
      </div>
    )
  }

  return (
    <div className="panel">
      <h1>Робоча панель</h1>
      <p className="muted">
        Користувач: <strong>{user.username}</strong> · Роль: <strong>{user.role}</strong>
      </p>
      <div className="cards-grid">
        <Link className="dash-card" to="/departments">
          <h3>Відділи</h3>
          <p>Повний довідник відділів та бюджетів</p>
        </Link>
        <Link className="dash-card" to="/employees">
          <h3>Співробітники</h3>
          <p>Пошук, фільтрація та керування персоналом</p>
        </Link>
        <Link className="dash-card" to="/projects">
          <h3>Проєкти</h3>
          <p>Планування та контроль статусів проєктів</p>
        </Link>
        <Link className="dash-card" to="/tasks">
          <h3>Задачі</h3>
          <p>Призначення, пріоритети та виконання</p>
        </Link>
        {(user.role === 'Admin' || user.role === 'Manager') && (
          <Link className="dash-card" to="/report">
            <h3>Звіт</h3>
            <p>Аналітика навантаження по відділах</p>
          </Link>
        )}
      </div>
    </div>
  )
}
