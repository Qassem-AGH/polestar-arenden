import { render, screen } from '@testing-library/react'
import { MemoryRouter } from 'react-router'
import { describe, expect, it } from 'vitest'
import type { Case } from '../../../api/types'
import { CaseTable } from './CaseTable'

const draft: Case = {
  id: 1008,
  status: 'Draft',
  workshopName: 'Verkstad Göteborg',
  vin: 'ABCDE12345FGH6789',
  carModel: 'Polestar 2',
  mileage: 45000,
  faultType: 'Batteri',
  faultDescription: 'Räckvidden har sjunkit.',
  estimatedCost: 14500,
  proposedType: 'Warranty',
  carAtWorkshop: false,
  createdAt: '2026-12-06T09:00:00',
  submittedAt: null,
}

describe('CaseTable', () => {
  it('shows a friendly message when there are no cases', () => {
    render(
      <MemoryRouter>
        <CaseTable cases={[]} />
      </MemoryRouter>,
    )

    expect(screen.getByText(/inga ärenden än/i)).toBeInTheDocument()
  })

  it('shows one row per case with the status in Swedish', () => {
    const decided: Case = { ...draft, id: 1002, status: 'Decided', carModel: 'Polestar 3' }

    render(
      <MemoryRouter>
        <CaseTable cases={[draft, decided]} />
      </MemoryRouter>,
    )

    // En rubrikrad och två ärenden.
    expect(screen.getAllByRole('row')).toHaveLength(3)
    expect(screen.getByText('Utkast')).toBeInTheDocument()
    expect(screen.getByText('Beslutat')).toBeInTheDocument()
    expect(screen.getByRole('link', { name: '1002' })).toHaveAttribute('href', '/cases/1002')
  })
})
