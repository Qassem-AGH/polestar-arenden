import { useState, type FormEvent } from 'react'
import { Navigate } from 'react-router'
import { ApiError } from '../../api/client'
import { startPaths, useAuth } from './authContext'

// Påhittade testkonton från DbSeeder. Samma lösenord för alla, och de står i README.
const testAccounts = [
  { label: 'Verkstadsrådgivare', email: 'erik@goteborg.verkstad.test' },
  { label: 'Handläggare', email: 'sara@arenden.test' },
  { label: 'Teamledare', email: 'johan@arenden.test' },
]
const testPassword = 'Test123!'

// Vy 1: Logga in (US-4.1)
export function LoginPage() {
  const { user, login } = useAuth()
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [error, setError] = useState<string | null>(null)
  const [busy, setBusy] = useState(false)

  // Redan inloggad: gå direkt till startsidan för rollen.
  if (user) {
    return <Navigate to={startPaths[user.role]} replace />
  }

  async function handleSubmit(event: FormEvent) {
    event.preventDefault()
    setError(null)
    setBusy(true)
    try {
      await login(email, password)
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'Kunde inte logga in. Körs API:t?')
      setBusy(false)
    }
  }

  function fillTestAccount(accountEmail: string) {
    setEmail(accountEmail)
    setPassword(testPassword)
  }

  return (
    <div className="login">
      <div className="card">
        <h1>Polestar ärenden</h1>
        <p className="subtitle">Logga in med e-post och lösenord.</p>
        <p className="muted">Skoluppgift med påhittad data. Webbappen har ingen koppling till Polestar.</p>

        {error && (
          <p role="alert" className="alert">
            {error}
          </p>
        )}

        <form onSubmit={handleSubmit}>
          <div className="field">
            <label htmlFor="email">E-post</label>
            <input
              id="email"
              type="email"
              autoComplete="username"
              required
              value={email}
              onChange={(event) => setEmail(event.target.value)}
            />
          </div>
          <div className="field">
            <label htmlFor="password">Lösenord</label>
            <input
              id="password"
              type="password"
              autoComplete="current-password"
              required
              value={password}
              onChange={(event) => setPassword(event.target.value)}
            />
          </div>
          <button type="submit" className="button button-full" disabled={busy}>
            {busy ? 'Loggar in...' : 'Logga in'}
          </button>
        </form>
      </div>

      <div className="card">
        <h2>Testa som</h2>
        <p className="muted">Påhittade testkonton. Knappen fyller i e-post och lösenord.</p>
        <div className="test-accounts">
          {testAccounts.map((account) => (
            <button
              key={account.email}
              type="button"
              className="button button-secondary"
              onClick={() => fillTestAccount(account.email)}
            >
              {account.label}
            </button>
          ))}
        </div>
      </div>
    </div>
  )
}
