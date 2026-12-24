import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { api } from '../api/client'
import { LineName, RouteStrip } from '../components/Line'
import { formatDate } from '../utils/format'
import { usePageTitle } from '../utils/usePageTitle'

/** Öğrencinin kursları: ilerleme, kaldığı yerden devam, sınav ve sertifikalar. */
export default function MyEnrollmentsPage() {
  const [items, setItems] = useState(null)
  const [certificates, setCertificates] = useState([])
  const [error, setError] = useState('')

  useEffect(() => {
    api('/enrollments/me').then(setItems).catch((err) => setError(err.message))
    api('/certificates/me').then(setCertificates).catch(() => {})
  }, [])

  usePageTitle('Kayıtlarım')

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
        <div className="empty-state">
          <h2>Henüz bir kursa kayıtlı değilsiniz</h2>
          <p>Kurs listesinden ilginizi çeken bir kursu seçip kayıt olabilirsiniz.</p>
          <Link to="/" className="btn btn-primary">Kursları keşfet</Link>
        </div>
      )}

      {items?.length > 0 && (
        <ul className="journeys">
          {items.map((e) => (
            <li key={e.id} className="journey">
              <div>
                <LineName category={e.category} />
                <h2><Link to={`/kurs/${e.courseId}`}>{e.courseTitle}</Link></h2>
              </div>
              <NextStep enrollment={e} />
              <RouteStrip large category={e.category} total={e.lessonCount} completed={e.completedLessonCount}
                label={`${e.lessonCount} bölümden ${e.completedLessonCount} tanesi tamamlandı`} />
              <div className="journey-foot">
                <p>
                  {e.nextLessonTitle ? <>Sıradaki bölüm: <strong>{e.nextLessonTitle}</strong></> : <strong>Bütün bölümler tamamlandı</strong>}
                  <span className="muted"> ({e.completedLessonCount}/{e.lessonCount})</span>
                </p>
                <p className="muted">{e.instructorName}, {formatDate(e.enrolledAt)} tarihinde kayıt. <button type="button" className="link-btn danger-text" onClick={() => leave(e)}>Kaydı sil</button></p>
              </div>
            </li>
          ))}
        </ul>
      )}

      {certificates.length > 0 && (
        <section className="certificate-section" aria-labelledby="sertifikalarim">
          <h2 id="sertifikalarim">Sertifikalarım</h2>
          <ul className="cart-list">
            {certificates.map((c) => (
              <li key={c.code}>
                <div>
                  <strong className="strong-link">{c.courseTitle}</strong>
                  <span className="muted block">{formatDate(c.issuedAt)}, sınav puanı {c.score}</span>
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
      <Link to={`/kurs/${e.courseId}/ders/${e.nextLessonId}`} className="btn btn-primary">
        {e.completedLessonCount > 0 ? 'Devam et' : 'Kursa başla'}
      </Link>
    )
  }
  if (e.certificateCode) return <Link to={`/sertifika/${e.certificateCode}`} className="btn btn-primary">Sertifikayı gör</Link>
  if (e.hasQuiz && e.progressPercent === 100) return <Link to={`/kurs/${e.courseId}/sinav`} className="btn btn-primary">Bitirme sınavına gir</Link>
  return <Link to={`/kurs/${e.courseId}`} className="btn btn-primary">Kursu aç</Link>
}
