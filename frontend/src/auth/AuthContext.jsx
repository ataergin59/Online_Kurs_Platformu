import { useCallback, useEffect, useMemo, useState } from 'react'
import { api, setUnauthorizedHandler, tokenStore } from '../api/client'
import { AuthContext } from './context'

export function AuthProvider({ children }) {
  const [user, setUser] = useState(null)
  const [loading, setLoading] = useState(() => Boolean(tokenStore.get()))

  const logout = useCallback(() => {
    tokenStore.clear()
    setUser(null)
  }, [])

  // Sayfa yenilendiğinde token hâlâ geçerliyse kullanıcıyı geri yükle.
  useEffect(() => {
    setUnauthorizedHandler(logout)
    if (!tokenStore.get()) return
    api('/auth/me')
      .then(setUser)
      .catch(logout)
      .finally(() => setLoading(false))
  }, [logout])

  const handleAuth = useCallback((res) => {
    tokenStore.set(res.token)
    setUser(res.user)
    return res.user
  }, [])

  const login = useCallback(
    (email, password) => api('/auth/login', { method: 'POST', body: { email, password } }).then(handleAuth),
    [handleAuth],
  )

  const register = useCallback(
    (form) => api('/auth/register', { method: 'POST', body: form }).then(handleAuth),
    [handleAuth],
  )

  const value = useMemo(() => ({
    user,
    loading,
    login,
    register,
    logout,
    isAdmin: user?.role === 'Admin',
    isInstructor: user?.role === 'Instructor',
    isStudent: user?.role === 'Student',
  }), [user, loading, login, register, logout])

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>
}
