import { Navigate, Outlet } from 'react-router'
import type { Role } from '../../api/types'
import { useAuth } from './authContext'

type RequireRoleProps = {
  roles?: Role[]
}

// Visar vyn bara om användaren är inloggad och har rätt roll.
// Det här styr bara vad webbappen visar. Den riktiga kontrollen görs i API:t (401 och 403).
export function RequireRole({ roles }: RequireRoleProps) {
  const { user } = useAuth()

  if (!user) {
    return <Navigate to="/login" replace />
  }
  if (roles && !roles.includes(user.role)) {
    return <Navigate to="/" replace />
  }

  return <Outlet />
}
