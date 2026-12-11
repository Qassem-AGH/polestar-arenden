import { BrowserRouter, Navigate, Route, Routes } from 'react-router'
import { Layout } from './components/Layout'
import { AuthProvider } from './features/auth/AuthProvider'
import { LoginPage } from './features/auth/LoginPage'
import { RequireRole } from './features/auth/RequireRole'
import { StartRedirect } from './features/auth/StartRedirect'
import { CaseDetailsPage } from './features/cases/CaseDetailsPage'
import { CasesPage } from './features/cases/CasesPage'
import { EditCasePage } from './features/cases/EditCasePage'
import { NewCasePage } from './features/cases/NewCasePage'
import { OverviewPage } from './features/overview/OverviewPage'
import { QueuePage } from './features/queue/QueuePage'

// Alla vyer i webbappen. Varje roll har sin egen startsida.
export default function App() {
  return (
    <AuthProvider>
      <BrowserRouter>
        <Routes>
          <Route path="/login" element={<LoginPage />} />

          <Route element={<RequireRole />}>
            <Route element={<Layout />}>
              <Route index element={<StartRedirect />} />

              {/* Alla roller kan öppna ett ärende. API:t avgör vilka de får se. */}
              <Route path="cases/:id" element={<CaseDetailsPage />} />

              <Route element={<RequireRole roles={['WorkshopAdvisor']} />}>
                <Route path="cases" element={<CasesPage />} />
                <Route path="cases/new" element={<NewCasePage />} />
                <Route path="cases/:id/edit" element={<EditCasePage />} />
              </Route>

              <Route element={<RequireRole roles={['Handler']} />}>
                <Route path="queue" element={<QueuePage />} />
              </Route>

              <Route element={<RequireRole roles={['TeamLeader']} />}>
                <Route path="overview" element={<OverviewPage />} />
              </Route>
            </Route>
          </Route>

          <Route path="*" element={<Navigate to="/" replace />} />
        </Routes>
      </BrowserRouter>
    </AuthProvider>
  )
}
