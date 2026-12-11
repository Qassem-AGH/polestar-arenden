import { apiFetch } from '../../../api/client'
import type {
  Case,
  CaseDetails,
  CaseRequest,
  DecisionRequest,
  DecisionResponse,
  RequestInfoRequest,
  RequestInfoResponse,
  TeamLeaderApprovalRequest,
  TeamLeaderApprovalResponse,
} from '../../../api/types'

// Anropen för ärenden. Samma endpoints som i PolestarArenden.Api.http.

export function getCases(): Promise<Case[]> {
  return apiFetch<Case[]>('/api/cases')
}

export function getCase(id: number): Promise<CaseDetails> {
  return apiFetch<CaseDetails>(`/api/cases/${id}`)
}

export function createCase(request: CaseRequest): Promise<Case> {
  return apiFetch<Case>('/api/cases', { method: 'POST', body: request })
}

export function updateCase(id: number, request: CaseRequest): Promise<Case> {
  return apiFetch<Case>(`/api/cases/${id}`, { method: 'PUT', body: request })
}

export function deleteCase(id: number): Promise<void> {
  return apiFetch<void>(`/api/cases/${id}`, { method: 'DELETE' })
}

export function decide(caseId: number, request: DecisionRequest): Promise<DecisionResponse> {
  return apiFetch<DecisionResponse>(`/api/cases/${caseId}/decision`, { method: 'POST', body: request })
}

export function reviewDecision(
  caseId: number,
  request: TeamLeaderApprovalRequest,
): Promise<TeamLeaderApprovalResponse> {
  return apiFetch<TeamLeaderApprovalResponse>(`/api/cases/${caseId}/teamleader-approval`, {
    method: 'POST',
    body: request,
  })
}

export function requestInfo(caseId: number, request: RequestInfoRequest): Promise<RequestInfoResponse> {
  return apiFetch<RequestInfoResponse>(`/api/cases/${caseId}/request-info`, { method: 'POST', body: request })
}
