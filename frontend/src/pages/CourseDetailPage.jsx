import { useCallback, useEffect, useState } from 'react'
import { Link, useLocation, useNavigate, useParams } from 'react-router-dom'
import { api } from '../api/client'
import { useAuth } from '../auth/useAuth'
import { formatDate, formatMinutes, formatPrice, LEVELS } from '../utils/format'

export default function CourseDetailPage() {
  const { id } = useParams()
  const { user, isStudent, isAdmin } = useAuth()
  const navigate = useNavigate()
  const location = useLocation()

  const [course, setCourse] = useState(null)
  const [error, setError] = useState('')
  const [notice, setNotice] = useState('')
  const [enrolling, setEnrolling] = useState(false)
  const [openLesson, setOpenLesson] = useState(null) // { id, data?, error? }

  const load = useCallback(
    () => api(`/courses/${id}`).then(setCourse).catch((err) => setError(err.message)),
    [id],
  )

  // Kullanıcı değiştiğinde (giriş/çıkış) "kayıtlı mı" bilgisi de değişir, bu yüzden yeniden yüklenir.
  useEffect(() => { load() }, [load, user])

  const isOwner = course && user?.instructorId === course.instructorId
  const canReadContent = course && (course.isEnrolled || isOwner || isAdmin)
  const totalMinutes = course?.lessons.reduce((sum, l) => sum + l.durationMinutes, 0) ?? 0

  const enroll = async () => {
    if (!user) {
      navigate('/giris', { state: { from: location } })
      return
    }
    setEnrolling(true)
    setNotice('')
    try {
      await api('/enrollments', { method: 'POST', body: { courseId: course.id } })
      setNotice('Kursa kaydınız tamamlandı. Bölüm içeriklerine artık erişebilirsiniz.')
      await load()
    } catch (err) {
      setError(err.message)
    } finally {
      setEnrolling(false)
    }
  }

  const removeCourse = async () => {
    if (!window.confirm(`"${course.title}" kursu ve tüm bölümleri silinsin mi? Bu işlem geri alınamaz.`)) return
    try {
      await api(`/courses/${course.id}`, { method: 'DELETE' })
      navigate('/kurslarim', { replace: true })
    } catch (err) {
      setError(err.message)
    }
  }

  const toggleLesson = async (lessonId) => {
    if (openLesson?.id === lessonId) {
      setOpenLesson(null)
      return
    }
    setOpenLesson({ id: lessonId })
    try {
      const data = await api(`/courses/${id}/lessons/${lessonId}`)
      setOpenLesson({ id: lessonId, data })
    } catch (err) {
      setOpenLesson({ id: lessonId, error: err.message })
    }
  }

  if (error && !course) {
    return (
      <section className="empty-state">
        <h1>Kurs görüntülenemedi</h1>
        <p>{error}</p>
        <Link to="/" className="btn btn-primary">Kurslara dön</Link>
      </section>
    )
  }
  if (!course) return <p className="status">Kurs yükleniyor…</p>

  return (
    <article className="course-detail">
      <nav aria-label="Konum" className="breadcrumb">
        <Link to="/">Kurslar</Link> <span aria-hidden="true">/</span> <span>{course.category}</span>
      </nav>

      <div className="detail-layout">
        <div className="detail-main">
          <header className="detail-header">
            <div className="course-card-top">
              <span className="tag">{course.category}</span>
              {!course.isPublished && <span className="badge-draft">Taslak · yalnızca siz görüyorsunuz</span>}
            </div>
            <h1>{course.title}</h1>
            <p className="muted">
              Eğitmen: <strong>{course.instructorName}</strong> · {formatDate(course.createdAt)}
              {course.updatedAt && <> · güncellendi {formatDate(course.updatedAt)}</>}
            </p>
          </header>

          <section aria-labelledby="aciklama">
            <h2 id="aciklama">Kurs hakkında</h2>
            <p className="description">{course.description || 'Bu kurs için açıklama eklenmemiş.'}</p>
          </section>

          <section aria-labelledby="bolumler">
            <h2 id="bolumler">Bölümler</h2>
            {course.lessons.length === 0 ? (
              <p className="muted">Bu kursa henüz bölüm eklenmemiş.</p>
            ) : (
              <ol className="lesson-list">
                {course.lessons.map((l) => {
                  const open = openLesson?.id === l.id
                  return (
                    <li key={l.id} className={open ? 'open' : ''}>
                      <button
                        type="button"
                        className="lesson-row"
                        aria-expanded={open}
                        aria-controls={`ders-${l.id}`}
                        onClick={() => toggleLesson(l.id)}
                        disabled={!canReadContent}
                        title={canReadContent ? 'İçeriği göster' : 'İçeriği görmek için kursa kayıt olun'}
                      >
                        <span className="lesson-no">{l.orderNo}</span>
                        <span className="lesson-title">{l.title}</span>
                        <span className="lesson-time">{formatMinutes(l.durationMinutes)}</span>
                        <span aria-hidden="true" className="lesson-icon">{canReadContent ? (open ? '−' : '+') : '🔒'}</span>
                      </button>
                      {open && (
                        <div id={`ders-${l.id}`} className="lesson-content">
                          {!openLesson.data && !openLesson.error && <p className="muted">Yükleniyor…</p>}
                          {openLesson.error && <p className="field-error">{openLesson.error}</p>}
                          {openLesson.data && (
                            <>
                              {/* İçerik düz metin olarak basılır; React özel karakterleri kodlar (XSS koruması). */}
                              <p className="description">{openLesson.data.content || 'Bu bölüm için içerik girilmemiş.'}</p>
                              {openLesson.data.videoUrl && (
                                <a href={openLesson.data.videoUrl} target="_blank" rel="noopener noreferrer">
                                  Ders videosunu aç ↗
                                </a>
                              )}
                            </>
                          )}
                        </div>
                      )}
                    </li>
                  )
                })}
              </ol>
            )}
          </section>
        </div>

        <aside className="detail-side card" aria-label="Kurs özeti">
          <p className="price big">{formatPrice(course.price)}</p>
          <dl className="summary">
            <div><dt>Seviye</dt><dd>{LEVELS[course.level]}</dd></div>
            <div><dt>Bölüm</dt><dd>{course.lessons.length}</dd></div>
            <div><dt>Toplam süre</dt><dd>{formatMinutes(totalMinutes)}</dd></div>
            <div><dt>Öğrenci</dt><dd>{course.enrollmentCount}</dd></div>
          </dl>

          {notice && <div className="alert alert-success" role="status">{notice}</div>}
          {error && <div className="alert alert-error" role="alert">{error}</div>}

          {course.isEnrolled ? (
            <p className="enrolled-note">✓ Bu kursa kayıtlısınız.</p>
          ) : isOwner ? (
            <p className="muted">Bu kursun eğitmenisiniz.</p>
          ) : (!user || isStudent) ? (
            <button type="button" className="btn btn-primary btn-block" onClick={enroll} disabled={enrolling}>
              {enrolling ? 'Kaydediliyor…' : user ? 'Kursa Kayıt Ol' : 'Kayıt olmak için giriş yapın'}
            </button>
          ) : (
            <p className="muted">Kurslara yalnızca öğrenci hesapları kayıt olabilir.</p>
          )}

          {(isOwner || isAdmin) && (
            <div className="owner-actions">
              <Link to={`/kurs/${course.id}/duzenle`} className="btn btn-ghost btn-block">Kursu düzenle</Link>
              <button type="button" className="btn btn-ghost btn-block danger-text" onClick={removeCourse}>Kursu sil</button>
            </div>
          )}
        </aside>
      </div>
    </article>
  )
}
