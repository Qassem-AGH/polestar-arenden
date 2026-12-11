import { useState, type FormEvent } from 'react'
import { ApiError, errorMessage } from '../../../api/client'
import type { Case, CaseType, DecisionOutcome } from '../../../api/types'
import { FieldError } from '../../../components/FieldError'
import { firstError } from '../../../shared/fieldErrors'
import { formatAmount, outcomeLabels, typeLabels } from '../../../shared/labels'
import { decide } from '../api/casesApi'

// Samma gräns som TeamLeaderLimit i DecisionService.
const teamLeaderLimit = 20000

const types: CaseType[] = ['Warranty', 'Goodwill']
const outcomes: DecisionOutcome[] = ['Approved', 'PartiallyApproved', 'Rejected']

type DecisionFormProps = {
  theCase: Case
  onDecided: () => void
}

// Vy 6: Ärende – beslut (US-2.2). Handläggaren väljer typ och beslut och skriver en motivering.
export function DecisionForm({ theCase, onDecided }: DecisionFormProps) {
  const [type, setType] = useState<CaseType>(theCase.proposedType)
  const [outcome, setOutcome] = useState<DecisionOutcome>('Approved')
  const [amount, setAmount] = useState('')
  const [motivation, setMotivation] = useState('')
  const [error, setError] = useState<string | null>(null)
  const [fieldErrors, setFieldErrors] = useState<Record<string, string[]>>({})
  const [busy, setBusy] = useState(false)

  // Ett inskickat ärende har alltid en kostnad. Bara ett utkast kan sakna den.
  const estimatedCost = theCase.estimatedCost ?? 0

  // Samma regel som i API:t: godkänt = hela kostnaden, avslaget = 0, delvis = beloppet som skrivs in.
  const payout = outcome === 'Approved' ? estimatedCost : outcome === 'Rejected' ? 0 : Number(amount) || 0

  async function handleSubmit(event: FormEvent) {
    event.preventDefault()
    setBusy(true)
    setError(null)
    setFieldErrors({})

    try {
      await decide(theCase.id, {
        outcome,
        type,
        // Bara "Delvis godkänt" skickar ett belopp. API:t räknar ut det själv för de andra.
        approvedAmount: outcome === 'PartiallyApproved' && amount !== '' ? Number(amount) : null,
        motivation,
      })
      onDecided()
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
      <h2>Fatta beslut</h2>

      {error && (
        <p role="alert" className="alert">
          {error}
        </p>
      )}

      <fieldset className="field radio-group">
        <legend>Typ *</legend>
        <div className="radio-row">
          {types.map((value) => (
            <label key={value}>
              <input type="radio" name="type" checked={type === value} onChange={() => setType(value)} />
              {typeLabels[value]}
            </label>
          ))}
        </div>
      </fieldset>

      <fieldset className="field radio-group">
        <legend>Beslut *</legend>
        <div className="radio-row">
          {outcomes.map((value) => (
            <label key={value}>
              <input
                type="radio"
                name="outcome"
                checked={outcome === value}
                onChange={() => setOutcome(value)}
              />
              {outcomeLabels[value]}
            </label>
          ))}
        </div>
      </fieldset>

      <div className="field">
        <label htmlFor="approvedAmount">Polestar betalar (kr)</label>
        {outcome === 'PartiallyApproved' ? (
          <input
            id="approvedAmount"
            className="input-short"
            type="number"
            required
            min={1}
            max={estimatedCost}
            step="any"
            placeholder={`högst ${estimatedCost}`}
            value={amount}
            onChange={(event) => setAmount(event.target.value)}
          />
        ) : (
          <input id="approvedAmount" className="input-short" disabled value={formatAmount(payout)} />
        )}
        <FieldError message={firstError(fieldErrors, 'ApprovedAmount')} />
      </div>

      {payout > teamLeaderLimit && (
        <p className="info">Belopp över 20 000 kr skickas till teamledaren för godkännande.</p>
      )}

      <div className="field">
        <label htmlFor="motivation">Motivering * (verkstaden ser den)</label>
        <textarea
          id="motivation"
          required
          maxLength={2000}
          placeholder="Skriv varför du fattar beslutet ..."
          value={motivation}
          onChange={(event) => setMotivation(event.target.value)}
        />
        <FieldError message={firstError(fieldErrors, 'Motivation')} />
      </div>

      <div className="actions">
        <button type="submit" className="button" disabled={busy}>
          {busy ? 'Sparar...' : 'Spara beslut'}
        </button>
      </div>
    </form>
  )
}
