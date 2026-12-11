import { render, screen, waitFor } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { afterEach, describe, expect, it, vi } from 'vitest'
import type { Case } from '../../../api/types'
import { RequestInfoForm } from './RequestInfoForm'

const submitted: Case = {
  id: 1003,
  status: 'Submitted',
  workshopName: 'Verkstad Göteborg',
  vin: 'ABCDE12345FGH6789',
  carModel: 'Polestar 2',
  mileage: 45000,
  faultType: 'Batteri',
  faultDescription: 'Räckvidden har sjunkit kraftigt.',
  estimatedCost: 14500,
  proposedType: 'Warranty',
  carAtWorkshop: false,
  createdAt: '2026-12-10T08:00:00',
  submittedAt: '2026-12-10T08:00:00',
}

describe('RequestInfoForm', () => {
  afterEach(() => {
    vi.unstubAllGlobals()
  })

  it('sends what is missing to the API', async () => {
    const fetchMock = vi
      .fn()
      .mockResolvedValue(new Response(JSON.stringify({ caseId: 1003, status: 'NeedsInfo' }), { status: 200 }))
    vi.stubGlobal('fetch', fetchMock)
    const onRequested = vi.fn()
    render(<RequestInfoForm theCase={submitted} onRequested={onRequested} />)

    await userEvent.type(screen.getByLabelText('Vad saknas?'), 'Skicka felkoden.')
    await userEvent.click(screen.getByRole('button', { name: 'Begär mer information' }))

    const [url, options] = fetchMock.mock.calls[0] as [string, { body: string }]
    expect(url).toBe('/api/cases/1003/request-info')
    expect(JSON.parse(options.body)).toEqual({ message: 'Skicka felkoden.' })
    await waitFor(() => expect(onRequested).toHaveBeenCalled())
  })

  it('shows the error from the API when the text is empty', async () => {
    const fetchMock = vi.fn().mockResolvedValue(
      new Response(
        JSON.stringify({
          title: 'One or more validation errors occurred.',
          errors: { Message: ['Skriv vad som saknas.'] },
        }),
        { status: 400 },
      ),
    )
    vi.stubGlobal('fetch', fetchMock)
    const onRequested = vi.fn()
    render(<RequestInfoForm theCase={submitted} onRequested={onRequested} />)

    await userEvent.click(screen.getByRole('button', { name: 'Begär mer information' }))

    expect(await screen.findByText('Skriv vad som saknas.')).toBeInTheDocument()
    expect(onRequested).not.toHaveBeenCalled()
  })
})
