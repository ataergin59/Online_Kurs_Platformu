import { useEffect, useState } from 'react'
import { Link, useLocation, useNavigate, useParams } from 'react-router-dom'
import { api } from '../api/client'
import { useAuth } from '../auth/useAuth'
import FormField from '../components/FormField'
import LessonManager from '../components/LessonManager'
import QuizManager from '../components/QuizManager'
import { LEVELS } from '../utils/format'
import { usePageTitle } from '../utils/usePageTitle'

const EMPTY = { title: '', description: '', category: '', level: 'Beginner', price: '0', isPublished: false, instructorId: '' }

/** Kurs ekleme (/kurs/yeni) ve düzenleme (/kurs/:id/duzenle) ekranı. */
export default function CourseFormPage() {
  const { id } = useParams()
  const isEdit = Boolean(id)
  const { user, isAdmin } = useAuth()
  const navigate = useNavigate()
  const location = useLocation()

  const [form, setForm] = useState(EMPTY)
  const [instructors, setInstructors] = useState([])
  const [categories, setCategories] = useState([])
  const [errors, setErrors] = useState({})
  const [message, setMessage] = useState('')
  const [saved, setSaved] = useState(location.state?.created ? 'Kurs oluşturuldu. Şimdi bölüm ekleyebilirsiniz.' : '')
  const [loading, setLoading] = useState(isEdit)
  const [submitting, setSubmitting] = useState(false)

  useEffect(() => {
    api('/courses/categories').then(setCategories).catch(() => {})
    if (isAdmin) api('/instructors').then(setInstructors).catch(() => {})
  }, [isAdmin])

  useEffect(() => {
    if (!isEdit) return
    api(`/courses/${id}`)
      .then((c) => {
        if (!isAdmin && c.instructorId !== user?.instructorId) {
          setMessage('Bu kursu düzenleme yetkiniz yok.')
          return
        }
        setForm({
          title: c.title, description: c.description, category: c.category, level: c.level,
          price: String(c.price), isPublished: c.isPublished, instructorId: String(c.instructorId),
        })
      })
      .catch((err) => setMessage(err.message))
      .finally(() => setLoading(false))
  }, [id, isEdit, isAdmin, user])

  usePageTitle(isEdit ? 'Kursu düzenle' : 'Yeni kurs')

  const update = (e) => {
    const { name, value, type, checked } = e.target
    setForm((f) => ({ ...f, [name]: type === 'checkbox' ? checked : value }))
  }

  const validate = () => {
    const e = {}
    if (form.title.trim().length < 3) e.title = 'Başlık en az 3 karakter olmalıdır.'
    if (form.category.trim().length < 2) e.category = 'Kategori en az 2 karakter olmalıdır.'
    const price = Number(form.price)
    if (form.price === '' || Number.isNaN(price) || price < 0 || price > 100000) e.price = 'Fiyat 0 ile 100000 arasında olmalıdır.'
    if (isAdmin && !form.instructorId) e.instructorId = 'Kursun eğitmenini seçiniz.'
    return e
  }

  const handleSubmit = async (e) => {
    e.preventDefault()
    const local = validate()
    setErrors(local)
    setMessage('')
    setSaved('')
    if (Object.keys(local).length) return

    const body = {
      title: form.title.trim(),
      description: form.description.trim(),
      category: form.category.trim(),
      level: form.level,
      price: Number(form.price),
      isPublished: form.isPublished,
      instructorId: isAdmin && form.instructorId ? Number(form.instructorId) : null,
    }
    setSubmitting(true)
    try {
      if (isEdit) {
        await api(`/courses/${id}`, { method: 'PUT', body })
        setSaved('Değişiklikler kaydedildi.')
      } else {
        const created = await api('/courses', { method: 'POST', body })
        // Yeni kurstan sonra bölüm eklenebilmesi için düzenleme ekranına geçilir.
        navigate(`/kurs/${created.id}/duzenle`, { replace: true, state: { created: true } })
      }
    } catch (err) {
      setErrors(err.fieldErrors ?? {})
      setMessage(err.message)
    } finally {
      setSubmitting(false)
    }
  }

  if (loading) return <p className="status">Kurs yükleniyor…</p>

  return (
    <section className="form-page">
      <nav aria-label="Konum" className="breadcrumb">
        <Link to="/kurslarim">{isAdmin ? 'Tüm kurslar' : 'Kurslarım'}</Link>
      </nav>
      <h1>{isEdit ? 'Kursu düzenle' : 'Yeni kurs oluştur'}</h1>

      <div className="form-layout">
        <form className="card form-grid" onSubmit={handleSubmit} noValidate aria-labelledby="kurs-bilgileri">
          <h2 id="kurs-bilgileri">Kurs bilgileri</h2>
          {message && <div className="alert alert-error" role="alert">{message}</div>}
          {saved && <div className="alert alert-success" role="status">{saved}</div>}

          <FormField label="Başlık" name="title" value={form.title} onChange={update} error={errors.title} maxLength={150} required />
          <FormField label="Açıklama" as="textarea" name="description" value={form.description} onChange={update}
            error={errors.description} maxLength={4000} hint="Kursta neler öğretileceğini kısaca anlatın." />

          <div className="form-row">
            <FormField label="Kategori (hat)" name="category" value={form.category} onChange={update} error={errors.category}
              list="kategori-listesi" maxLength={60} required />
            <datalist id="kategori-listesi">
              {categories.map((c) => <option key={c} value={c} />)}
            </datalist>
            <FormField label="Seviye" as="select" name="level" value={form.level} onChange={update} error={errors.level}>
              {Object.entries(LEVELS).map(([v, l]) => <option key={v} value={v}>{l}</option>)}
            </FormField>
            <FormField label="Fiyat (₺)" name="price" type="number" min="0" max="100000" step="0.01"
              value={form.price} onChange={update} error={errors.price} required />
          </div>

          {isAdmin && (
            <FormField label="Eğitmen" as="select" name="instructorId" value={form.instructorId} onChange={update} error={errors.instructorId}>
              <option value="">Seçiniz…</option>
              {instructors.map((i) => <option key={i.id} value={i.id}>{i.fullName}</option>)}
            </FormField>
          )}

          <label className="checkbox">
            <input type="checkbox" name="isPublished" checked={form.isPublished} onChange={update} />
            <span>
              <strong>Yayınla</strong>
              <small>Yayınlanmamış kursları yalnızca siz ve yöneticiler görebilir.</small>
            </span>
          </label>

          <div className="form-actions">
            <button type="submit" className="btn btn-primary" disabled={submitting || message.startsWith('Bu kursu')}>
              {submitting ? 'Kaydediliyor…' : isEdit ? 'Değişiklikleri kaydet' : 'Kursu oluştur'}
            </button>
            {isEdit && <Link to={`/kurs/${id}`} className="btn btn-ghost">Kurs sayfasını gör</Link>}
          </div>
        </form>

        {isEdit && !message.startsWith('Bu kursu') && (
          <div className="form-column">
            <LessonManager courseId={Number(id)} />
            <QuizManager courseId={Number(id)} />
          </div>
        )}
        {!isEdit && (
          <aside className="card hint-card">
            <h2>Sonraki adım</h2>
            <p className="muted">Kursu oluşturduktan sonra aynı ekranda bölüm (ders) ekleyebilirsiniz.</p>
          </aside>
        )}
      </div>
    </section>
  )
}
