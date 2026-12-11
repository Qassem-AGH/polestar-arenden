import type { CaseEvent } from '../../api/types'

// Den senaste gången handläggaren bad om mer information (US-2.3). Texten står i historiken.
export function latestInfoRequest(history: CaseEvent[]): CaseEvent | undefined {
  return history.findLast((event) => event.toStatus === 'NeedsInfo')
}
