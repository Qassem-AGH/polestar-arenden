import { Link, useNavigate } from 'react-router'
import type { Case } from '../../../api/types'
import { StatusPill } from '../../../components/StatusPill'
import { formatDay } from '../../../shared/labels'

type CaseTableProps = {
  cases: Case[]
}

// Tabellen med verkstadens ärenden. Vet inte var datan kommer ifrån.
export function CaseTable({ cases }: CaseTableProps) {
  const navigate = useNavigate()

  if (cases.length === 0) {
    return (
      <div className="card">
        <p className="muted">Inga ärenden än. Skapa det första med knappen Nytt ärende.</p>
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
            <th>Skapat</th>
            <th>Status</th>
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
              <td>{formatDay(item.createdAt)}</td>
              <td>
                <StatusPill status={item.status} />
              </td>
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
