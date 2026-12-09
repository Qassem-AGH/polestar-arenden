import type { LoginResponse } from './types'

const storageKey = 'polestar-arenden-session'

type ProblemDetails = {
  title?: string
  errors?: Record<string, string[]>
}

type RequestOptions = {
  method?: 'GET' | 'POST' | 'PUT' | 'DELETE'
  body?: unknown
}

// Ett fel från API:t. message är texten som visas för användaren.
// fieldErrors innehåller felen per fält vid 400, till exempel { Vin: ['Chassinummer krävs.'] }.
export class ApiError extends Error {
  readonly status: number
  readonly fieldErrors: Record<string, string[]>

  constructor(status: number, message: string, fieldErrors: Record<string, string[]> = {}) {
    super(message)
    this.status = status
    this.fieldErrors = fieldErrors
  }
}

// Token och användare sparas i sessionStorage, så att de försvinner när fliken stängs.
export function loadSession(): LoginResponse | null {
  const saved = sessionStorage.getItem(storageKey)
  if (!saved) {
    return null
  }

  const session = JSON.parse(saved) as LoginResponse
  if (new Date(session.expiresAt) <= new Date()) {
    sessionStorage.removeItem(storageKey)
    return null
  }

  return session
}

export function saveSession(session: LoginResponse | null): void {
  if (session) {
    sessionStorage.setItem(storageKey, JSON.stringify(session))
  } else {
    sessionStorage.removeItem(storageKey)
  }
}

let handleUnauthorized: () => void = () => {}

// AuthProvider registrerar vad som ska hända när token har gått ut.
export function onUnauthorized(handler: () => void): void {
  handleUnauthorized = handler
}

// Alla anrop till API:t går härifrån. Adressen är relativ (/api/...).
// I utveckling skickar Vite vidare anropet till API:t (se vite.config.ts).
export async function apiFetch<T>(path: string, options: RequestOptions = {}): Promise<T> {
  const session = loadSession()

  const headers: Record<string, string> = {}
  if (options.body !== undefined) {
    headers['Content-Type'] = 'application/json'
  }
  if (session) {
    headers.Authorization = `Bearer ${session.token}`
  }

  const response = await fetch(path, {
    method: options.method ?? 'GET',
    headers,
    body: options.body === undefined ? undefined : JSON.stringify(options.body),
  })

  if (!response.ok) {
    // 401 med en sparad token betyder att den har gått ut. Då loggas användaren ut.
    if (response.status === 401 && session) {
      handleUnauthorized()
    }

    const problem = (await response.json().catch(() => ({}))) as ProblemDetails
    const message =
      response.status === 400 && problem.errors
        ? 'Ett eller flera fält är fel.'
        : (problem.title ?? defaultMessage(response.status))

    throw new ApiError(response.status, message, problem.errors ?? {})
  }

  if (response.status === 204) {
    return undefined as T
  }

  return (await response.json()) as T
}

// Texten som visas när ett anrop misslyckas.
export function errorMessage(error: unknown): string {
  return error instanceof ApiError ? error.message : 'Kunde inte nå API:t. Körs det?'
}

function defaultMessage(status: number): string {
  if (status === 403) {
    return 'Du har inte behörighet att göra det här.'
  }
  if (status === 404) {
    return 'Det du söker finns inte.'
  }
  return 'Något gick fel. Försök igen.'
}
