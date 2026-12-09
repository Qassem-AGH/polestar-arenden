import { useEffect, useState, type ReactNode } from 'react'
import { apiFetch, loadSession, onUnauthorized, saveSession } from '../../api/client'
import type { LoginResponse, User } from '../../api/types'
import { AuthContext } from './authContext'

type AuthProviderProps = {
  children: ReactNode
}

// Håller reda på vem som är inloggad, så att alla vyer kan läsa det med useAuth().
export function AuthProvider({ children }: AuthProviderProps) {
  const [user, setUser] = useState<User | null>(() => loadSession()?.user ?? null)

  useEffect(() => {
    // Svarar API:t 401 har token gått ut. Då loggas användaren ut och ser inloggningen igen.
    onUnauthorized(() => {
      saveSession(null)
      setUser(null)
    })
  }, [])

  async function login(email: string, password: string): Promise<User> {
    const session = await apiFetch<LoginResponse>('/api/auth/login', {
      method: 'POST',
      body: { email, password },
    })
    saveSession(session)
    setUser(session.user)
    return session.user
  }

  function logout() {
    saveSession(null)
    setUser(null)
  }

  return <AuthContext.Provider value={{ user, login, logout }}>{children}</AuthContext.Provider>
}
