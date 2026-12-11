import { Link, useNavigate } from 'react-router'
import type { CaseRequest } from '../../api/types'
import { createCase } from './api/casesApi'
import { emptyCaseForm } from './caseFormValues'
import { CaseForm } from './components/CaseForm'

// Vy 3: Nytt ärende (US-1.1). "Spara utkast" sparar med status Utkast och "Skicka in" med status Inskickat.
export function NewCasePage() {
  const navigate = useNavigate()

  async function save(request: CaseRequest) {
    const created = await createCase(request)
    navigate(`/cases/${created.id}`)
  }

  return (
    <section>
      <Link to="/cases" className="back-link">
        ‹ Tillbaka till ärenden
      </Link>
      <h1>Nytt ärende</h1>

      <CaseForm
        initial={emptyCaseForm}
        saveLabel="Spara utkast"
        note="Ett utkast syns bara för verkstaden"
        onSave={save}
      />
    </section>
  )
}
