import { useCallback, useEffect, useState } from 'react'
import { Link, useLocation, useNavigate, useParams } from 'react-router-dom'
import { api } from '../api/client'
import { useAuth } from '../auth/useAuth'
import { useCart } from '../cart/useCart'
import { HeartIcon } from '../components/Icons'
import { LineBand, LineName, RouteStrip, StopList } from '../components/Line'
import Rating from '../components/Rating'
import ReviewSection from '../components/ReviewSection'
import { formatDate, formatMinutes, formatPrice, LEVELS } from '../utils/format'
import { usePageTitle } from '../utils/usePageTitle'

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

  usePageTitle(course?.title)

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
  const finished = course.isEnrolled && course.progressPercent === 100

  const stops = course.lessons.map((l) => {
    const isNext = course.isEnrolled && !finished && l.id === nextLesson.id
    const open = canReadContent || l.isFreePreview
    return {
      key: l.id,
      title: l.title,
      note: !canReadContent && l.isFreePreview ? 'Ücretsiz önizleme' : null,
      side: formatMinutes(l.durationMinutes),
      to: open ? `/kurs/${course.id}/ders/${l.id}` : null,
      state: l.isCompleted ? 'passed' : isNext ? 'here' : open ? '' : 'locked',
      hereLabel: isNext ? 'Buradasınız' : null,
    }
  })
  if (course.hasQuiz) {
    stops.push({
      key: 'sinav',
      title: 'Bitirme sınavı',
      note: course.certificateCode ? 'Geçtiniz, sertifikanız hazır' : 'Geçenler sertifika alır',
      to: finished && !course.certificateCode ? `/kurs/${course.id}/sinav` : null,
      state: course.certificateCode ? 'passed' : finished ? 'here' : '',
      hereLabel: finished && !course.certificateCode ? 'Buradasınız' : null,
      terminal: true,
    })
  }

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
      <LineBand category={course.category}>
        <nav aria-label="Konum" className="breadcrumb">
          <Link to={{ pathname: '/', search: `?category=${encodeURIComponent(course.category)}` }}><LineName category={course.category} /></Link>
          {!course.isPublished && <span className="badge-draft">Taslak, yalnızca siz görüyorsunuz</span>}
        </nav>
        <h1>{course.title}</h1>
        <p className="band-meta">
          <span>Eğitmen: <Link to={`/egitmen/${course.instructorId}`}>{course.instructorName}</Link></span>
          <Rating average={course.averageRating} count={course.reviewCount} />
          <span>{course.updatedAt ? `${formatDate(course.updatedAt)} tarihinde güncellendi` : `${formatDate(course.createdAt)} tarihinde eklendi`}</span>
        </p>
      </LineBand>

      <div className="detail-layout">
        <div className="detail-main">
          <section aria-labelledby="aciklama">
            <h2 id="aciklama" className="sr-only">Kurs hakkında</h2>
            <p className="description lead">{course.description || 'Bu kurs için açıklama eklenmemiş.'}</p>
          </section>

          <section aria-labelledby="bolumler">
            <h2 id="bolumler">Bölümler</h2>
            {course.lessons.length === 0 ? (
              <p className="muted">Bu kursa henüz bölüm eklenmemiş.</p>
            ) : (
              <StopList category={course.category} stops={stops} tracked={course.isEnrolled} />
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
                : <button type="button" className="btn btn-primary btn-block" onClick={addToCart} disabled={busy}>Sepete ekle</button>
            ) : (
              <button type="button" className="btn btn-primary btn-block" onClick={enroll} disabled={busy}>
                {busy ? 'Kaydediliyor…' : course.isPurchased ? 'Yeniden kayıt ol (satın alındı)' : 'Ücretsiz kayıt ol'}
              </button>
            )}
            {(!user || isStudent) && (
              <button type="button" className="btn btn-ghost btn-block" onClick={toggleFavorite} disabled={busy} aria-pressed={course.isFavorite}>
                <HeartIcon filled={course.isFavorite} />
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
        <RouteStrip category={course.category} total={course.lessons.length} completed={course.lessons.filter((l) => l.isCompleted).length} />
      </div>
      {course.certificateCode ? (
        <Link to={`/sertifika/${course.certificateCode}`} className="btn btn-primary btn-block">Sertifikayı gör</Link>
      ) : finished && course.hasQuiz ? (
        <Link to={`/kurs/${course.id}/sinav`} className="btn btn-primary btn-block">Bitirme sınavına gir</Link>
      ) : finished ? (
        <p className="enrolled-note">Kursu tamamladınız</p>
      ) : nextLesson ? (
        <Link to={`/kurs/${course.id}/ders/${nextLesson.id}`} className="btn btn-primary btn-block">
          {course.lessons.some((l) => l.isCompleted) ? 'Kaldığınız yerden devam edin' : 'Kursa başlayın'}
        </Link>
      ) : (
        <p className="enrolled-note">Bu kursa kayıtlısınız</p>
      )}
      {!finished && course.hasQuiz && <p className="field-hint">Bütün bölümleri tamamlayınca bitirme sınavı açılır.</p>}
    </>
  )
}
