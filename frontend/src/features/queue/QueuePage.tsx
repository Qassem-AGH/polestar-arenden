import { useLoad } from '../../shared/useLoad'
import { getQueue } from './api/queueApi'
import { QueueTable } from './components/QueueTable'

// Vy 5: Kö (US-2.1). Bara handläggare kommer hit, och API:t ger 403 till andra roller.
export function QueuePage() {
  const { state } = useLoad(getQueue, 'queue')

  return (
    <section>
      <div className="page-header">
        <div>
          <h1>Kö – inskickade ärenden</h1>
          <p className="subtitle">
            Bilen står kvar först, sedan äldst först
            {state.status === 'ready' && ` · ${state.data.length} ärenden`}
          </p>
        </div>
      </div>

      {state.status === 'loading' && <p>Laddar...</p>}
      {state.status === 'error' && (
        <p role="alert" className="alert">
          {state.message}
        </p>
      )}
      {state.status === 'ready' && <QueueTable cases={state.data} />}

      <p className="muted">Klicka på ett ärende för att fatta beslut.</p>
    </section>
  )
}
