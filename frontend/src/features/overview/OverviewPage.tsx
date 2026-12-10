import { useLoad } from '../../shared/useLoad'
import { getPending, getStats } from './api/overviewApi'
import { PendingTable } from './components/PendingTable'
import { StatCards } from './components/StatCards'

// Vy 7: Översikt för teamledaren (US-3.1 och US-3.2).
export function OverviewPage() {
  const stats = useLoad(getStats, 'stats')
  const pending = useLoad(getPending, 'pending')

  return (
    <section>
      <div className="page-header">
        <div>
          <h1>Översikt</h1>
          <p className="subtitle">Hur snabbt besluten fattas</p>
        </div>
      </div>

      {stats.state.status === 'loading' && <p>Laddar...</p>}
      {stats.state.status === 'error' && (
        <p role="alert" className="alert">
          {stats.state.message}
        </p>
      )}
      {stats.state.status === 'ready' && (
        <StatCards
          stats={stats.state.data}
          pendingCount={pending.state.status === 'ready' ? pending.state.data.length : null}
        />
      )}

      <div className="card table-card">
        <div className="card-body">
          <h2>Väntar på ditt godkännande</h2>
          <p className="muted">Beslut över 20 000 kr</p>
        </div>
        {pending.state.status === 'loading' && <p className="card-body">Laddar...</p>}
        {pending.state.status === 'error' && (
          <p role="alert" className="alert card-body">
            {pending.state.message}
          </p>
        )}
        {pending.state.status === 'ready' && <PendingTable items={pending.state.data} />}
      </div>
    </section>
  )
}
