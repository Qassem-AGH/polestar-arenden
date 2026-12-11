import { useState, type FormEvent } from 'react'
import { ApiError, errorMessage } from '../../../api/client'
import type { Case } from '../../../api/types'
import { FieldError } from '../../../components/FieldError'
import { firstError } from '../../../shared/fieldErrors'
import { requestInfo } from '../api/casesApi'

type RequestInfoFormProps = {
  theCase: Case
  onRequested: () => void
}

// US-2.3: handläggaren skriver vad som saknas. Ärendet går tillbaka till verkstaden.
export function RequestInfoForm({ theCase, onRequested }: RequestInfoFormProps) {
  const [message, setMessage] = useState('')
  const [error, setError] = useState<string | null>(null)
  const [fieldErrors, setFieldErrors] = useState<Record<string, string[]>>({})
  const [busy, setBusy] = useState(false)

  async function handleSubmit(event: FormEvent) {
    event.preventDefault()
    setBusy(true)
    setError(null)
    setFieldErrors({})

    try {
      // API:t kontrollerar att texten inte är tom.
      await requestInfo(theCase.id, { message })
      onRequested()
    } catch (err) {
      setError(errorMessage(err))
      if (err instanceof ApiError) {
        setFieldErrors(err.fieldErrors)
      }
      setBusy(false)
    }
  }

  return (
    <form className="card" onSubmit={handleSubmit}>
      <h2>Begär mer information</h2>
      <p className="muted">
        Ärendet går tillbaka till verkstaden. Tiden hos verkstaden räknas inte in i beslutstiden.
      </p>

      {error && (
        <p role="alert" className="alert">
          {error}
        </p>
      )}

      <div className="field">
        <label htmlFor="infoMessage">Vad saknas?</label>
        <textarea
          id="infoMessage"
          maxLength={2000}
          placeholder="t.ex. Skicka felkoden från batteritestet."
          value={message}
          onChange={(event) => setMessage(event.target.value)}
        />
        <FieldError message={firstError(fieldErrors, 'Message')} />
      </div>

      <div className="actions">
        <button type="submit" className="button button-secondary" disabled={busy}>
          Begär mer information
        </button>
      </div>
    </form>
  )
}
