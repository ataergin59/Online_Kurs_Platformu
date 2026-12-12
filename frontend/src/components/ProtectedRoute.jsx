import { Navigate, useLocation } from 'react-router-dom'
import { useAuth } from '../auth/useAuth'

/** Giriş yapılmamışsa giriş sayfasına, rol uymuyorsa ana sayfaya yönlendirir. */
export default function ProtectedRoute({ roles, children }) {
  const { user, loading } = useAuth()
  const location = useLocation()

  if (loading) return <p className="status">Yükleniyor…</p>
  if (!user) return <Navigate to="/giris" replace state={{ from: location }} />
  if (roles && !roles.includes(user.role)) return <Navigate to="/" replace />
  return children
}
