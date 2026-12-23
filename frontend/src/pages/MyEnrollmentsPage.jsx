import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { api } from '../api/client'
import ProgressBar from '../components/ProgressBar'
import { formatDate } from '../utils/format'

/** Öğrencinin kursları: ilerleme, kaldığı yerden devam, sınav ve sertifikalar. */
export default function MyEnrollmentsPage() {
  const [items, setItems] = useState(null)
  const [certificates, setCertificates] = useState([])
  const [error, setError] = useState('')

  useEffect(() => {
    api('/enrollments/me').then(setItems).catch((err) => setError(err.message))
    api('/certificates/me').then(setCertificates).catch(() => {})
  }, [])

  const leave = async (enrollment) => {
    if (!window.confirm(`"${enrollment.courseTitle}" kursundan kaydınız silinsin mi? İlerlemeniz de silinir.`)) return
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
      {items?.length === 0 && (
        <div className="empty-state card">
          <h2>Henüz bir kursa kayıtlı değilsiniz</h2>
          <p>Kurs listesinden ilginizi çeken bir kursu seçip kayıt olabilirsiniz.</p>
          <Link to="/" className="btn btn-primary">Kursları keşfet</Link>
        </div>
      )}

      {items?.length > 0 && (
        <ul className="enrollment-grid">
          {items.map((e) => (
            <li key={e.id} className="card enrollment-card">
              <span className="tag">{e.category}</span>
              <h2><Link to={`/kurs/${e.courseId}`}>{e.courseTitle}</Link></h2>
              <p className="muted">{e.instructorName} · {formatDate(e.enrolledAt)} tarihinde kayıt</p>

              <p className="progress-label">
                İlerleme <strong>%{e.progressPercent}</strong> <span className="muted">({e.completedLessonCount}/{e.lessonCount} bölüm)</span>
              </p>
              <ProgressBar value={e.progressPercent} label={`${e.courseTitle} ilerlemesi`} />
              {e.nextLessonTitle && <p className="muted">Sıradaki bölüm: {e.nextLessonTitle}</p>}

              <div className="form-actions">
                <NextStep enrollment={e} />
                <button type="button" className="btn btn-ghost btn-sm danger-text" onClick={() => leave(e)}>Kaydı sil</button>
              </div>
            </li>
          ))}
        </ul>
      )}

      {certificates.length > 0 && (
        <section className="certificate-section" aria-labelledby="sertifikalarim">
          <h2 id="sertifikalarim">Sertifikalarım</h2>
          <ul className="card cart-list">
            {certificates.map((c) => (
              <li key={c.code}>
                <div>
                  <strong>{c.courseTitle}</strong>
                  <span className="muted block">{formatDate(c.issuedAt)} · sınav puanı {c.score}</span>
                </div>
                <Link to={`/sertifika/${c.code}`} className="btn btn-ghost btn-sm">Görüntüle</Link>
              </li>
            ))}
          </ul>
        </section>
      )}
    </section>
  )
}

function NextStep({ enrollment: e }) {
  if (e.nextLessonId) {
    return (
      <Link to={`/kurs/${e.courseId}/ders/${e.nextLessonId}`} className="btn btn-primary btn-sm">
        {e.completedLessonCount > 0 ? 'Kaldığın yerden devam et' : 'Kursa başla'}
      </Link>
    )
  }
  if (e.certificateCode) return <Link to={`/sertifika/${e.certificateCode}`} className="btn btn-primary btn-sm">Sertifikayı gör</Link>
  if (e.hasQuiz && e.progressPercent === 100) return <Link to={`/kurs/${e.courseId}/sinav`} className="btn btn-primary btn-sm">Bitirme sınavına gir</Link>
  return <Link to={`/kurs/${e.courseId}`} className="btn btn-primary btn-sm">Kursu aç</Link>
}
