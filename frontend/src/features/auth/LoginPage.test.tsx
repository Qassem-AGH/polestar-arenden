import { render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { MemoryRouter } from 'react-router'
import { afterEach, describe, expect, it, vi } from 'vitest'
import { AuthProvider } from './AuthProvider'
import { LoginPage } from './LoginPage'

function renderLoginPage() {
  render(
    <AuthProvider>
      <MemoryRouter>
        <LoginPage />
      </MemoryRouter>
    </AuthProvider>,
  )
}

describe('LoginPage', () => {
  afterEach(() => {
    vi.unstubAllGlobals()
    sessionStorage.clear()
  })

  it('shows the message from the API when the password is wrong', async () => {
    const fetchMock = vi
      .fn()
      .mockResolvedValue(
        new Response(JSON.stringify({ title: 'Fel e-post eller lösenord.' }), { status: 401 }),
      )
    vi.stubGlobal('fetch', fetchMock)
    renderLoginPage()

    await userEvent.type(screen.getByLabelText('E-post'), 'erik@goteborg.verkstad.test')
    await userEvent.type(screen.getByLabelText('Lösenord'), 'fel-lösenord')
    await userEvent.click(screen.getByRole('button', { name: 'Logga in' }))

    expect(await screen.findByRole('alert')).toHaveTextContent('Fel e-post eller lösenord.')
    expect(fetchMock).toHaveBeenCalledWith('/api/auth/login', expect.objectContaining({ method: 'POST' }))
  })

  it('fills in email and password when a test account is chosen', async () => {
    renderLoginPage()

    await userEvent.click(screen.getByRole('button', { name: 'Handläggare' }))

    expect(screen.getByLabelText('E-post')).toHaveValue('sara@arenden.test')
    expect(screen.getByLabelText('Lösenord')).toHaveValue('Test123!')
  })
})
