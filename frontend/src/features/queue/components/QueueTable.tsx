import { Link, useNavigate } from 'react-router'
import type { Case } from '../../../api/types'
import { formatAmount, formatDay } from '../../../shared/labels'

type QueueTableProps = {
  cases: Case[]
}

// Tabellen i kön. Ordningen kommer från API:t och ändras inte här.
export function QueueTable({ cases }: QueueTableProps) {
  const navigate = useNavigate()

  if (cases.length === 0) {
    return (
      <div className="card">
        <p className="muted">Kön är tom. Inga ärenden väntar på beslut.</p>
      </div>
    )
  }

  return (
    <div className="card table-card">
      <table>
        <thead>
          <tr>
            <th>Nr</th>
            <th>Modell</th>
            <th>Feltyp</th>
            <th>Verkstad</th>
            <th>Kostnad</th>
            <th>Inskickat</th>
            <th aria-hidden="true"></th>
            <th aria-hidden="true"></th>
          </tr>
        </thead>
        <tbody>
          {cases.map((item) => (
            <tr key={item.id} className="clickable-row" onClick={() => navigate(`/cases/${item.id}`)}>
              <td>
                <Link to={`/cases/${item.id}`} className="case-link">
                  {item.id}
                </Link>
              </td>
              <td>{item.carModel}</td>
              <td>{item.faultType}</td>
              <td>{item.workshopName}</td>
              <td>{formatAmount(item.estimatedCost)}</td>
              <td>{item.submittedAt ? formatDay(item.submittedAt) : ''}</td>
              <td>{item.carAtWorkshop && <span className="pill pill-car">Bil kvar</span>}</td>
              <td className="chevron" aria-hidden="true">
                ›
              </td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  )
}
