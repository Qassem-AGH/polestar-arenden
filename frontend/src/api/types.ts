// Speglar DTO:erna i .NET-API:t. Ändras API:t är det här första stället som ska ändras.

export type Role = 'WorkshopAdvisor' | 'Handler' | 'TeamLeader'
export type CaseStatus = 'Draft' | 'Submitted' | 'NeedsInfo' | 'AwaitingTeamLeader' | 'Decided'
export type CaseType = 'Warranty' | 'Goodwill'
export type DecisionOutcome = 'Approved' | 'PartiallyApproved' | 'Rejected'
export type TeamLeaderAction = 'Approve' | 'SendBack'

export type User = {
  id: number
  name: string
  email: string
  role: Role
  workshopId: number | null
}

export type LoginResponse = {
  token: string
  expiresAt: string
  user: User
}

export type Case = {
  id: number
  status: CaseStatus
  workshopName: string
  vin: string
  carModel: string
  // Null i ett utkast där fältet inte är ifyllt (US-1.3).
  mileage: number | null
  faultType: string
  faultDescription: string
  estimatedCost: number | null
  proposedType: CaseType
  carAtWorkshop: boolean
  createdAt: string
  submittedAt: string | null
}

export type CaseEvent = {
  fromStatus: CaseStatus | null
  toStatus: CaseStatus
  userName: string
  note: string | null
  createdAt: string
}

export type Decision = {
  id: number
  outcome: DecisionOutcome
  type: CaseType
  approvedAmount: number
  motivation: string
  handlerName: string
  decidedAt: string
}

export type CaseDetails = {
  case: Case
  history: CaseEvent[]
  decisions: Decision[]
}

export type CaseRequest = {
  vin: string
  carModel: string
  mileage: number | null
  faultType: string
  faultDescription: string
  estimatedCost: number | null
  proposedType: CaseType
  carAtWorkshop: boolean
  submit: boolean
}

export type DecisionRequest = {
  outcome: DecisionOutcome
  type: CaseType
  approvedAmount: number | null
  motivation: string
}

export type DecisionResponse = {
  caseId: number
  status: CaseStatus
  decision: Decision
}

export type Stats = {
  decidedCount: number
  averageWorkingDays: number | null
  withinTargetCount: number
  percentWithinTarget: number | null
}

export type PendingApproval = {
  caseId: number
  workshopName: string
  carModel: string
  outcome: DecisionOutcome
  type: CaseType
  approvedAmount: number
  handlerName: string
  decidedAt: string
}

export type TeamLeaderApprovalRequest = {
  action: TeamLeaderAction
  comment: string | null
}

export type TeamLeaderApprovalResponse = {
  caseId: number
  status: CaseStatus
}

export type RequestInfoRequest = {
  message: string
}

export type RequestInfoResponse = {
  caseId: number
  status: CaseStatus
}
