import { useState } from 'react'
import type { FormEvent } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { Button } from '../components/ui/button'
import { Input } from '../components/ui/input'
import { useAuth } from '../context/AuthContext'

export function RegisterPage() {
  const { register } = useAuth()
  const navigate = useNavigate()
  const [username, setUsername] = useState('')
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [error, setError] = useState<string | null>(null)

  async function onSubmit(e: FormEvent) {
    e.preventDefault()
    setError(null)
    try {
      await register(username, email, password)
      navigate('/')
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Помилка')
    }
  }

  return (
    <div className="auth-layout">
      <div className="panel auth-card">
        <h1>Реєстрація</h1>
        <p className="muted">
          Нова роль — Employee; якщо email збігається з карткою співробітника, буде зв&apos;язок.
        </p>
        <form onSubmit={onSubmit} className="form">
          <label className="field">
            Логін
            <Input
              value={username}
              onChange={(e) => setUsername(e.target.value)}
              required
              minLength={2}
            />
          </label>
          <label className="field">
            Email
            <Input
              type="email"
              value={email}
              onChange={(e) => setEmail(e.target.value)}
              required
            />
          </label>
          <label className="field">
            Пароль
            <Input
              type="password"
              value={password}
              onChange={(e) => setPassword(e.target.value)}
              required
              minLength={6}
            />
          </label>
          {error && <p className="error">{error}</p>}
          <Button type="submit" size="lg">Створити акаунт</Button>
        </form>
        <p className="auth-footer">
          Вже є акаунт? <Link to="/login">Вхід</Link>
        </p>
      </div>
    </div>
  )
}
