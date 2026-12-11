import { describe, expect, it } from 'vitest'
import { asUtc, formatAmount, formatDays, formatKm, statusLabels, translateNote } from './labels'

describe('labels', () => {
  it('shows the status in Swedish', () => {
    expect(statusLabels.AwaitingTeamLeader).toBe('Väntar på teamledare')
  })

  it('formats amounts with a space between thousands and "kr"', () => {
    expect(formatAmount(32000)).toMatch(/^32\s000 kr$/)
  })

  it('shows a dash when a draft has no amount or mileage', () => {
    expect(formatAmount(null)).toBe('–')
    expect(formatKm(null)).toBe('–')
  })

  it('adds Z to a time without time zone', () => {
    expect(asUtc('2026-12-09T19:05:40.278')).toBe('2026-12-09T19:05:40.278Z')
  })

  it('keeps a time that already has Z', () => {
    expect(asUtc('2026-12-09T19:05:49Z')).toBe('2026-12-09T19:05:49Z')
  })

  it('translates the decision in the history to Swedish', () => {
    expect(translateNote('PartiallyApproved, 25000 kr')).toBe('Delvis godkänt, 25000 kr')
    expect(translateNote('Approved, 32000 kr')).toBe('Godkänt, 32000 kr')
  })

  it('keeps a comment that is not a decision', () => {
    expect(translateNote('Kontrollera att felet inte beror på en olycka.')).toBe(
      'Kontrollera att felet inte beror på en olycka.',
    )
  })

  it('formats working days with a Swedish decimal comma', () => {
    expect(formatDays(1.6)).toBe('1,6 dagar')
    expect(formatDays(1)).toBe('1 dag')
  })
})
