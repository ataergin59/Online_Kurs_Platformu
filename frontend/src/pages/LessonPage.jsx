import { useCallback, useEffect, useState } from 'react'
import { Link, useNavigate, useParams } from 'react-router-dom'
import { api } from '../api/client'
import { useAuth } from '../auth/useAuth'
import { CheckIcon } from '../components/Icons'
import { LineBand, StopList } from '../components/Line'
import QuestionSection from '../components/QuestionSection'
import { formatMinutes } from '../utils/format'
import { usePageTitle } from '../utils/usePageTitle'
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
  usePageTitle(course?.lessons.find((l) => l.id === currentId)?.title)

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
  const canOpenAll = course.isEnrolled || isAdmin || (user?.instructorId != null && user.instructorId === course.instructorId)
  const embed = lesson?.videoUrl ? youtubeEmbed(lesson.videoUrl) : null
  const finished = course.isEnrolled && course.progressPercent === 100
  const url = (l) => `/kurs/${id}/ders/${l.id}`
  const isManager = isAdmin || (user?.instructorId != null && user.instructorId === course.instructorId)

  const stops = lessons.map((l) => {
    const open = canOpenAll || l.isFreePreview
    const isCurrent = l.id === currentId
    return {
      key: l.id,
      title: l.title,
      to: open ? url(l) : null,
      current: isCurrent,
      state: l.isCompleted ? 'passed' : isCurrent ? 'here' : open ? '' : 'locked',
    }
  })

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
      <LineBand category={course.category}>
        <nav aria-label="Konum" className="breadcrumb"><Link to={`/kurs/${id}`}>{course.title}</Link></nav>
        <h1>{summary?.title ?? 'Bölüm'}</h1>
        {summary && <p className="band-meta"><span>Bölüm {index + 1} / {lessons.length}</span><span>{formatMinutes(summary.durationMinutes)}</span></p>}
      </LineBand>

      <div className="detail-layout player-layout">
        <div>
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
                <p><a href={lesson.videoUrl} target="_blank" rel="noopener noreferrer">Ders videosunu yeni sekmede aç</a></p>
              )}
              {/* İçerik düz metin olarak basılır; React özel karakterleri kodlar (XSS koruması). */}
              <p className="description lesson-text">{lesson.content || 'Bu bölüm için içerik girilmemiş.'}</p>
            </>
          )}

          {actionError && <div className="alert alert-error" role="alert">{actionError}</div>}

          <div className="player-actions">
            {previous ? <Link to={url(previous)} className="btn btn-ghost">Önceki</Link> : null}
            <span className="spacer" />
            {course.isEnrolled && lesson && (summary?.isCompleted ? (
              <span className="done-note">
                <CheckIcon /> Tamamlandı <button type="button" className="link-btn" disabled={busy} onClick={() => setCompleted(false)}>Geri al</button>
              </span>
            ) : (
              <button type="button" className="btn btn-primary" disabled={busy} onClick={() => setCompleted(true)}>
                {busy ? 'Kaydediliyor…' : next ? 'Tamamladım, devam et' : 'Tamamladım'}
              </button>
            ))}
            {next && (canOpenAll || next.isFreePreview) ? <Link to={url(next)} className="btn btn-ghost">Sonraki</Link> : null}
          </div>

          {!canOpenAll && lesson && (
            <div className="alert alert-success finish-box">
              <p>Bu bir ücretsiz önizleme dersi. Devamı için kursa kayıt olun.</p>
              <Link to={`/kurs/${id}`} className="btn btn-primary">Kursu incele</Link>
            </div>
          )}
          {finished && <FinishBox course={course} />}
          {canOpenAll && summary && (
            <QuestionSection key={currentId} courseId={id} lessonId={currentId} canAsk={course.isEnrolled} canAnswer={isManager} />
          )}
        </div>

        <aside className="player-side" aria-label="Bölümler">
          {course.isEnrolled && <p className="muted">Kursun %{course.progressPercent} kadarını tamamladınız.</p>}
          <StopList category={course.category} stops={stops} tracked={course.isEnrolled} compact />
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
