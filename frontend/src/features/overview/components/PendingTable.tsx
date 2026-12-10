import { Link, useNavigate } from 'react-router'
import type { PendingApproval } from '../../../api/types'
import { formatAmount, outcomeLabels } from '../../../shared/labels'

type PendingTableProps = {
  items: PendingApproval[]
}

// "Väntar på ditt godkännande" (US-3.2). Teamledaren öppnar ärendet för att godkänna eller skicka tillbaka,
// eftersom "Skicka tillbaka" kräver en kommentar.
export function PendingTable({ items }: PendingTableProps) {
  const navigate = useNavigate()

  if (items.length === 0) {
    return <p className="muted card-body">Inga beslut väntar på dig just nu.</p>
  }

  return (
    <table>
      <thead>
        <tr>
          <th>Nr</th>
          <th>Modell</th>
          <th>Verkstad</th>
          <th>Belopp</th>
          <th>Förslag från handläggare</th>
          <th aria-hidden="true"></th>
        </tr>
      </thead>
      <tbody>
        {items.map((item) => (
          <tr key={item.caseId} className="clickable-row" onClick={() => navigate(`/cases/${item.caseId}`)}>
            <td>{item.caseId}</td>
            <td>{item.carModel}</td>
            <td>{item.workshopName}</td>
            <td>{formatAmount(item.approvedAmount)}</td>
            <td>
              {outcomeLabels[item.outcome]} – {item.handlerName}
            </td>
            <td className="cell-action">
              <Link to={`/cases/${item.caseId}`} className="button button-secondary">
                Granska
              </Link>
            </td>
          </tr>
        ))}
      </tbody>
    </table>
  )
}
