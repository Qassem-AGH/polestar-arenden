import type { CaseStatus } from '../api/types'
import { statusLabels } from '../shared/labels'

type StatusPillProps = {
  status: CaseStatus
}

// Ärendets status som en färgad etikett. Färgerna finns i index.css (pill-Draft, pill-Submitted …).
export function StatusPill({ status }: StatusPillProps) {
  return <span className={`pill pill-${status}`}>{statusLabels[status]}</span>
}
