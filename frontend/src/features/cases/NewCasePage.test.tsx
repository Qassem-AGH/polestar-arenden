import { render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { MemoryRouter } from 'react-router'
import { afterEach, describe, expect, it, vi } from 'vitest'
import { NewCasePage } from './NewCasePage'

async function fillInForm() {
  await userEvent.type(screen.getByLabelText(/chassinummer/i), 'ABC')
  await userEvent.type(screen.getByLabelText(/mätarställning/i), '45000')
  await userEvent.type(screen.getByLabelText(/uppskattad kostnad/i), '14500')
  await userEvent.type(screen.getByLabelText(/felbeskrivning/i), 'Räckvidden har sjunkit kraftigt.')
}

// Läser vad webbappen skickade till API:t i första anropet.
function sentBody(fetchMock: { mock: { calls: unknown[][] } }) {
  const options = fetchMock.mock.calls[0][1] as { body: string }
  return JSON.parse(options.body) as { submit: boolean; mileage: number | null; vin: string }
}

describe('NewCasePage', () => {
  afterEach(() => {
    vi.unstubAllGlobals()
  })

  it('shows the field error from the API under the field', async () => {
    const fetchMock = vi.fn().mockResolvedValue(
      new Response(
        JSON.stringify({
          title: 'One or more validation errors occurred.',
          errors: { Vin: ['Chassinumret ska ha 17 tecken: bokstäver (utom I, O och Q) och siffror.'] },
        }),
        { status: 400 },
      ),
    )
    vi.stubGlobal('fetch', fetchMock)
    render(
      <MemoryRouter>
        <NewCasePage />
      </MemoryRouter>,
    )

    await fillInForm()
    await userEvent.click(screen.getByRole('button', { name: 'Skicka in' }))

    expect(await screen.findByText(/ska ha 17 tecken/)).toBeInTheDocument()
    expect(screen.getByRole('alert')).toHaveTextContent('Ett eller flera fält är fel.')
    expect(sentBody(fetchMock)).toMatchObject({ vin: 'ABC', mileage: 45000, submit: true })
  })

  it('sends submit false when the case is saved as a draft', async () => {
    const fetchMock = vi.fn().mockResolvedValue(new Response(JSON.stringify({ id: 1010 }), { status: 201 }))
    vi.stubGlobal('fetch', fetchMock)
    render(
      <MemoryRouter>
        <NewCasePage />
      </MemoryRouter>,
    )

    await fillInForm()
    await userEvent.click(screen.getByRole('button', { name: 'Spara utkast' }))

    expect(sentBody(fetchMock).submit).toBe(false)
  })

  it('saves a draft even when required fields are empty', async () => {
    const fetchMock = vi.fn().mockResolvedValue(new Response(JSON.stringify({ id: 1011 }), { status: 201 }))
    vi.stubGlobal('fetch', fetchMock)
    render(
      <MemoryRouter>
        <NewCasePage />
      </MemoryRouter>,
    )

    await userEvent.click(screen.getByRole('button', { name: 'Spara utkast' }))

    expect(sentBody(fetchMock)).toMatchObject({ vin: '', mileage: null, submit: false })
  })
})
