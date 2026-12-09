import { Link, Outlet } from 'react-router'
import { useAuth } from '../features/auth/authContext'
import { roleLabels } from '../shared/labels'

// Sidhuvudet som syns på alla sidor efter inloggning.
export function Layout() {
  const { user, logout } = useAuth()

  return (
    <>
      <header className="topbar">
        <Link to="/" className="brand">
          Polestar ärenden
        </Link>
        {user && (
          <div className="topbar-user">
            <span>
              Inloggad som {user.name} · {roleLabels[user.role]}
            </span>
            <button type="button" className="button" onClick={logout}>
              Logga ut
            </button>
          </div>
        )}
      </header>
      <main className="page">
        <Outlet />
      </main>
    </>
  )
}
