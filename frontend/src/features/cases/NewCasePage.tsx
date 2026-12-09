import { useRef, useState, type FormEvent } from 'react'
import { Link, useNavigate } from 'react-router'
import { ApiError, errorMessage } from '../../api/client'
import type { CaseType } from '../../api/types'
import { FieldError } from '../../components/FieldError'
import { createCase } from './api/casesApi'

const carModels = ['Polestar 2', 'Polestar 3', 'Polestar 4']
const faultTypes = ['Batteri', 'Laddning', 'Drivlina', 'Elektronik', 'Kaross', 'Övrigt']

type FormState = {
  vin: string
  carModel: string
  mileage: string
  faultType: string
  estimatedCost: string
  proposedType: CaseType
  faultDescription: string
  carAtWorkshop: boolean
}

const emptyForm: FormState = {
  vin: '',
  carModel: carModels[0],
  mileage: '',
  faultType: faultTypes[0],
  estimatedCost: '',
  proposedType: 'Warranty',
  faultDescription: '',
  carAtWorkshop: false,
}

// Vy 3: Nytt ärende (US-1.1). "Spara utkast" sparar med status Utkast och "Skicka in" med status Inskickat.
export function NewCasePage() {
  const navigate = useNavigate()
  const [form, setForm] = useState<FormState>(emptyForm)
  const [error, setError] = useState<string | null>(null)
  const [fieldErrors, setFieldErrors] = useState<Record<string, string[]>>({})
  const [busy, setBusy] = useState(false)

  // Vilken knapp som klickades: true = "Skicka in", false = "Spara utkast".
  const submitRef = useRef(true)

  function update<K extends keyof FormState>(field: K, value: FormState[K]) {
    setForm((current) => ({ ...current, [field]: value }))
  }

  // API:t skickar felen med fältets namn i C#, till exempel "Vin" eller "EstimatedCost".
  function errorFor(field: string): string | undefined {
    const key = Object.keys(fieldErrors).find((name) => name.toLowerCase() === field.toLowerCase())
    return key ? fieldErrors[key][0] : undefined
  }

  async function handleSubmit(event: FormEvent) {
    event.preventDefault()
    setBusy(true)
    setError(null)
    setFieldErrors({})

    try {
      const created = await createCase({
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
      navigate(`/cases/${created.id}`)
    } catch (err) {
      setError(errorMessage(err))
      if (err instanceof ApiError) {
        setFieldErrors(err.fieldErrors)
      }
      setBusy(false)
    }
  }

  return (
    <section>
      <Link to="/cases" className="back-link">
        ‹ Tillbaka till ärenden
      </Link>
      <h1>Nytt ärende</h1>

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
          <span className="muted">* obligatoriskt fält · Ett utkast syns bara för verkstaden</span>
          <div className="button-row">
            <button
              type="submit"
              className="button button-secondary"
              disabled={busy}
              onClick={() => {
                submitRef.current = false
              }}
            >
              Spara utkast
            </button>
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
    </section>
  )
}
