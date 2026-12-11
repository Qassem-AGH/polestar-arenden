import type { CaseStatus, CaseType, DecisionOutcome, Role } from '../api/types'

// Värdena kommer på engelska från API:t och visas på svenska i webbappen.

export const statusLabels: Record<CaseStatus, string> = {
  Draft: 'Utkast',
  Submitted: 'Inskickat',
  NeedsInfo: 'Behöver mer information',
  AwaitingTeamLeader: 'Väntar på teamledare',
  Decided: 'Beslutat',
}

export const roleLabels: Record<Role, string> = {
  WorkshopAdvisor: 'Verkstadsrådgivare',
  Handler: 'Handläggare',
  TeamLeader: 'Teamledare',
}

export const typeLabels: Record<CaseType, string> = {
  Warranty: 'Garanti',
  Goodwill: 'Goodwill',
}

export const outcomeLabels: Record<DecisionOutcome, string> = {
  Approved: 'Godkänt',
  PartiallyApproved: 'Delvis godkänt',
  Rejected: 'Avslaget',
}

// Tider som läses från databasen saknar ibland "Z" fast de är i UTC.
// Utan "Z" tror webbläsaren att tiden är lokal, och då blir den en timme fel i Sverige.
export function asUtc(value: string): string {
  return /(Z|[+-]\d\d:\d\d)$/.test(value) ? value : `${value}Z`
}

export function formatDate(value: string): string {
  return new Date(asUtc(value)).toLocaleString('sv-SE', {
    day: 'numeric',
    month: 'short',
    hour: '2-digit',
    minute: '2-digit',
  })
}

export function formatDay(value: string): string {
  return new Date(asUtc(value)).toLocaleDateString('sv-SE', { day: 'numeric', month: 'short' })
}

// Ett utkast kan sakna belopp och mätarställning (US-1.3). Då visas ett streck.
export function formatAmount(amount: number | null): string {
  return amount === null ? '–' : `${amount.toLocaleString('sv-SE')} kr`
}

export function formatDays(days: number): string {
  return `${days.toLocaleString('sv-SE', { maximumFractionDigits: 1 })} ${days === 1 ? 'dag' : 'dagar'}`
}

export function formatKm(kilometers: number | null): string {
  return kilometers === null ? '–' : `${kilometers.toLocaleString('sv-SE')} km`
}

// Historiken sparar beslutet på engelska, till exempel "Approved, 32000 kr". Visa det på svenska.
export function translateNote(note: string): string {
  for (const [value, label] of Object.entries(outcomeLabels)) {
    if (note.startsWith(`${value},`)) {
      return label + note.slice(value.length)
    }
  }
  return note
}
