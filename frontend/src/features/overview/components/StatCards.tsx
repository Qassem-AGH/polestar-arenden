import type { Stats } from '../../../api/types'
import { formatDays } from '../../../shared/labels'

type StatCardsProps = {
  stats: Stats
  pendingCount: number | null
}

// Siffrorna överst i översikten (US-3.1). pendingCount är null medan listan laddas.
export function StatCards({ stats, pendingCount }: StatCardsProps) {
  return (
    <div className="stats">
      {stats.decidedCount === 0 ? (
        <div className="card">
          <p className="muted">Beslutstider</p>
          <p className="stat-text">Inga beslut ännu</p>
        </div>
      ) : (
        <>
          <div className="card">
            <p className="muted">Snitt beslutstid</p>
            <p className="stat-value">{formatDays(stats.averageWorkingDays ?? 0)}</p>
            <p className="muted">i arbetsdagar, från inskickat till beslutat</p>
          </div>
          <div className="card">
            <p className="muted">Beslut inom 2 arbetsdagar</p>
            <p className="stat-value">{stats.percentWithinTarget} %</p>
            <p className="muted">
              {stats.withinTargetCount} av {stats.decidedCount} beslut
            </p>
          </div>
        </>
      )}
      <div className="card">
        <p className="muted">Väntar på ditt godkännande</p>
        <p className="stat-value">{pendingCount ?? '–'}</p>
      </div>
    </div>
  )
}
