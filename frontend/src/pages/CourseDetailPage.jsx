import { useCallback, useEffect, useState } from 'react'
import { Link, useLocation, useNavigate, useParams } from 'react-router-dom'
import { api } from '../api/client'
import { useAuth } from '../auth/useAuth'
import { useCart } from '../cart/useCart'
import ProgressBar from '../components/ProgressBar'
import Rating from '../components/Rating'
import ReviewSection from '../components/ReviewSection'
import { formatDate, formatMinutes, formatPrice, LEVELS } from '../utils/format'

export default function CourseDetailPage() {
  const { id } = useParams()
  const { user, isStudent, isAdmin } = useAuth()
  const cart = useCart()
  const navigate = useNavigate()
  const location = useLocation()

  const [course, setCourse] = useState(null)
  const [error, setError] = useState('')
  const [notice, setNotice] = useState('')
  const [busy, setBusy] = useState(false)

  const load = useCallback(
    () => api(`/courses/${id}`).then(setCourse).catch((err) => setError(err.message)),
    [id],
  )

  // Kullanıcı değiştiğinde (giriş/çıkış) "kayıtlı mı" bilgisi de değişir, bu yüzden yeniden yüklenir.
  useEffect(() => { load() }, [load, user])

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

  const isOwner = user?.instructorId === course.instructorId && user?.instructorId != null
  const canReadContent = course.isEnrolled || isOwner || isAdmin
  const totalMinutes = course.lessons.reduce((sum, l) => sum + l.durationMinutes, 0)
  const nextLesson = course.lessons.find((l) => !l.isCompleted) ?? course.lessons[0]

  /** Giriş yapılmamışsa girişe yönlendirir, yapılmışsa işlemi çalıştırıp kursu yeniler. */
  const act = async (action, message = '') => {
    if (!user) {
      navigate('/giris', { state: { from: location } })
      return
    }
    setBusy(true)
    setNotice('')
    setError('')
    try {
      await action()
      setNotice(message)
      await load()
    } catch (err) {
      setError(err.message)
    } finally {
      setBusy(false)
    }
  }

  const enroll = () => act(
    () => api('/enrollments', { method: 'POST', body: { courseId: course.id } }),
    'Kursa kaydınız tamamlandı. Hemen başlayabilirsiniz.',
  )
  const addToCart = () => act(() => cart.add(course.id), 'Kurs sepetinize eklendi.')
  const toggleFavorite = () => act(() => api(`/favorites/${course.id}`, { method: course.isFavorite ? 'DELETE' : 'PUT' }))

  const removeCourse = async () => {
    if (!window.confirm(`"${course.title}" kursu ve tüm bölümleri silinsin mi? Bu işlem geri alınamaz.`)) return
    try {
      await api(`/courses/${course.id}`, { method: 'DELETE' })
      navigate('/kurslarim', { replace: true })
    } catch (err) {
      setError(err.message)
    }
  }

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
            <Rating average={course.averageRating} count={course.reviewCount} />
            <p className="muted">
              Eğitmen: <Link to={`/egitmen/${course.instructorId}`}><strong>{course.instructorName}</strong></Link> · {formatDate(course.createdAt)}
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
                {course.lessons.map((l, i) => {
                  const open = canReadContent || l.isFreePreview
                  const row = (
                    <>
                      <span className={`lesson-no ${l.isCompleted ? 'done' : ''}`}>{l.isCompleted ? '✓' : i + 1}</span>
                      <span className="lesson-title">
                        {l.title}
                        {l.isCompleted && <span className="sr-only"> (tamamlandı)</span>}
                        {!canReadContent && l.isFreePreview && <span className="pill pill-ok">Ücretsiz önizleme</span>}
                      </span>
                      <span className="lesson-time">{formatMinutes(l.durationMinutes)}</span>
                      <span aria-hidden="true" className="lesson-icon">{open ? '›' : '🔒'}</span>
                    </>
                  )
                  return (
                    <li key={l.id}>
                      {open
                        ? <Link to={`/kurs/${course.id}/ders/${l.id}`} className="lesson-row">{row}</Link>
                        : <div className="lesson-row locked" title="Görmek için kursa kayıt olun">{row}</div>}
                    </li>
                  )
                })}
              </ol>
            )}
          </section>

          {course.isPublished && <ReviewSection courseId={course.id} canReview={isStudent && course.isEnrolled} onChange={load} />}
        </div>

        <aside className="detail-side card" aria-label="Kurs özeti">
          <p className="price big">{formatPrice(course.price)}</p>
          <dl className="summary">
            <div><dt>Seviye</dt><dd>{LEVELS[course.level]}</dd></div>
            <div><dt>Bölüm</dt><dd>{course.lessons.length}</dd></div>
            <div><dt>Toplam süre</dt><dd>{formatMinutes(totalMinutes)}</dd></div>
            <div><dt>Öğrenci</dt><dd>{course.enrollmentCount}</dd></div>
            {course.hasQuiz && <div><dt>Sertifika</dt><dd>Sınavla</dd></div>}
          </dl>

          {notice && <div className="alert alert-success" role="status">{notice}</div>}
          {error && <div className="alert alert-error" role="alert">{error}</div>}

          <div className="side-actions">
            {course.isEnrolled ? (
              <EnrolledActions course={course} nextLesson={nextLesson} />
            ) : isOwner ? (
              <p className="muted">Bu kursun eğitmenisiniz.</p>
            ) : user && !isStudent ? (
              <p className="muted">Kurslara yalnızca öğrenci hesapları kayıt olabilir.</p>
            ) : course.price > 0 && !course.isPurchased ? (
              course.isInCart
                ? <Link to="/sepet" className="btn btn-primary btn-block">Sepete git</Link>
                : <button type="button" className="btn btn-primary btn-block" onClick={addToCart} disabled={busy}>Sepete Ekle</button>
            ) : (
              <button type="button" className="btn btn-primary btn-block" onClick={enroll} disabled={busy}>
                {busy ? 'Kaydediliyor…' : course.isPurchased ? 'Yeniden Kayıt Ol (satın alındı)' : 'Ücretsiz Kayıt Ol'}
              </button>
            )}
            {(!user || isStudent) && (
              <button type="button" className="btn btn-ghost btn-block" onClick={toggleFavorite} disabled={busy} aria-pressed={course.isFavorite}>
                <span aria-hidden="true" className="heart">{course.isFavorite ? '♥' : '♡'}</span>
                {course.isFavorite ? 'Favorilerde' : 'Favorilere ekle'}
              </button>
            )}
          </div>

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

