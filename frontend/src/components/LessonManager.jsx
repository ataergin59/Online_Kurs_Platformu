import { useCallback, useEffect, useState } from 'react'
import { api } from '../api/client'
import { formatMinutes } from '../utils/format'
import FormField from './FormField'

const empty = (orderNo) => ({ title: '', content: '', videoUrl: '', durationMinutes: '10', orderNo: String(orderNo), isFreePreview: false })

/** Kurs düzenleme ekranında bölüm ekleme / düzenleme / silme. */
export default function LessonManager({ courseId }) {
  const [lessons, setLessons] = useState([])
  const [editingId, setEditingId] = useState(null) // null: yeni bölüm
  const [form, setForm] = useState(empty(1))
  const [errors, setErrors] = useState({})
  const [message, setMessage] = useState('')
  const [busy, setBusy] = useState(false)

  const load = useCallback(async () => {
    const list = await api(`/courses/${courseId}/lessons`)
    setLessons(list)
    return list
  }, [courseId])

  useEffect(() => {
    api(`/courses/${courseId}/lessons`)
      .then((list) => {
        setLessons(list)
        // Liste yüklenirken yazılmaya başlanan bilgiler silinmesin; yalnızca sıra numarası önerilir.
        setForm((f) => ({ ...f, orderNo: String(nextOrder(list)) }))
      })
      .catch((err) => setMessage(err.message))
  }, [courseId])

  const update = (e) => setForm((f) => ({ ...f, [e.target.name]: e.target.value }))

  const startEdit = async (lessonId) => {
    setErrors({})
    setMessage('')
    try {
      const l = await api(`/courses/${courseId}/lessons/${lessonId}`)
      setEditingId(lessonId)
      setForm({
        title: l.title, content: l.content, videoUrl: l.videoUrl ?? '',
        durationMinutes: String(l.durationMinutes), orderNo: String(l.orderNo),
        isFreePreview: l.isFreePreview,
      })
    } catch (err) {
      setMessage(err.message)
    }
  }

  const reset = (list = lessons) => {
    setEditingId(null)
    setErrors({})
    setForm(empty(nextOrder(list)))
  }

  const submit = async (e) => {
    e.preventDefault()
    const local = {}
    if (form.title.trim().length < 2) local.title = 'Başlık en az 2 karakter olmalıdır.'
    if (!isWholeBetween(form.durationMinutes, 1, 600)) local.durationMinutes = 'Süre 1-600 arasında bir tam sayı olmalıdır.'
    if (!isWholeBetween(form.orderNo, 1, 1000)) local.orderNo = 'Sıra numarası 1-1000 arasında bir tam sayı olmalıdır.'
    if (form.videoUrl && !/^https?:\/\//i.test(form.videoUrl.trim())) local.videoUrl = 'Adres http:// veya https:// ile başlamalıdır.'
    setErrors(local)
    setMessage('')
    if (Object.keys(local).length) return

    const body = {
      title: form.title.trim(),
      content: form.content.trim(),
      videoUrl: form.videoUrl.trim() || null,
      durationMinutes: Number(form.durationMinutes),
      orderNo: Number(form.orderNo),
      isFreePreview: form.isFreePreview,
    }
    setBusy(true)
    try {
      if (editingId) await api(`/courses/${courseId}/lessons/${editingId}`, { method: 'PUT', body })
      else await api(`/courses/${courseId}/lessons`, { method: 'POST', body })
      reset(await load())
    } catch (err) {
      setErrors(err.fieldErrors ?? {})
      setMessage(err.message)
    } finally {
      setBusy(false)
    }
  }

  const remove = async (lesson) => {
    if (!window.confirm(`"${lesson.title}" bölümü silinsin mi?`)) return
    try {
      await api(`/courses/${courseId}/lessons/${lesson.id}`, { method: 'DELETE' })
      const list = await load()
      if (editingId === lesson.id) reset(list)
    } catch (err) {
      setMessage(err.message)
    }
  }

  return (
    <section className="card lesson-manager" aria-labelledby="bolum-yonetimi">
      <h2 id="bolum-yonetimi">Bölümler</h2>
      {message && <div className="alert alert-error" role="alert">{message}</div>}

      {lessons.length === 0 ? (
        <p className="muted">Henüz bölüm yok. Aşağıdan ilk bölümü ekleyin.</p>
      ) : (
        <ol className="manage-list">
          {lessons.map((l) => (
            <li key={l.id} className={editingId === l.id ? 'editing' : ''}>
              <span className="lesson-no">{l.orderNo}</span>
              <span className="manage-title">{l.title} <small>{formatMinutes(l.durationMinutes)}{l.isFreePreview && ', ücretsiz önizleme'}</small></span>
              <button type="button" className="btn btn-ghost btn-sm" onClick={() => startEdit(l.id)}>Düzenle</button>
              <button type="button" className="btn btn-ghost btn-sm danger-text" onClick={() => remove(l)}>Sil</button>
            </li>
          ))}
        </ol>
      )}

      <form className="form-grid lesson-form" onSubmit={submit} noValidate>
        <h3>{editingId ? 'Bölümü düzenle' : 'Yeni bölüm ekle'}</h3>
        <FormField label="Bölüm başlığı" name="title" value={form.title} onChange={update} error={errors.title} maxLength={150} />
        <FormField label="İçerik" as="textarea" name="content" value={form.content} onChange={update} error={errors.content} maxLength={8000} />
        <FormField label="Video adresi (isteğe bağlı)" name="videoUrl" type="url" placeholder="https://"
          value={form.videoUrl} onChange={update} error={errors.videoUrl} maxLength={500} />
        <div className="form-row two">
          <FormField label="Süre (dk)" name="durationMinutes" type="number" min="1" max="600"
            value={form.durationMinutes} onChange={update} error={errors.durationMinutes} />
          <FormField label="Sıra no" name="orderNo" type="number" min="1" max="1000"
            value={form.orderNo} onChange={update} error={errors.orderNo} />
        </div>
        <label className="checkbox">
          <input type="checkbox" checked={form.isFreePreview} onChange={(e) => setForm((f) => ({ ...f, isFreePreview: e.target.checked }))} />
          <span>
            <strong>Ücretsiz önizleme</strong>
            <small>Bu bölümü herkes kursa kayıt olmadan izleyebilir.</small>
          </span>
        </label>
        <div className="form-actions">
          <button type="submit" className="btn btn-primary" disabled={busy}>
            {busy ? 'Kaydediliyor…' : editingId ? 'Bölümü kaydet' : 'Bölüm ekle'}
          </button>
          {editingId && <button type="button" className="btn btn-ghost" onClick={() => reset()}>Vazgeç</button>}
        </div>
      </form>
    </section>
  )
}

function isWholeBetween(value, min, max) {
  const n = Number(value)
  return Number.isInteger(n) && n >= min && n <= max
}

function nextOrder(list) {
  return list.reduce((max, l) => Math.max(max, l.orderNo), 0) + 1
}
