import { render, screen } from '@testing-library/react'
import { MemoryRouter } from 'react-router'
import { describe, expect, it } from 'vitest'
import { PendingTable } from './PendingTable'

describe('PendingTable', () => {
  it('shows the handler’s suggestion and a link to the case', () => {
    render(
      <MemoryRouter>
        <PendingTable
          items={[
            {
              caseId: 1005,
              workshopName: 'Verkstad Göteborg',
              carModel: 'Polestar 3',
              outcome: 'Approved',
              type: 'Warranty',
              approvedAmount: 32000,
              handlerName: 'Sara Lindberg',
              decidedAt: '2026-12-09T19:05:49',
            },
          ]}
        />
      </MemoryRouter>,
    )

    expect(screen.getByText('Godkänt – Sara Lindberg')).toBeInTheDocument()
    expect(screen.getByRole('link', { name: 'Granska' })).toHaveAttribute('href', '/cases/1005')
  })
})
