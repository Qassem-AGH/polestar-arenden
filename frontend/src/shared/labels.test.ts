import { describe, expect, it } from 'vitest'
import { asUtc, formatAmount, statusLabels } from './labels'

describe('labels', () => {
  it('shows the status in Swedish', () => {
    expect(statusLabels.AwaitingTeamLeader).toBe('Väntar på teamledare')
  })

  it('formats amounts with a space between thousands and "kr"', () => {
    expect(formatAmount(32000)).toMatch(/^32\s000 kr$/)
  })

  it('adds Z to a time without time zone', () => {
    expect(asUtc('2026-12-09T19:05:40.278')).toBe('2026-12-09T19:05:40.278Z')
  })

  it('keeps a time that already has Z', () => {
    expect(asUtc('2026-12-09T19:05:49Z')).toBe('2026-12-09T19:05:49Z')
  })
})
