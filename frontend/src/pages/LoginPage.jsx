import { useState } from 'react'
import { Link, Navigate, useLocation, useNavigate } from 'react-router-dom'
import { useAuth } from '../auth/useAuth'
import AuthArt from '../components/AuthArt'
import FormField from '../components/FormField'
import { usePageTitle } from '../utils/usePageTitle'

export default function LoginPage() {
  const { login, user } = useAuth()
  const navigate = useNavigate()
  const location = useLocation()
  const [form, setForm] = useState({ email: '', password: '' })
  const [errors, setErrors] = useState({})
  const [message, setMessage] = useState('')
  const [submitting, setSubmitting] = useState(false)

  usePageTitle('Giriş yap')

  const from = location.state?.from?.pathname ?? '/'
  if (user) return <Navigate to={from} replace />

  const update = (e) => setForm((f) => ({ ...f, [e.target.name]: e.target.value }))

  const handleSubmit = async (e) => {
    e.preventDefault()
    // İstemci tarafı basit kontrol; asıl doğrulama sunucuda yapılır.
    const local = {}
    if (!form.email.trim()) local.email = 'E-posta zorunludur.'
    if (!form.password) local.password = 'Şifre zorunludur.'
    setErrors(local)
    setMessage('')
    if (Object.keys(local).length) return

    setSubmitting(true)
    try {
      await login(form.email.trim(), form.password)
      navigate(from, { replace: true })
    } catch (err) {
      setErrors(err.fieldErrors ?? {})
      setMessage(err.message)
    } finally {
      setSubmitting(false)
    }
  }

  return (
    <section className="auth-page">
      <div className="auth-form">
        <h1>Giriş yap</h1>
        <p className="muted">Kurslarınıza devam etmek için hesabınıza giriş yapın.</p>

        {message && <div className="alert alert-error" role="alert">{message}</div>}

        <form className="form-grid" onSubmit={handleSubmit} noValidate>
          <FormField label="E-posta" name="email" type="email" autoComplete="email"
            value={form.email} onChange={update} error={errors.email} required />
          <FormField label="Şifre" name="password" type="password" autoComplete="current-password"
            value={form.password} onChange={update} error={errors.password} required />
          <button type="submit" className="btn btn-primary btn-block" disabled={submitting}>
            {submitting ? 'Giriş yapılıyor…' : 'Giriş yap'}
          </button>
        </form>

        <p className="auth-switch">Hesabınız yok mu? <Link to="/kayit" state={location.state}>Kayıt olun</Link></p>
        <p className="auth-hint">Siteyi denemek için öğrenci veya eğitmen hesabı açmanız yeterli; e-posta onayı istenmez.</p>
      </div>
      <AuthArt />
    </section>
  )
}
