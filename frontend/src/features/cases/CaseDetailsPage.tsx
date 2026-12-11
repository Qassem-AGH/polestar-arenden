import { useState } from 'react'
import { Link, useNavigate, useParams } from 'react-router'
import { ApiError, errorMessage } from '../../api/client'
import type { Case, CaseDetails, Role } from '../../api/types'
import { StatusPill } from '../../components/StatusPill'
import {
  formatAmount,
  formatDate,
  formatDay,
  formatKm,
  outcomeLabels,
  statusLabels,
  translateNote,
  typeLabels,
} from '../../shared/labels'
import { useLoad } from '../../shared/useLoad'
import { startPaths, useAuth } from '../auth/authContext'
import { deleteCase, getCase, updateCase } from './api/casesApi'
import { DecisionForm } from './components/DecisionForm'
import { RequestInfoForm } from './components/RequestInfoForm'
import { TeamLeaderReview } from './components/TeamLeaderReview'
import { latestInfoRequest } from './latestInfoRequest'

const backLabels: Record<Role, string> = {
  WorkshopAdvisor: 'Tillbaka till ärenden',
  Handler: 'Tillbaka till kön',
  TeamLeader: 'Tillbaka till översikten',
}

// Vy 4: Ärende. Samma sida för alla roller. API:t avgör vilka ärenden användaren får se (MB-1).
export function CaseDetailsPage() {
  const { id } = useParams()
  const { user } = useAuth()
  const caseId = Number(id)
  const { state, reload } = useLoad(() => getCase(caseId), String(caseId))

  if (!user) {
    return null
  }

  return (
    <section>
      <Link to={startPaths[user.role]} className="back-link">
        ‹ {backLabels[user.role]}
      </Link>

      {state.status === 'loading' && <p>Laddar...</p>}
      {state.status === 'error' && (
        <p role="alert" className="alert">
          {state.message}
        </p>
      )}
      {state.status === 'ready' && (
        <CaseDetailsView details={state.data} role={user.role} onChanged={reload} />
      )}
    </section>
  )
}

type CaseDetailsViewProps = {
  details: CaseDetails
  role: Role
  onChanged: () => void
}

function CaseDetailsView({ details, role, onChanged }: CaseDetailsViewProps) {
  const { case: theCase, history, decisions } = details
  const latestDecision = decisions.at(-1)

  // Verkstaden ser beslutet först när det är klart. Polestar ser det även när det väntar på teamledaren.
  const decision = role === 'WorkshopAdvisor' && theCase.status !== 'Decided' ? undefined : latestDecision

  // Handläggaren fattar beslut när ärendet är inskickat (US-2.2).
  const canDecide = role === 'Handler' && theCase.status === 'Submitted'

  // Teamledaren granskar beslut över 20 000 kr (US-3.2).
  const canReview = role === 'TeamLeader' && theCase.status === 'AwaitingTeamLeader'

  // Vad handläggaren saknar, när ärendet ligger hos verkstaden (US-2.3, US-1.4).
  const infoRequest = theCase.status === 'NeedsInfo' ? latestInfoRequest(history) : undefined

  return (
    <>
      <div className="title-row">
        <h1>
          Ärende {theCase.id} · {theCase.carModel}
        </h1>
        <StatusPill status={theCase.status} />
      </div>
      <p className="subtitle">
        {theCase.faultType} ·{' '}
        {theCase.submittedAt ? `Skickat ${formatDay(theCase.submittedAt)}` : 'Inte inskickat'} ·{' '}
        {theCase.workshopName}
      </p>

      <div className="grid-2 case-grid">
        <div>
          {role === 'WorkshopAdvisor' && theCase.status === 'Draft' && (
            <DraftActions theCase={theCase} onChanged={onChanged} />
          )}

          {infoRequest && (
            <div className="card">
              <h2>Handläggaren behöver mer information</h2>
              <p className="info">{infoRequest.note}</p>
              <p className="muted">
                {infoRequest.userName} · {formatDate(infoRequest.createdAt)}
              </p>
              {role === 'WorkshopAdvisor' ? (
                <Link to={`/cases/${theCase.id}/edit`} className="button">
                  Komplettera ärendet
                </Link>
              ) : (
                <p className="muted">Ärendet kommer tillbaka till kön när verkstaden har kompletterat det.</p>
              )}
            </div>
          )}

          {canDecide && <DecisionForm theCase={theCase} onDecided={onChanged} />}
          {canDecide && <RequestInfoForm theCase={theCase} onRequested={onChanged} />}

          {(decision || (!canDecide && !infoRequest)) && (
            <div className="card">
              <h2>{canDecide ? 'Förra beslutet' : canReview ? 'Handläggarens beslut' : 'Beslut'}</h2>
              {decision ? (
                <>
                  <p className="decision-summary">
                    {outcomeLabels[decision.outcome]} · {typeLabels[decision.type]} · Polestar betalar{' '}
                    {formatAmount(decision.approvedAmount)}
                  </p>
                  <p>Motivering: {decision.motivation}</p>
                  <p className="muted">
                    Beslutat {formatDate(decision.decidedAt)} av {decision.handlerName}
                  </p>
                  {theCase.status === 'AwaitingTeamLeader' && !canReview && (
                    <p className="info">Beloppet är över 20 000 kr och väntar på teamledarens godkännande.</p>
                  )}
                  {theCase.status === 'Submitted' && (
                    <p className="info">
                      Teamledaren skickade tillbaka beslutet. Läs kommentaren i historiken.
                    </p>
                  )}
                </>
              ) : (
                <p className="muted">Inget beslut än.</p>
              )}
            </div>
          )}

          {canReview && <TeamLeaderReview theCase={theCase} onReviewed={onChanged} />}
        </div>

        <div>
          <div className="card">
            <h2>Ärendet</h2>
            <dl className="details">
              <dt>Chassinummer</dt>
              <dd>{theCase.vin || '–'}</dd>
              <dt>Bilmodell</dt>
              <dd>{theCase.carModel}</dd>
              <dt>Mätarställning</dt>
              <dd>{formatKm(theCase.mileage)}</dd>
              <dt>Feltyp</dt>
              <dd>{theCase.faultType}</dd>
              <dt>Uppskattad kostnad</dt>
              <dd>{formatAmount(theCase.estimatedCost)}</dd>
              <dt>Föreslagen typ</dt>
              <dd>{typeLabels[theCase.proposedType]}</dd>
              <dt>Bilen står kvar</dt>
              <dd>{theCase.carAtWorkshop ? 'Ja' : 'Nej'}</dd>
              <dt>Felbeskrivning</dt>
              <dd>{theCase.faultDescription || '–'}</dd>
            </dl>
          </div>

          <div className="card">
            <h2>Historik</h2>
            <ol className="history">
              {history.map((event, index) => (
                <li key={index}>
                  <span className="history-time">{formatDate(event.createdAt)}</span>
                  {event.userName}: {statusLabels[event.toStatus]}
                  {event.note && <span className="muted"> · {translateNote(event.note)}</span>}
                </li>
              ))}
            </ol>
          </div>
        </div>
      </div>
    </>
  )
}

