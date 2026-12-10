import { useState } from 'react'
import { ApiError, errorMessage } from '../../../api/client'
import type { Case, TeamLeaderAction } from '../../../api/types'
import { FieldError } from '../../../components/FieldError'
import { firstError } from '../../../shared/fieldErrors'
import { reviewDecision } from '../api/casesApi'

type TeamLeaderReviewProps = {
  theCase: Case
  onReviewed: () => void
}

// Vy 8: Ärende – teamledare (US-3.2). Teamledaren godkänner eller skickar tillbaka handläggarens beslut.
export function TeamLeaderReview({ theCase, onReviewed }: TeamLeaderReviewProps) {
  const [comment, setComment] = useState('')
  const [error, setError] = useState<string | null>(null)
  const [fieldErrors, setFieldErrors] = useState<Record<string, string[]>>({})
  const [busy, setBusy] = useState(false)

  async function review(action: TeamLeaderAction) {
    setBusy(true)
    setError(null)
    setFieldErrors({})

    try {
      // API:t kontrollerar att det finns en kommentar när beslutet skickas tillbaka.
      await reviewDecision(theCase.id, { action, comment: comment.trim() === '' ? null : comment })
      onReviewed()
    } catch (err) {
      setError(errorMessage(err))
      if (err instanceof ApiError) {
        setFieldErrors(err.fieldErrors)
      }
      setBusy(false)
    }
  }

  return (
    <div className="card">
      <h2>Granska beslutet</h2>
      <p className="info">Beloppet är över 20 000 kr. Du kan godkänna eller skicka tillbaka.</p>
      <p className="muted">Du kan inte ändra handläggarens motivering.</p>

      {error && (
        <p role="alert" className="alert">
          {error}
        </p>
      )}

      <div className="field">
        <label htmlFor="comment">Kommentar till handläggaren (krävs om du skickar tillbaka)</label>
        <textarea
          id="comment"
          maxLength={2000}
          placeholder="Skriv varför beslutet ska göras om ..."
          value={comment}
          onChange={(event) => setComment(event.target.value)}
        />
        <FieldError message={firstError(fieldErrors, 'Comment')} />
      </div>

      <div className="actions">
        <button
          type="button"
          className="button button-secondary"
          disabled={busy}
          onClick={() => review('SendBack')}
        >
          Skicka tillbaka
        </button>
        <button type="button" className="button" disabled={busy} onClick={() => review('Approve')}>
          Godkänn
        </button>
      </div>
      <p className="muted">Godkänn ger status Beslutat. Skicka tillbaka ger status Inskickat.</p>
    </div>
  )
}
