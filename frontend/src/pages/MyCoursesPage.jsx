import { Fragment, useCallback, useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { api } from '../api/client'
import { useAuth } from '../auth/useAuth'
import InstructorSummary from '../components/InstructorSummary'
import ProgressBar from '../components/ProgressBar'
import { formatDate, formatPrice, levelPhrase } from '../utils/format'
import { lineOf, lineStyle } from '../utils/lines'
import { usePageTitle } from '../utils/usePageTitle'

/** Eğitmenin kendi kursları (taslaklar dahil); yöneticide tüm kurslar. */
export default function MyCoursesPage() {
  const { user, isAdmin } = useAuth()
  const [courses, setCourses] = useState(null)
  const [error, setError] = useState('')
  const [students, setStudents] = useState({}) // courseId -> liste | 'loading' | { error }

  const load = useCallback(() => {
    const query = { pageSize: 50, sort: 'newest' }
    if (!isAdmin) query.instructorId = user.instructorId
    return api('/courses', { query })
      .then((r) => setCourses(r.items))
      .catch((err) => setError(err.message))
  }, [isAdmin, user])

  useEffect(() => { load() }, [load])
  usePageTitle(isAdmin ? 'Tüm kurslar' : 'Kurslarım')

  const remove = async (course) => {
    if (!window.confirm(`"${course.title}" kursu ve tüm bölümleri silinsin mi? Bu işlem geri alınamaz.`)) return
    try {
      await api(`/courses/${course.id}`, { method: 'DELETE' })
      await load()
    } catch (err) {
      setError(err.message)
    }
  }

  const toggleStudents = async (courseId) => {
    if (students[courseId]) {
      setStudents(({ [courseId]: _removed, ...rest }) => rest)
      return
    }
    setStudents((s) => ({ ...s, [courseId]: 'loading' }))
    try {
      const list = await api(`/courses/${courseId}/students`)
      setStudents((s) => ({ ...s, [courseId]: list }))
    } catch (err) {
      setStudents((s) => ({ ...s, [courseId]: { error: err.message } }))
    }
  }

  return (
    <section>
      <div className="page-head">
        <div>
          <h1>{isAdmin ? 'Tüm kurslar' : 'Kurslarım'}</h1>
          <p className="muted">{isAdmin ? 'Yönetici olarak tüm kursları düzenleyebilir veya silebilirsiniz.' : 'Oluşturduğunuz kurslar; taslaklar yalnızca size görünür.'}</p>
        </div>
        <Link to="/kurs/yeni" className="btn btn-primary">Yeni kurs</Link>
      </div>

      {error && <div className="alert alert-error" role="alert">{error}</div>}
      {!isAdmin && <InstructorSummary />}
      {!courses && !error && <p className="status">Yükleniyor…</p>}
      {courses && courses.length === 0 && (
        <div className="empty-state">
          <h2>Henüz kursunuz yok</h2>
          <p>İlk kursunuzu oluşturup bölümlerini ekleyin.</p>
          <Link to="/kurs/yeni" className="btn btn-primary">Kurs oluştur</Link>
        </div>
      )}

      {courses && courses.length > 0 && (
        <div className="table-wrap">
          <table className="data-table">
            <caption className="sr-only">Kurs listesi</caption>
            <thead>
              <tr>
                <th scope="col">Kurs</th>
                {isAdmin && <th scope="col">Eğitmen</th>}
                <th scope="col">Durum</th>
                <th scope="col">Bölüm</th>
                <th scope="col">Öğrenci</th>
                <th scope="col">Fiyat</th>
                <th scope="col"><span className="sr-only">İşlemler</span></th>
              </tr>
            </thead>
            <tbody>
              {courses.map((c) => {
                const st = students[c.id]
                return (
                  <Fragment key={c.id}>
                    <tr>
                      <td data-label="Kurs">
                        <div className="course-cell">
                          <span className="line-badge" style={lineStyle(c.category)} title={c.category} aria-hidden="true">{lineOf(c.category).code}</span>
                          <div>
                            <Link to={`/kurs/${c.id}`} className="strong-link">{c.title}</Link>
                            <span className="muted block">{c.category}, {levelPhrase(c.level)}, {formatDate(c.createdAt)}</span>
                          </div>
                        </div>
                      </td>
                      {isAdmin && <td data-label="Eğitmen">{c.instructorName}</td>}
                      <td data-label="Durum">
                        {c.isPublished ? <span className="pill">Yayında</span> : <span className="badge-draft">Taslak</span>}
                      </td>
                      <td data-label="Bölüm">{c.lessonCount}</td>
                      <td data-label="Öğrenci">
                        <button type="button" className="link-btn" aria-expanded={Boolean(st)} onClick={() => toggleStudents(c.id)}>
                          {c.enrollmentCount} öğrenci
                        </button>
                      </td>
                      <td data-label="Fiyat">{formatPrice(c.price)}</td>
                      <td className="row-actions">
                        <Link to={`/kurs/${c.id}/duzenle`} className="btn btn-ghost btn-sm">Düzenle</Link>
                        <button type="button" className="btn btn-ghost btn-sm danger-text" onClick={() => remove(c)}>Sil</button>
                      </td>
                    </tr>
                    {st && (
                      <tr className="sub-row">
                        <td colSpan={isAdmin ? 7 : 6}>
                          {st === 'loading' && <p className="muted">Öğrenciler yükleniyor…</p>}
                          {st.error && <p className="field-error">{st.error}</p>}
                          {Array.isArray(st) && st.length === 0 && <p className="muted">Bu kursa henüz kayıtlı öğrenci yok.</p>}
                          {Array.isArray(st) && st.length > 0 && (
                            <ul className="student-list">
                              {st.map((s) => (
                                <li key={s.enrollmentId} style={lineStyle(c.category)}>
                                  <span><strong>{s.fullName}</strong> <small className="muted">{s.email}</small></span>
                                  <ProgressBar value={s.progressPercent} label={`${s.fullName} ilerlemesi`} />
                                  <small>%{s.progressPercent}</small>
                                </li>
                              ))}
                            </ul>
                          )}
                        </td>
                      </tr>
                    )}
                  </Fragment>
                )
              })}
            </tbody>
          </table>
        </div>
      )}
    </section>
  )
}