type DraftActionsProps = {
  theCase: Case
  onChanged: () => void
}

// Ett utkast kan ändras, skickas in eller tas bort. Ett inskickat ärende kan inte det (MB-3).
function DraftActions({ theCase, onChanged }: DraftActionsProps) {
  const navigate = useNavigate()
  const [error, setError] = useState<string | null>(null)
  const [busy, setBusy] = useState(false)

  async function submitDraft() {
    setBusy(true)
    setError(null)
    try {
      await updateCase(theCase.id, {
        vin: theCase.vin,
        carModel: theCase.carModel,
        mileage: theCase.mileage,
        faultType: theCase.faultType,
        faultDescription: theCase.faultDescription,
        estimatedCost: theCase.estimatedCost,
        proposedType: theCase.proposedType,
        carAtWorkshop: theCase.carAtWorkshop,
        submit: true,
      })
      onChanged()
    } catch (err) {
      // Ett utkast som saknar uppgifter kan inte skickas in (US-1.3).
      setError(
        err instanceof ApiError && err.status === 400
          ? 'Utkastet saknar uppgifter. Klicka på Ändra och fyll i det som saknas.'
          : errorMessage(err),
      )
      setBusy(false)
    }
  }

  async function removeDraft() {
    if (!window.confirm('Vill du ta bort utkastet? Det går inte att ångra.')) {
      return
    }
    setBusy(true)
    setError(null)
    try {
      await deleteCase(theCase.id)
      navigate('/cases', { replace: true })
    } catch (err) {
      setError(errorMessage(err))
      setBusy(false)
    }
  }

  return (
    <div className="card">
      <h2>Utkast</h2>
      <p className="muted">Utkastet syns bara för verkstaden. Skicka in det när allt stämmer.</p>
      {error && (
        <p role="alert" className="alert">
          {error}
        </p>
      )}
      <div className="button-row">
        <button type="button" className="button button-secondary" disabled={busy} onClick={removeDraft}>
          Ta bort utkast
        </button>
        <Link to={`/cases/${theCase.id}/edit`} className="button button-secondary">
          Ändra
        </Link>
        <button type="button" className="button" disabled={busy} onClick={submitDraft}>
          Skicka in
        </button>
      </div>
    </div>
  )
}
