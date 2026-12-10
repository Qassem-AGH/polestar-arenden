import { render, screen } from '@testing-library/react'
import { describe, expect, it } from 'vitest'
import { StatCards } from './StatCards'

describe('StatCards', () => {
  it('shows "Inga beslut ännu" when no case has been decided', () => {
    render(
      <StatCards
        stats={{ decidedCount: 0, averageWorkingDays: null, withinTargetCount: 0, percentWithinTarget: null }}
        pendingCount={0}
      />,
    )

    expect(screen.getByText('Inga beslut ännu')).toBeInTheDocument()
  })

  it('shows the average decision time and the share within two working days', () => {
    render(
      <StatCards
        stats={{ decidedCount: 8, averageWorkingDays: 1.6, withinTargetCount: 7, percentWithinTarget: 88 }}
        pendingCount={2}
      />,
    )

    expect(screen.getByText('1,6 dagar')).toBeInTheDocument()
    expect(screen.getByText('88 %')).toBeInTheDocument()
    expect(screen.getByText('7 av 8 beslut')).toBeInTheDocument()
    expect(screen.getByText('2')).toBeInTheDocument()
  })
})
