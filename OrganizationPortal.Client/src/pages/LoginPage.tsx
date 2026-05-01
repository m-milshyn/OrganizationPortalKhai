import { useState } from 'react'
import type { FormEvent } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { Button } from '../components/ui/button'
import { Input } from '../components/ui/input'
import { useAuth } from '../context/AuthContext'

export function LoginPage() {
  const { login } = useAuth()
  const navigate = useNavigate()
  const [username, setUsername] = useState('admin')
  const [password, setPassword] = useState('Admin123!')
  const [error, setError] = useState<string | null>(null)

  async function onSubmit(e: FormEvent) {
    e.preventDefault()
    setError(null)
    try {
      await login(username, password)
      navigate('/')
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Помилка')
    }
  }

  return (
    <div className="auth-layout">
      <div className="panel auth-card">
        <h1>Вхід</h1>
        <p className="muted">
          Тестові обліковки: <code>admin / Admin123!</code>, <code>manager / Manager123!</code>,{' '}
          <code>employee / Employee123!</code>
        </p>
        <form onSubmit={onSubmit} className="form">
          <label className="field">
            Логін
            <Input
              value={username}
              onChange={(e) => setUsername(e.target.value)}
              autoComplete="username"
            />
          </label>
          <label className="field">
            Пароль
            <Input
              type="password"
              value={password}
              onChange={(e) => setPassword(e.target.value)}
              autoComplete="current-password"
            />
          </label>
          {error && <p className="error">{error}</p>}
          <Button type="submit" size="lg">Увійти</Button>
        </form>
        <p className="auth-footer">
          Немає акаунта? <Link to="/register">Реєстрація</Link>
        </p>
      </div>
    </div>
  )
}
