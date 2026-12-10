import { render, screen, waitFor } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { afterEach, describe, expect, it, vi } from 'vitest'
import type { Case } from '../../../api/types'
import { TeamLeaderReview } from './TeamLeaderReview'

const waiting: Case = {
  id: 1005,
  status: 'AwaitingTeamLeader',
  workshopName: 'Verkstad Göteborg',
  vin: 'ABCDE12345FGH6789',
  carModel: 'Polestar 3',
  mileage: 30000,
  faultType: 'Drivlina',
  faultDescription: 'Elmotorn låter och tappar kraft.',
  estimatedCost: 32000,
  proposedType: 'Warranty',
  carAtWorkshop: true,
  createdAt: '2026-12-09T19:05:40',
  submittedAt: '2026-12-09T19:05:40',
}

// Läser vad webbappen skickade till API:t i första anropet.
function sentBody(fetchMock: { mock: { calls: unknown[][] } }) {
  const options = fetchMock.mock.calls[0][1] as { body: string }
  return JSON.parse(options.body) as { action: string; comment: string | null }
}

describe('TeamLeaderReview', () => {
  afterEach(() => {
    vi.unstubAllGlobals()
  })

  it('approves without a comment', async () => {
    const fetchMock = vi
      .fn()
      .mockResolvedValue(new Response(JSON.stringify({ caseId: 1005 }), { status: 200 }))
    vi.stubGlobal('fetch', fetchMock)
    const onReviewed = vi.fn()
    render(<TeamLeaderReview theCase={waiting} onReviewed={onReviewed} />)

    await userEvent.click(screen.getByRole('button', { name: 'Godkänn' }))

    expect(sentBody(fetchMock)).toEqual({ action: 'Approve', comment: null })
    await waitFor(() => expect(onReviewed).toHaveBeenCalled())
  })

  it('shows the error from the API when the comment is missing', async () => {
    const fetchMock = vi.fn().mockResolvedValue(
      new Response(
        JSON.stringify({
          title: 'Ett eller flera fält är fel.',
          errors: { Comment: ['Skriv en kommentar när du skickar tillbaka beslutet.'] },
        }),
        { status: 400 },
      ),
    )
    vi.stubGlobal('fetch', fetchMock)
    render(<TeamLeaderReview theCase={waiting} onReviewed={() => {}} />)

    await userEvent.click(screen.getByRole('button', { name: 'Skicka tillbaka' }))

    expect(
      await screen.findByText('Skriv en kommentar när du skickar tillbaka beslutet.'),
    ).toBeInTheDocument()
    expect(sentBody(fetchMock).action).toBe('SendBack')
  })
})
