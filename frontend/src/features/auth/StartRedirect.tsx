import { Navigate } from 'react-router'
import { startPaths, useAuth } from './authContext'

// Adressen "/" skickar vidare till startsidan för användarens roll.
export function StartRedirect() {
  const { user } = useAuth()
  return <Navigate to={user ? startPaths[user.role] : '/login'} replace />
}