/** Kayıtlı öğrenciye ilerlemesini ve sıradaki adımı gösterir. */
function EnrolledActions({ course, nextLesson }) {
  const finished = course.progressPercent === 100
  return (
    <>
      <div className="side-progress">
        <p>İlerlemeniz <strong>%{course.progressPercent}</strong></p>
        <ProgressBar value={course.progressPercent} />
      </div>
      {course.certificateCode ? (
        <Link to={`/sertifika/${course.certificateCode}`} className="btn btn-primary btn-block">Sertifikayı gör</Link>
      ) : finished && course.hasQuiz ? (
        <Link to={`/kurs/${course.id}/sinav`} className="btn btn-primary btn-block">Bitirme sınavına gir</Link>
      ) : finished ? (
        <p className="enrolled-note">✓ Kursu tamamladınız</p>
      ) : nextLesson ? (
        <Link to={`/kurs/${course.id}/ders/${nextLesson.id}`} className="btn btn-primary btn-block">
          {course.lessons.some((l) => l.isCompleted) ? 'Kaldığın yerden devam et' : 'Kursa başla'}
        </Link>
      ) : (
        <p className="enrolled-note">✓ Bu kursa kayıtlısınız</p>
      )}
      {!finished && course.hasQuiz && <p className="field-hint">Bütün bölümleri tamamlayınca bitirme sınavı açılır.</p>}
    </>
  )
}
