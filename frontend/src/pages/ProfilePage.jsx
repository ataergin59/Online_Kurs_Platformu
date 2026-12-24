import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { api } from '../api/client'
import { useAuth } from '../auth/useAuth'
import FormField from '../components/FormField'
import { usePageTitle } from '../utils/usePageTitle'

/** Eğitmenin herkese açık profil bilgilerini düzenlediği ekran. */
export default function ProfilePage() {
  const { user } = useAuth()
  const [form, setForm] = useState(null)
  const [errors, setErrors] = useState({})
  const [message, setMessage] = useState('')
  const [saved, setSaved] = useState(false)
  const [busy, setBusy] = useState(false)

  useEffect(() => {
    api(`/instructors/${user.instructorId}`)
      .then((i) => setForm({ title: i.title, expertise: i.expertise, bio: i.bio }))
      .catch((err) => setMessage(err.message))
  }, [user.instructorId])

  usePageTitle('Profilim')

  const update = (e) => setForm((f) => ({ ...f, [e.target.name]: e.target.value }))

  const submit = async (e) => {
    e.preventDefault()
    const local = form.title.trim().length < 2 ? { title: 'Unvan en az 2 karakter olmalıdır.' } : {}
    setErrors(local)
    setMessage('')
    setSaved(false)
    if (local.title) return
    setBusy(true)
    try {
      await api('/instructors/me', { method: 'PUT', body: form })
      setSaved(true)
    } catch (err) {
      setErrors(err.fieldErrors ?? {})
      setMessage(err.message)
    } finally {
      setBusy(false)
    }
  }

  return (
    <section className="narrow-page">
      <h1>Profilim</h1>
      {message && <div className="alert alert-error" role="alert">{message}</div>}
      {saved && <div className="alert alert-success" role="status">Profiliniz güncellendi.</div>}
      {!form && !message && <p className="status">Yükleniyor…</p>}
      {form && (
        <form className="card form-grid" onSubmit={submit} noValidate>
          <FormField label="Unvan" name="title" value={form.title} onChange={update} error={errors.title} maxLength={100}
            placeholder="Örn. Yazılım Geliştirici" required />
          <FormField label="Uzmanlık alanları" name="expertise" value={form.expertise} onChange={update} error={errors.expertise} maxLength={200} />
          <FormField label="Hakkınızda" as="textarea" name="bio" value={form.bio} onChange={update} error={errors.bio} maxLength={2000}
            hint="Bu bilgiler herkese açık eğitmen sayfanızda görünür." />
          <div className="form-actions">
            <button type="submit" className="btn btn-primary" disabled={busy}>{busy ? 'Kaydediliyor…' : 'Kaydet'}</button>
            <Link to={`/egitmen/${user.instructorId}`} className="btn btn-ghost">Sayfamı gör</Link>
          </div>
        </form>
      )}
    </section>
  )
}
