import { render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { MemoryRouter, Route, Routes } from 'react-router'
import { afterEach, describe, expect, it, vi } from 'vitest'
import type { CaseDetails, CaseStatus } from '../../api/types'
import { EditCasePage } from './EditCasePage'

function detailsWithStatus(status: CaseStatus): CaseDetails {
  return {
    case: {
      id: 1003,
      status,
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
    },
    history: [
      {
        fromStatus: 'Submitted',
        toStatus: 'NeedsInfo',
        userName: 'Sara Lindberg',
        note: 'Skicka felkoden från batteritestet.',
        createdAt: '2026-12-10T10:00:00',
      },
    ],
    decisions: [],
  }
}

// GET ger ärendet. PUT svarar som API:t och skickar tillbaka det ändrade ärendet.
function mockApi(details: CaseDetails) {
  const fetchMock = vi.fn(async (_url: string, options?: { method?: string }) =>
    options?.method === 'PUT'
      ? new Response(JSON.stringify({ ...details.case, status: 'Submitted' }), { status: 200 })
      : new Response(JSON.stringify(details), { status: 200 }),
  )
  vi.stubGlobal('fetch', fetchMock)
  return fetchMock
}

function renderPage() {
  render(
    <MemoryRouter initialEntries={['/cases/1003/edit']}>
      <Routes>
        <Route path="/cases/:id/edit" element={<EditCasePage />} />
        <Route path="/cases/:id" element={<p>Ärendesidan</p>} />
      </Routes>
    </MemoryRouter>,
  )
}

describe('EditCasePage', () => {
  afterEach(() => {
    vi.unstubAllGlobals()
  })

  it('shows what is missing and sends the completed case', async () => {
    const fetchMock = mockApi(detailsWithStatus('NeedsInfo'))
    renderPage()

    expect(
      await screen.findByText('Sara Lindberg behöver mer information: Skicka felkoden från batteritestet.'),
    ).toBeInTheDocument()
    expect(screen.getByLabelText(/chassinummer/i)).toHaveValue('ABCDE12345FGH6789')
    expect(screen.queryByRole('button', { name: 'Spara utkast' })).not.toBeInTheDocument()

    await userEvent.type(screen.getByLabelText(/felbeskrivning/i), ' Felkod P0A80.')
    await userEvent.click(screen.getByRole('button', { name: 'Skicka in' }))

    expect(await screen.findByText('Ärendesidan')).toBeInTheDocument()
    const [url, options] = fetchMock.mock.calls[1] as [string, { method: string; body: string }]
    expect(url).toBe('/api/cases/1003')
    expect(options.method).toBe('PUT')
    expect(JSON.parse(options.body)).toMatchObject({
      faultDescription: 'Räckvidden har sjunkit kraftigt. Felkod P0A80.',
      submit: true,
    })
  })

  it('does not show the form for a submitted case', async () => {
    mockApi(detailsWithStatus('Submitted'))
    renderPage()

    expect(await screen.findByRole('alert')).toHaveTextContent('Ärendet är inskickat och kan inte ändras.')
    expect(screen.queryByRole('button', { name: 'Skicka in' })).not.toBeInTheDocument()
  })
})
