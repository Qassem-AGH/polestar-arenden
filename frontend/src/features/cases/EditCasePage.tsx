import { Link, useNavigate, useParams } from 'react-router'
import type { CaseDetails, CaseRequest } from '../../api/types'
import { useLoad } from '../../shared/useLoad'
import { getCase, updateCase } from './api/casesApi'
import { caseToForm } from './caseFormValues'
import { CaseForm } from './components/CaseForm'
import { latestInfoRequest } from './latestInfoRequest'

// Ändra ett utkast (US-1.3) eller komplettera ett ärende som behöver mer information (US-1.4).
export function EditCasePage() {
  const { id } = useParams()
  const caseId = Number(id)
  const { state } = useLoad(() => getCase(caseId), String(caseId))

  return (
    <section>
      <Link to={`/cases/${caseId}`} className="back-link">
        ‹ Tillbaka till ärendet
      </Link>

      {state.status === 'loading' && <p>Laddar...</p>}
      {state.status === 'error' && (
        <p role="alert" className="alert">
          {state.message}
        </p>
      )}
      {state.status === 'ready' && <EditCaseView details={state.data} />}
    </section>
  )
}

function EditCaseView({ details }: { details: CaseDetails }) {
  const navigate = useNavigate()
  const { case: theCase, history } = details

  // Samma regel som i API:t: bara utkast och ärenden som behöver mer information får ändras (MB-3).
  if (theCase.status !== 'Draft' && theCase.status !== 'NeedsInfo') {
    return (
      <p role="alert" className="alert">
        Ärendet är inskickat och kan inte ändras.
      </p>
    )
  }

  const isDraft = theCase.status === 'Draft'
  const infoRequest = isDraft ? undefined : latestInfoRequest(history)

  async function save(request: CaseRequest) {
    await updateCase(theCase.id, request)
    navigate(`/cases/${theCase.id}`)
  }

  return (
    <>
      <h1>
        {isDraft ? 'Ändra utkast' : 'Komplettera ärende'} {theCase.id}
      </h1>

      {infoRequest && (
        <p className="info">
          {infoRequest.userName} behöver mer information: {infoRequest.note}
        </p>
      )}

      <CaseForm
        initial={caseToForm(theCase)}
        saveLabel={isDraft ? 'Spara utkast' : undefined}
        note={isDraft ? 'Ett utkast syns bara för verkstaden' : 'Ärendet går tillbaka till kön'}
        onSave={save}
      />
    </>
  )
}
