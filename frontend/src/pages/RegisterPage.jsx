import { useState } from 'react'
import { Link, Navigate, useLocation, useNavigate } from 'react-router-dom'
import { useAuth } from '../auth/useAuth'
import AuthArt from '../components/AuthArt'
import FormField from '../components/FormField'
import { usePageTitle } from '../utils/usePageTitle'

const EMPTY = { fullName: '', email: '', password: '', passwordAgain: '', role: 'Student' }

export default function RegisterPage() {
  const { register, user } = useAuth()
  const navigate = useNavigate()
  const location = useLocation()
  const [form, setForm] = useState(EMPTY)
  const [errors, setErrors] = useState({})
  const [message, setMessage] = useState('')
  const [submitting, setSubmitting] = useState(false)

  usePageTitle('Kayıt ol')

  const from = location.state?.from?.pathname ?? '/'
  if (user) return <Navigate to={from} replace />

  const update = (e) => setForm((f) => ({ ...f, [e.target.name]: e.target.value }))

  const validate = () => {
    const e = {}
    if (form.fullName.trim().length < 3) e.fullName = 'Ad soyad en az 3 karakter olmalıdır.'
    if (!/^\S+@\S+\.\S+$/.test(form.email.trim())) e.email = 'Geçerli bir e-posta adresi giriniz.'
    if (form.password.length < 8 || !/[A-Za-z]/.test(form.password) || !/\d/.test(form.password))
      e.password = 'Şifre en az 8 karakter olmalı, harf ve rakam içermelidir.'
    if (form.password !== form.passwordAgain) e.passwordAgain = 'Şifreler eşleşmiyor.'
    return e
  }

  const handleSubmit = async (e) => {
    e.preventDefault()
    const local = validate()
    setErrors(local)
    setMessage('')
    if (Object.keys(local).length) return

    setSubmitting(true)
    try {
      const { passwordAgain: _ignored, ...payload } = form
      await register({ ...payload, fullName: payload.fullName.trim(), email: payload.email.trim() })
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
        <h1>Kayıt ol</h1>
        <p className="muted">Öğrenci olarak kurslara katılın ya da eğitmen olarak kendi kursunuzu yayınlayın.</p>

        {message && <div className="alert alert-error" role="alert">{message}</div>}

        <form className="form-grid" onSubmit={handleSubmit} noValidate>
          <FormField label="Ad soyad" name="fullName" autoComplete="name"
            value={form.fullName} onChange={update} error={errors.fullName} required />
          <FormField label="E-posta" name="email" type="email" autoComplete="email"
            value={form.email} onChange={update} error={errors.email} required />
          <FormField label="Şifre" name="password" type="password" autoComplete="new-password"
            hint="En az 8 karakter; harf ve rakam içermeli."
            value={form.password} onChange={update} error={errors.password} required />
          <FormField label="Şifre (tekrar)" name="passwordAgain" type="password" autoComplete="new-password"
            value={form.passwordAgain} onChange={update} error={errors.passwordAgain} required />

          <fieldset className="role-picker">
            <legend>Hesap türü</legend>
            <label className={form.role === 'Student' ? 'selected' : ''}>
              <input type="radio" name="role" value="Student" checked={form.role === 'Student'} onChange={update} />
              <strong>Öğrenci</strong>
              <span>Kurslara kayıt olup ders içeriklerine erişin.</span>
            </label>
            <label className={form.role === 'Instructor' ? 'selected' : ''}>
              <input type="radio" name="role" value="Instructor" checked={form.role === 'Instructor'} onChange={update} />
              <strong>Eğitmen</strong>
              <span>Kurs oluşturun, bölüm ekleyin ve öğrencilerinizi görün.</span>
            </label>
            {errors.role && <p className="field-error" role="alert">{errors.role.join(' ')}</p>}
          </fieldset>

          <button type="submit" className="btn btn-primary btn-block" disabled={submitting}>
            {submitting ? 'Hesap oluşturuluyor…' : 'Hesap oluştur'}
          </button>
        </form>

        <p className="auth-switch">Zaten hesabınız var mı? <Link to="/giris" state={location.state}>Giriş yapın</Link></p>
      </div>
      <AuthArt />
    </section>
  )
}
