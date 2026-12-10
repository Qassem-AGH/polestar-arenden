import { apiFetch } from '../../../api/client'
import type { PendingApproval, Stats } from '../../../api/types'

// Beslutstider (US-3.1). Bara teamledaren får svar, andra roller får 403.
export function getStats(): Promise<Stats> {
  return apiFetch<Stats>('/api/stats')
}

// Beslut över 20 000 kr som väntar på teamledaren (US-3.2).
export function getPending(): Promise<PendingApproval[]> {
  return apiFetch<PendingApproval[]>('/api/teamleader/pending')
}
