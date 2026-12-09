import { BrowserRouter, Navigate, Route, Routes } from 'react-router'
import { Layout } from './components/Layout'
import { PlaceholderPage } from './components/PlaceholderPage'
import { AuthProvider } from './features/auth/AuthProvider'
import { LoginPage } from './features/auth/LoginPage'
import { RequireRole } from './features/auth/RequireRole'
import { StartRedirect } from './features/auth/StartRedirect'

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

              <Route element={<RequireRole roles={['WorkshopAdvisor']} />}>
                <Route path="cases" element={<PlaceholderPage title="Verkstadens ärenden" />} />
              </Route>

              <Route element={<RequireRole roles={['Handler']} />}>
                <Route path="queue" element={<PlaceholderPage title="Kö" />} />
              </Route>

              <Route element={<RequireRole roles={['TeamLeader']} />}>
                <Route path="overview" element={<PlaceholderPage title="Översikt" />} />
              </Route>
            </Route>
          </Route>

          <Route path="*" element={<Navigate to="/" replace />} />
        </Routes>
      </BrowserRouter>
    </AuthProvider>
  )
}
