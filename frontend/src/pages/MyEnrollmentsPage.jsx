import { useCallback, useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { api } from '../api/client'
import { formatDate } from '../utils/format'

/** Öğrencinin kayıtlı olduğu kurslar; ilerleme güncelleme ve kayıttan çıkma. */
export default function MyEnrollmentsPage() {
  const [items, setItems] = useState(null)
  const [error, setError] = useState('')
  const [drafts, setDrafts] = useState({}) // enrollmentId -> kaydedilmemiş ilerleme
  const [savingId, setSavingId] = useState(null)

  const load = useCallback(
    () => api('/enrollments/me').then(setItems).catch((err) => setError(err.message)),
    [],
  )
  useEffect(() => { load() }, [load])

  const saveProgress = async (enrollment) => {
    const value = drafts[enrollment.id]
    if (value === undefined) return
    setSavingId(enrollment.id)
    setError('')
    try {
      const updated = await api(`/enrollments/${enrollment.id}/progress`, { method: 'PATCH', body: { progressPercent: value } })
      setItems((list) => list.map((e) => (e.id === updated.id ? updated : e)))
      setDrafts(({ [enrollment.id]: _saved, ...rest }) => rest)
    } catch (err) {
      setError(err.message)
    } finally {
      setSavingId(null)
    }
  }

  const leave = async (enrollment) => {
    if (!window.confirm(`"${enrollment.courseTitle}" kursundan kaydınız silinsin mi?`)) return
    try {
      await api(`/enrollments/${enrollment.id}`, { method: 'DELETE' })
      setItems((list) => list.filter((e) => e.id !== enrollment.id))
    } catch (err) {
      setError(err.message)
    }
  }

  const completed = items?.filter((e) => e.progressPercent === 100).length ?? 0

  return (
    <section>
      <div className="page-head">
        <div>
          <h1>Kayıtlarım</h1>
          <p className="muted">
            {items ? `${items.length} kursa kayıtlısınız, ${completed} tanesini tamamladınız.` : 'Kayıtlı olduğunuz kurslar'}
          </p>
        </div>
        <Link to="/" className="btn btn-ghost">Kurslara göz at</Link>
      </div>

      {error && <div className="alert alert-error" role="alert">{error}</div>}
      {!items && !error && <p className="status">Yükleniyor…</p>}
      {items && items.length === 0 && (
        <div className="empty-state card">
          <h2>Henüz bir kursa kayıtlı değilsiniz</h2>
          <p>Kurs listesinden ilginizi çeken bir kursu seçip kayıt olabilirsiniz.</p>
          <Link to="/" className="btn btn-primary">Kursları keşfet</Link>
        </div>
      )}

      {items && items.length > 0 && (
        <ul className="enrollment-grid">
          {items.map((e) => {
            const value = drafts[e.id] ?? e.progressPercent
            const dirty = drafts[e.id] !== undefined && drafts[e.id] !== e.progressPercent
            return (
              <li key={e.id} className="card enrollment-card">
                <span className="tag">{e.category}</span>
                <h2><Link to={`/kurs/${e.courseId}`}>{e.courseTitle}</Link></h2>
                <p className="muted">{e.instructorName} · {e.lessonCount} bölüm · {formatDate(e.enrolledAt)} tarihinde kayıt</p>

                <label htmlFor={`ilerleme-${e.id}`} className="progress-label">
                  İlerleme <strong>%{value}</strong>
                </label>
                <input id={`ilerleme-${e.id}`} type="range" min="0" max="100" step="5" value={value}
                  onChange={(ev) => setDrafts((d) => ({ ...d, [e.id]: Number(ev.target.value) }))} />

                <div className="form-actions">
                  <button type="button" className="btn btn-primary btn-sm" disabled={!dirty || savingId === e.id} onClick={() => saveProgress(e)}>
                    {savingId === e.id ? 'Kaydediliyor…' : 'İlerlemeyi kaydet'}
                  </button>
                  <Link to={`/kurs/${e.courseId}`} className="btn btn-ghost btn-sm">Derslere git</Link>
                  <button type="button" className="btn btn-ghost btn-sm danger-text" onClick={() => leave(e)}>Kaydı sil</button>
                </div>
              </li>
            )
          })}
        </ul>
      )}
    </section>
  )
}
