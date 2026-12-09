import { createContext, useContext } from 'react'
import type { Role, User } from '../../api/types'

export type AuthContextValue = {
  user: User | null
  login: (email: string, password: string) => Promise<User>
  logout: () => void
}

export const AuthContext = createContext<AuthContextValue | null>(null)

// Startsidan för varje roll efter inloggning.
export const startPaths: Record<Role, string> = {
  WorkshopAdvisor: '/cases',
  Handler: '/queue',
  TeamLeader: '/overview',
}

// Läser vem som är inloggad. Fungerar i alla komponenter inuti AuthProvider.
export function useAuth(): AuthContextValue {
  const context = useContext(AuthContext)
  if (!context) {
    throw new Error('useAuth måste användas inuti AuthProvider.')
  }
  return context
}
