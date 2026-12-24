import { useState } from 'react'
import { api } from '../api/client'
import { useAuth } from '../auth/useAuth'
import FormField from '../components/FormField'
import { ROLES } from '../utils/format'
import { usePageTitle } from '../utils/usePageTitle'

const EMPTY = { currentPassword: '', newPassword: '', newPasswordAgain: '' }

/** Hesap bilgileri ve şifre değiştirme. */
export default function AccountPage() {
  const { user } = useAuth()
  const [form, setForm] = useState(EMPTY)
  const [errors, setErrors] = useState({})
  const [message, setMessage] = useState('')
  const [saved, setSaved] = useState(false)
  const [busy, setBusy] = useState(false)
  usePageTitle('Hesabım')

  const update = (e) => setForm((f) => ({ ...f, [e.target.name]: e.target.value }))

  const submit = async (e) => {
    e.preventDefault()
    const local = {}
    if (!form.currentPassword) local.currentPassword = 'Mevcut şifrenizi yazın.'
    if (form.newPassword.length < 8 || !/[A-Za-z]/.test(form.newPassword) || !/\d/.test(form.newPassword))
      local.newPassword = 'Şifre en az 8 karakter olmalı, harf ve rakam içermelidir.'
    if (form.newPassword !== form.newPasswordAgain) local.newPasswordAgain = 'Şifreler eşleşmiyor.'
    setErrors(local)
    setMessage('')
    setSaved(false)
    if (Object.keys(local).length) return
    setBusy(true)
    try {
      await api('/auth/change-password', { method: 'POST', body: { currentPassword: form.currentPassword, newPassword: form.newPassword } })
      setForm(EMPTY)
      setSaved(true)
    } catch (err) {
      setErrors(err.fieldErrors ?? {})
      if (!Object.keys(err.fieldErrors ?? {}).length) setMessage(err.message)
    } finally {
      setBusy(false)
    }
  }

  return (
    <section className="narrow-page">
      <h1>Hesabım</h1>
      <dl className="account-info">
        <div><dt>Ad soyad</dt><dd>{user.fullName}</dd></div>
        <div><dt>E-posta</dt><dd>{user.email}</dd></div>
        <div><dt>Hesap türü</dt><dd>{ROLES[user.role]}</dd></div>
      </dl>
      <form className="card form-grid" onSubmit={submit} noValidate aria-labelledby="sifre-baslik">
        <h2 id="sifre-baslik" style={{ margin: 0 }}>Şifre değiştir</h2>
        {message && <div className="alert alert-error" role="alert">{message}</div>}
        {saved && <div className="alert alert-success" role="status">Şifreniz değiştirildi. Bir sonraki girişte yeni şifrenizi kullanın.</div>}
        <FormField label="Mevcut şifre" name="currentPassword" type="password" autoComplete="current-password"
          value={form.currentPassword} onChange={update} error={errors.currentPassword} />
        <FormField label="Yeni şifre" name="newPassword" type="password" autoComplete="new-password"
          hint="En az 8 karakter; harf ve rakam içermeli." value={form.newPassword} onChange={update} error={errors.newPassword} />
        <FormField label="Yeni şifre (tekrar)" name="newPasswordAgain" type="password" autoComplete="new-password"
          value={form.newPasswordAgain} onChange={update} error={errors.newPasswordAgain} />
        <div className="form-actions">
          <button type="submit" className="btn btn-primary" disabled={busy}>{busy ? 'Kaydediliyor…' : 'Şifreyi değiştir'}</button>
        </div>
      </form>
    </section>
  )
}
