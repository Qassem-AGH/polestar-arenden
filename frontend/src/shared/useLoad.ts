import { useEffect, useState } from 'react'
import { errorMessage } from '../api/client'

export type LoadState<T> =
  { status: 'loading' } | { status: 'error'; message: string } | { status: 'ready'; data: T }

// Hämtar data från API:t och håller reda på tre lägen: laddar, fel och klar.
// key talar om när datan ska hämtas igen, till exempel när ärendenumret ändras. reload() hämtar igen direkt.
export function useLoad<T>(load: () => Promise<T>, key: string): { state: LoadState<T>; reload: () => void } {
  const [state, setState] = useState<LoadState<T>>({ status: 'loading' })
  const [version, setVersion] = useState(0)

  useEffect(() => {
    let cancelled = false

    load()
      .then((data) => {
        if (!cancelled) {
          setState({ status: 'ready', data })
        }
      })
      .catch((error: unknown) => {
        if (!cancelled) {
          setState({ status: 'error', message: errorMessage(error) })
        }
      })

    // Om sidan byts innan svaret kommer ska det gamla svaret inte visas.
    return () => {
      cancelled = true
    }
  }, [key, version])

  return { state, reload: () => setVersion((current) => current + 1) }
}
