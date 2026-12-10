import { render, screen, waitFor } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { afterEach, describe, expect, it, vi } from 'vitest'
import type { Case } from '../../../api/types'
import { DecisionForm } from './DecisionForm'

function submittedCase(estimatedCost: number): Case {
  return {
    id: 1001,
    status: 'Submitted',
    workshopName: 'Verkstad Göteborg',
    vin: 'ABCDE12345FGH6789',
    carModel: 'Polestar 2',
    mileage: 45000,
    faultType: 'Batteri',
    faultDescription: 'Räckvidden har sjunkit.',
    estimatedCost,
    proposedType: 'Warranty',
    carAtWorkshop: false,
    createdAt: '2026-12-01T09:00:00',
    submittedAt: '2026-12-01T09:00:00',
  }
}

describe('DecisionForm', () => {
  afterEach(() => {
    vi.unstubAllGlobals()
  })

  it('tells the handler when the amount goes to the team leader', () => {
    render(<DecisionForm theCase={submittedCase(32000)} onDecided={() => {}} />)

    expect(screen.getByText(/skickas till teamledaren/)).toBeInTheDocument()
  })

  it('does not show the team leader text for a small amount', () => {
    render(<DecisionForm theCase={submittedCase(14500)} onDecided={() => {}} />)

    expect(screen.queryByText(/skickas till teamledaren/)).not.toBeInTheDocument()
  })

  it('sends the amount for a partial approval and tells the page when it is saved', async () => {
    const fetchMock = vi
      .fn()
      .mockResolvedValue(new Response(JSON.stringify({ caseId: 1001 }), { status: 200 }))
    vi.stubGlobal('fetch', fetchMock)
    const onDecided = vi.fn()
    render(<DecisionForm theCase={submittedCase(14500)} onDecided={onDecided} />)

    await userEvent.click(screen.getByLabelText('Delvis godkänt'))
    await userEvent.type(screen.getByLabelText('Polestar betalar (kr)'), '8000')
    await userEvent.type(screen.getByLabelText(/motivering/i), 'Batteriet är delvis slitet.')
    await userEvent.click(screen.getByRole('button', { name: 'Spara beslut' }))

    const options = fetchMock.mock.calls[0][1] as { body: string }
    expect(JSON.parse(options.body)).toMatchObject({
      outcome: 'PartiallyApproved',
      type: 'Warranty',
      approvedAmount: 8000,
    })
    await waitFor(() => expect(onDecided).toHaveBeenCalled())
  })
})
