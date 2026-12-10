import { render, screen } from '@testing-library/react'
import { MemoryRouter } from 'react-router'
import { describe, expect, it } from 'vitest'
import type { Case } from '../../../api/types'
import { QueueTable } from './QueueTable'

const waiting: Case = {
  id: 1001,
  status: 'Submitted',
  workshopName: 'Verkstad Göteborg',
  vin: 'ABCDE12345FGH6789',
  carModel: 'Polestar 2',
  mileage: 45000,
  faultType: 'Batteri',
  faultDescription: 'Räckvidden har sjunkit.',
  estimatedCost: 14500,
  proposedType: 'Warranty',
  carAtWorkshop: false,
  createdAt: '2026-12-01T09:00:00',
  submittedAt: '2026-12-01T09:00:00',
}

describe('QueueTable', () => {
  it('shows a message when the queue is empty', () => {
    render(
      <MemoryRouter>
        <QueueTable cases={[]} />
      </MemoryRouter>,
    )

    expect(screen.getByText(/kön är tom/i)).toBeInTheDocument()
  })

  it('marks only the cases where the car is still at the workshop', () => {
    const carAtWorkshop: Case = {
      ...waiting,
      id: 1007,
      carAtWorkshop: true,
      workshopName: 'Verkstad Mölndal',
    }

    render(
      <MemoryRouter>
        <QueueTable cases={[carAtWorkshop, waiting]} />
      </MemoryRouter>,
    )

    expect(screen.getAllByText('Bil kvar')).toHaveLength(1)
    expect(screen.getByText('Verkstad Mölndal')).toBeInTheDocument()
  })
})
