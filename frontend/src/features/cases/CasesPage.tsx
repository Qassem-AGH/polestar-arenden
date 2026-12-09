import { Link } from 'react-router'
import { useLoad } from '../../shared/useLoad'
import { getCases } from './api/casesApi'
import { CaseTable } from './components/CaseTable'

// Vy 2: Verkstadens ärenden (US-1.2). API:t skickar bara den egna verkstadens ärenden (MB-1).
export function CasesPage() {
  const { state } = useLoad(getCases, 'cases')

  return (
    <section>
      <div className="page-header">
        <div>
          <h1>Verkstadens ärenden</h1>
          {state.status === 'ready' && state.data.length > 0 && (
            <p className="subtitle">
              {state.data[0].workshopName} · {state.data.length} ärenden
            </p>
          )}
        </div>
        <Link to="/cases/new" className="button">
          + Nytt ärende
        </Link>
      </div>

      {state.status === 'loading' && <p>Laddar...</p>}
      {state.status === 'error' && (
        <p role="alert" className="alert">
          {state.message}
        </p>
      )}
      {state.status === 'ready' && <CaseTable cases={state.data} />}

      <p className="muted">Klicka på ett ärende för att se beslut och historik.</p>
    </section>
  )
}
