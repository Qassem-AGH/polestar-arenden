import { useRef, useState, type FormEvent } from 'react'
import { ApiError, errorMessage } from '../../../api/client'
import type { Case, CaseRequest, CaseType } from '../../../api/types'
import { FieldError } from '../../../components/FieldError'
import { firstError } from '../../../shared/fieldErrors'

const carModels = ['Polestar 2', 'Polestar 3', 'Polestar 4']
const faultTypes = ['Batteri', 'Laddning', 'Drivlina', 'Elektronik', 'Kaross', 'Övrigt']

// Fälten är text medan man skriver. De görs om till siffror när formuläret skickas.
export type CaseFormValues = {
  vin: string
  carModel: string
  mileage: string
  faultType: string
  estimatedCost: string
  proposedType: CaseType
  faultDescription: string
  carAtWorkshop: boolean
}

export const emptyCaseForm: CaseFormValues = {
  vin: '',
  carModel: carModels[0],
  mileage: '',
  faultType: faultTypes[0],
  estimatedCost: '',
  proposedType: 'Warranty',
  faultDescription: '',
  carAtWorkshop: false,
}

// Ett sparat ärende som startvärden när verkstaden ändrar eller kompletterar det.
export function caseToForm(theCase: Case): CaseFormValues {
  return {
    vin: theCase.vin,
    carModel: theCase.carModel,
    mileage: String(theCase.mileage),
    faultType: theCase.faultType,
    estimatedCost: String(theCase.estimatedCost),
    proposedType: theCase.proposedType,
    faultDescription: theCase.faultDescription,
    carAtWorkshop: theCase.carAtWorkshop,
  }
}

type CaseFormProps = {
  initial: CaseFormValues
  // Texten på knappen som sparar utan att skicka in, till exempel "Spara utkast". Utan den visas bara "Skicka in".
  saveLabel?: string
  // Kort text i formulärets fot, till exempel att ett utkast bara syns för verkstaden.
  note: string
  // Sparar i API:t. Ett fel från API:t visas i formuläret.
  onSave: (request: CaseRequest) => Promise<void>
}

// Formuläret för ett ärende. Används av Nytt ärende (US-1.1) och Ändra ärende (US-1.3, US-1.4).
export function CaseForm({ initial, saveLabel, note, onSave }: CaseFormProps) {
  const [form, setForm] = useState<CaseFormValues>(initial)
  const [error, setError] = useState<string | null>(null)
  const [fieldErrors, setFieldErrors] = useState<Record<string, string[]>>({})
  const [busy, setBusy] = useState(false)

  // Vilken knapp som klickades: true = "Skicka in", false = spara utan att skicka in.
  const submitRef = useRef(true)

  function update<K extends keyof CaseFormValues>(field: K, value: CaseFormValues[K]) {
    setForm((current) => ({ ...current, [field]: value }))
  }

  function errorFor(field: string): string | undefined {
    return firstError(fieldErrors, field)
  }

  async function handleSubmit(event: FormEvent) {
    event.preventDefault()
    setBusy(true)
    setError(null)
    setFieldErrors({})

    try {
      await onSave({
        vin: form.vin.trim(),
        carModel: form.carModel,
        mileage: form.mileage === '' ? null : Number(form.mileage),
        faultType: form.faultType,
        faultDescription: form.faultDescription,
        estimatedCost: form.estimatedCost === '' ? null : Number(form.estimatedCost),
        proposedType: form.proposedType,
        carAtWorkshop: form.carAtWorkshop,
        submit: submitRef.current,
      })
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
      {error && (
        <p role="alert" className="alert">
          {error}
        </p>
      )}

      <div className="form-grid">
        <div className="field">
          <label htmlFor="vin">Chassinummer *</label>
          <input
            id="vin"
            required
            maxLength={17}
            placeholder="17 tecken"
            value={form.vin}
            onChange={(event) => update('vin', event.target.value)}
          />
          <FieldError message={errorFor('Vin')} />
        </div>

        <div className="field">
          <label htmlFor="carModel">Bilmodell *</label>
          <select
            id="carModel"
            value={form.carModel}
            onChange={(event) => update('carModel', event.target.value)}
          >
            {carModels.map((model) => (
              <option key={model}>{model}</option>
            ))}
          </select>
          <FieldError message={errorFor('CarModel')} />
        </div>

        <div className="field">
          <label htmlFor="faultType">Feltyp *</label>
          <select
            id="faultType"
            value={form.faultType}
            onChange={(event) => update('faultType', event.target.value)}
          >
            {faultTypes.map((type) => (
              <option key={type}>{type}</option>
            ))}
          </select>
          <FieldError message={errorFor('FaultType')} />
        </div>

        <div className="field">
          <label htmlFor="mileage">Mätarställning (km) *</label>
          <input
            id="mileage"
            type="number"
            required
            min={0}
            placeholder="t.ex. 45000"
            value={form.mileage}
            onChange={(event) => update('mileage', event.target.value)}
          />
          <FieldError message={errorFor('Mileage')} />
        </div>

        <div className="field">
          <label htmlFor="estimatedCost">Uppskattad kostnad (kr) *</label>
          <input
            id="estimatedCost"
            type="number"
            required
            min={1}
            step="any"
            placeholder="t.ex. 14500"
            value={form.estimatedCost}
            onChange={(event) => update('estimatedCost', event.target.value)}
          />
          <FieldError message={errorFor('EstimatedCost')} />
        </div>

        <fieldset className="field radio-group">
          <legend>Föreslagen typ *</legend>
          <div className="radio-row">
            <label>
              <input
                type="radio"
                name="proposedType"
                checked={form.proposedType === 'Warranty'}
                onChange={() => update('proposedType', 'Warranty')}
              />
              Garanti
            </label>
            <label>
              <input
                type="radio"
                name="proposedType"
                checked={form.proposedType === 'Goodwill'}
                onChange={() => update('proposedType', 'Goodwill')}
              />
              Goodwill
            </label>
          </div>
          <FieldError message={errorFor('ProposedType')} />
        </fieldset>

        <div className="field full">
          <label htmlFor="faultDescription">Felbeskrivning *</label>
          <textarea
            id="faultDescription"
            required
            maxLength={2000}
            placeholder="Beskriv felet och vad verkstaden har kontrollerat ..."
            value={form.faultDescription}
            onChange={(event) => update('faultDescription', event.target.value)}
          />
          <FieldError message={errorFor('FaultDescription')} />
        </div>

        <label className="checkbox full">
          <input
            type="checkbox"
            checked={form.carAtWorkshop}
            onChange={(event) => update('carAtWorkshop', event.target.checked)}
          />
          Bilen står kvar på verkstaden
        </label>
      </div>

      <div className="form-footer">
        <span className="muted">* obligatoriskt fält · {note}</span>
        <div className="button-row">
          {saveLabel && (
            <button
              type="submit"
              className="button button-secondary"
              disabled={busy}
              onClick={() => {
                submitRef.current = false
              }}
            >
              {saveLabel}
            </button>
          )}
          <button
            type="submit"
            className="button"
            disabled={busy}
            onClick={() => {
              submitRef.current = true
            }}
          >
            Skicka in
          </button>
        </div>
      </div>
    </form>
  )
}
