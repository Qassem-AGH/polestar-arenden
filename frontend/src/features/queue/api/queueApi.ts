import { apiFetch } from '../../../api/client'
import type { Case } from '../../../api/types'

// Kön för handläggaren. API:t sorterar: bilen står kvar först, sedan äldst först (US-2.1).
export function getQueue(): Promise<Case[]> {
  return apiFetch<Case[]>('/api/queue')
}
