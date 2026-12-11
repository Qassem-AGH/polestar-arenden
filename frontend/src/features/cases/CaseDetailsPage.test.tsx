import { render, screen } from '@testing-library/react'
import { MemoryRouter, Route, Routes } from 'react-router'
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest'
import { saveSession } from '../../api/client'
import type { CaseDetails, CaseStatus } from '../../api/types'
import { AuthProvider } from '../auth/AuthProvider'
import { CaseDetailsPage } from './CaseDetailsPage'

function detailsWithStatus(status: CaseStatus): CaseDetails {
  return {
    case: {
      id: 1002,
      status,
      workshopName: 'Verkstad Göteborg',
      vin: 'ABCDE12345FGH6789',
      carModel: 'Polestar 3',
      mileage: 38000,
      faultType: 'Laddning',
      faultDescription: 'Laddar inte med snabbladdare.',
      estimatedCost: 12000,
      proposedType: 'Warranty',
      carAtWorkshop: false,
      createdAt: '2026-12-01T09:12:00',
      submittedAt: '2026-12-01T09:12:00',
    },
    history: [
      {
        fromStatus: null,
        toStatus: 'Submitted',
        userName: 'Erik Andersson',
        note: null,
        createdAt: '2026-12-01T09:12:00',
      },
    ],
    decisions: [
      {
        id: 1,
        outcome: 'PartiallyApproved',
        type: 'Goodwill',
        approvedAmount: 8000,
        motivation: 'Felet täcks inte av garantin.',
        handlerName: 'Sara Lindberg',
        decidedAt: '2026-12-03T08:05:00',
      },
    ],
  }
}

function renderPage(details: CaseDetails) {
  // Ett nytt Response för varje anrop, eftersom ett svar bara kan läsas en gång.
  vi.stubGlobal(
    'fetch',
    vi.fn(async () => new Response(JSON.stringify(details), { status: 200 })),
  )
  render(
    <AuthProvider>
      <MemoryRouter initialEntries={['/cases/1002']}>
        <Routes>
          <Route path="/cases/:id" element={<CaseDetailsPage />} />
        </Routes>
      </MemoryRouter>
    </AuthProvider>,
  )
}

describe('CaseDetailsPage', () => {
  beforeEach(() => {
    // Inloggad som verkstadsrådgivare (påhittat konto).
    saveSession({
      token: 'test-token',
      expiresAt: '2099-01-01T00:00:00Z',
      user: {
        id: 1,
        name: 'Erik Andersson',
        email: 'erik@goteborg.verkstad.test',
        role: 'WorkshopAdvisor',
        workshopId: 1,
      },
    })
  })

  afterEach(() => {
    vi.unstubAllGlobals()
    sessionStorage.clear()
  })

  it('shows the decision when the case is decided', async () => {
    renderPage(detailsWithStatus('Decided'))

    expect(await screen.findByText(/Delvis godkänt · Goodwill · Polestar betalar/)).toBeInTheDocument()
    expect(screen.getByText('Motivering: Felet täcks inte av garantin.')).toBeInTheDocument()
  })

  it('hides a decision from the workshop while it waits for the team leader', async () => {
    renderPage(detailsWithStatus('AwaitingTeamLeader'))

    expect(await screen.findByText('Inget beslut än.')).toBeInTheDocument()
    expect(screen.queryByText(/Polestar betalar/)).not.toBeInTheDocument()
  })

  it('shows the decision form to the handler when the case is submitted', async () => {
    saveSession({
      token: 'test-token',
      expiresAt: '2099-01-01T00:00:00Z',
      user: { id: 3, name: 'Sara Lindberg', email: 'sara@arenden.test', role: 'Handler', workshopId: null },
    })
    renderPage({ ...detailsWithStatus('Submitted'), decisions: [] })

    expect(await screen.findByRole('button', { name: 'Spara beslut' })).toBeInTheDocument()
    expect(screen.getByRole('button', { name: 'Begär mer information' })).toBeInTheDocument()
    expect(screen.getByRole('link', { name: /tillbaka till kön/i })).toBeInTheDocument()
  })

  it('shows the workshop what the handler needs and a link to complete the case', async () => {
    const details = detailsWithStatus('NeedsInfo')
    renderPage({
      ...details,
      decisions: [],
      history: [
        ...details.history,
        {
          fromStatus: 'Submitted',
          toStatus: 'NeedsInfo',
          userName: 'Sara Lindberg',
          note: 'Skicka felkoden från batteritestet.',
          createdAt: '2026-12-02T10:00:00',
        },
      ],
    })

    expect(await screen.findByText('Handläggaren behöver mer information')).toBeInTheDocument()
    expect(screen.getByText('Skicka felkoden från batteritestet.')).toBeInTheDocument()
    expect(screen.getByRole('link', { name: 'Komplettera ärendet' })).toHaveAttribute(
      'href',
      '/cases/1002/edit',
    )
  })

  it('lets the team leader approve or send back a decision over 20 000 kr', async () => {
    saveSession({
      token: 'test-token',
      expiresAt: '2099-01-01T00:00:00Z',
      user: {
        id: 4,
        name: 'Johan Karlsson',
        email: 'johan@arenden.test',
        role: 'TeamLeader',
        workshopId: null,
      },
    })
    renderPage(detailsWithStatus('AwaitingTeamLeader'))

    expect(await screen.findByText('Handläggarens beslut')).toBeInTheDocument()
    expect(screen.getByRole('button', { name: 'Godkänn' })).toBeInTheDocument()
    expect(screen.getByRole('button', { name: 'Skicka tillbaka' })).toBeInTheDocument()
  })
})
