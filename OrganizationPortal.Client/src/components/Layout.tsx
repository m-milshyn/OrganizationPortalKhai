import { Link, Outlet, useNavigate } from 'react-router-dom'
import { Button } from './ui/button'
import { useAuth } from '../context/AuthContext'

export function Layout() {
  const { user, logout } = useAuth()
  const navigate = useNavigate()

  return (
    <div className="layout">
      <header className="topbar">
        <div className="brand">
          <span className="brand-badge">OP</span>
          <strong>
            <Link to="/">Organization Portal</Link>
          </strong>
        </div>
        <nav className="topnav">
          <Link className="navlink" to="/departments">Відділи</Link>
          <Link className="navlink" to="/employees">Співробітники</Link>
          <Link className="navlink" to="/projects">Проєкти</Link>
          <Link className="navlink" to="/tasks">Задачі</Link>
          {(user?.role === 'Admin' || user?.role === 'Manager') && (
            <Link className="navlink" to="/report">Звіт</Link>
          )}
          {!user && (
            <>
              <Button asChild variant="outline">
                <Link to="/login">Вхід</Link>
              </Button>
              <Button asChild>
                <Link to="/register">Реєстрація</Link>
              </Button>
            </>
          )}
          {user && (
            <>
              <span className="chip">
                {user.username} ({user.role})
              </span>
              <Button
                type="button"
                variant="outline"
                onClick={() => {
                  logout()
                  navigate('/login')
                }}
              >
                Вихід
              </Button>
            </>
          )}
        </nav>
      </header>
      <main className="main">
        <Outlet />
      </main>
    </div>
  )
}
