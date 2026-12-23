import { useCallback, useEffect, useState } from 'react'
import { Link, useNavigate, useParams } from 'react-router-dom'
import { api } from '../api/client'
import { useAuth } from '../auth/useAuth'
import ProgressBar from '../components/ProgressBar'
import { formatMinutes } from '../utils/format'
import { youtubeEmbed } from '../utils/video'

/** Ders izleme ekranı: solda ders, sağda bölüm listesi. Bölüm tamamlandıkça ilerleme artar. */
export default function LessonPage() {
  const { id, lessonId } = useParams()
  const { user, isAdmin } = useAuth()
  const navigate = useNavigate()
  const currentId = Number(lessonId)

  const [course, setCourse] = useState(null)
  const [courseError, setCourseError] = useState('')
  const [fetched, setFetched] = useState({ id: null, data: null, error: '' })
  const [actionError, setActionError] = useState('')
  const [busy, setBusy] = useState(false)

  const loadCourse = useCallback(
    () => api(`/courses/${id}`).then((c) => { setCourse(c); return c }).catch((err) => setCourseError(err.message)),
    [id],
  )
  useEffect(() => { loadCourse() }, [loadCourse, user])

  useEffect(() => {
    let cancelled = false
    api(`/courses/${id}/lessons/${lessonId}`)
      .then((data) => { if (!cancelled) setFetched({ id: currentId, data, error: '' }) })
      .catch((err) => { if (!cancelled) setFetched({ id: currentId, data: null, error: err.message }) })
    window.scrollTo({ top: 0 })
    return () => { cancelled = true }
  }, [id, lessonId, currentId, user])

  if (courseError) {
    return (
      <section className="empty-state">
        <h1>Ders açılamadı</h1>
        <p>{courseError}</p>
        <Link to="/" className="btn btn-primary">Kurslara dön</Link>
      </section>
    )
  }
  if (!course) return <p className="status">Ders yükleniyor…</p>

  const lessons = course.lessons
  const index = lessons.findIndex((l) => l.id === currentId)
  const summary = lessons[index]
  const previous = lessons[index - 1]
  const next = lessons[index + 1]
  const lesson = fetched.id === currentId ? fetched.data : null
  const lessonError = fetched.id === currentId ? fetched.error : ''
  const canOpenAll = course.isEnrolled || isAdmin || user?.instructorId === course.instructorId
  const embed = lesson?.videoUrl ? youtubeEmbed(lesson.videoUrl) : null
  const finished = course.isEnrolled && course.progressPercent === 100
  const url = (l) => `/kurs/${id}/ders/${l.id}`

  const setCompleted = async (completed) => {
    setBusy(true)
    setActionError('')
    try {
      await api(`/enrollments/${course.enrollmentId}/progress`, { method: 'PATCH', body: { lessonId: currentId, completed } })
      const updated = await loadCourse()
      if (!completed || !updated) return
      // Sıradaki tamamlanmamış bölüme geç; sonda kalan yoksa baştan atlanan bölümü bul.
      const target = updated.lessons.slice(index + 1).find((l) => !l.isCompleted) ?? updated.lessons.find((l) => !l.isCompleted)
      if (target) navigate(url(target))
    } catch (err) {
      setActionError(err.message)
    } finally {
      setBusy(false)
    }
  }

  return (
    <article>
      <nav aria-label="Konum" className="breadcrumb">
        <Link to="/">Kurslar</Link> <span aria-hidden="true">/</span> <Link to={`/kurs/${id}`}>{course.title}</Link>
      </nav>

      <div className="detail-layout player-layout">
        <div className="card lesson-view">
          {summary && <p className="muted lesson-position">Bölüm {index + 1} / {lessons.length} · {formatMinutes(summary.durationMinutes)}</p>}
          <h1>{summary?.title ?? 'Bölüm'}</h1>

          {lessonError && (
            <div className="alert alert-error" role="alert">
              {canOpenAll ? lessonError : 'Bu bölümü görmek için kursa kayıt olmalısınız.'}{' '}
              {!canOpenAll && <Link to={`/kurs/${id}`}>Kurs sayfasına git</Link>}
            </div>
          )}
          {!lesson && !lessonError && <p className="muted">Yükleniyor…</p>}
          {lesson && (
            <>
              {embed && (
                <div className="video-frame">
                  <iframe src={embed} title={`${lesson.title} videosu`} loading="lazy" allowFullScreen
                    allow="encrypted-media; picture-in-picture" referrerPolicy="strict-origin-when-cross-origin" />
                </div>
              )}
              {lesson.videoUrl && !embed && (
                <p><a href={lesson.videoUrl} target="_blank" rel="noopener noreferrer">Ders videosunu aç ↗</a></p>
              )}
              {/* İçerik düz metin olarak basılır; React özel karakterleri kodlar (XSS koruması). */}
              <p className="description lesson-text">{lesson.content || 'Bu bölüm için içerik girilmemiş.'}</p>
            </>
          )}

          {actionError && <div className="alert alert-error" role="alert">{actionError}</div>}

          <div className="player-actions">
            {previous ? <Link to={url(previous)} className="btn btn-ghost">← Önceki</Link> : <span />}
            {course.isEnrolled && lesson && (summary?.isCompleted ? (
              <span className="done-note">
                ✓ Tamamlandı <button type="button" className="link-btn" disabled={busy} onClick={() => setCompleted(false)}>Geri al</button>
              </span>
            ) : (
              <button type="button" className="btn btn-primary" disabled={busy} onClick={() => setCompleted(true)}>
                {busy ? 'Kaydediliyor…' : next ? 'Tamamladım, devam et' : 'Tamamladım'}
              </button>
            ))}
            {next && (canOpenAll || next.isFreePreview) ? <Link to={url(next)} className="btn btn-ghost">Sonraki →</Link> : <span />}
          </div>

          {!canOpenAll && lesson && (
            <div className="alert alert-success finish-box">
              <p>Bu bir ücretsiz önizleme dersi. Devamı için kursa kayıt olun.</p>
              <Link to={`/kurs/${id}`} className="btn btn-primary">Kursu incele</Link>
            </div>
          )}
          {finished && <FinishBox course={course} />}
        </div>

        <aside className="card player-side" aria-label="Bölümler">
          {course.isEnrolled && (
            <div className="side-progress">
              <p>İlerleme <strong>%{course.progressPercent}</strong></p>
              <ProgressBar value={course.progressPercent} />
            </div>
          )}
          <ol className="player-list">
            {lessons.map((l, i) => {
              const open = canOpenAll || l.isFreePreview
              const content = (
                <>
                  <span className={`lesson-no ${l.isCompleted ? 'done' : ''}`}>{l.isCompleted ? '✓' : i + 1}</span>
                  <span>{l.title}{l.isCompleted && <span className="sr-only"> (tamamlandı)</span>}</span>
                  {!open && <span aria-label="Kilitli">🔒</span>}
                </>
              )
              return (
                <li key={l.id}>
                  {open
                    ? <Link to={url(l)} aria-current={l.id === currentId ? 'page' : undefined}>{content}</Link>
                    : <span className="locked">{content}</span>}
                </li>
              )
            })}
          </ol>
        </aside>
      </div>
    </article>
  )
}

function FinishBox({ course }) {
  return (
    <div className="alert alert-success finish-box" role="status">
      {course.certificateCode ? (
        <>
          <p><strong>Bu kursu tamamladınız.</strong> Sertifikanız hazır.</p>
          <Link to={`/sertifika/${course.certificateCode}`} className="btn btn-primary">Sertifikayı gör</Link>
        </>
      ) : course.hasQuiz ? (
        <>
          <p><strong>Tebrikler, bütün bölümleri bitirdiniz!</strong> Sertifika için bitirme sınavına girebilirsiniz.</p>
          <Link to={`/kurs/${course.id}/sinav`} className="btn btn-primary">Sınava gir</Link>
        </>
      ) : (
        <p><strong>Tebrikler, bütün bölümleri bitirdiniz!</strong> Bu kursun sınavı henüz hazırlanmadı.</p>
      )}
    </div>
  )
}
