import { Fragment, useCallback, useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { api } from '../api/client'
import { useAuth } from '../auth/useAuth'
import { formatDate, formatPrice, LEVELS } from '../utils/format'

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
          <h1>{isAdmin ? 'Tüm Kurslar' : 'Kurslarım'}</h1>
          <p className="muted">{isAdmin ? 'Yönetici olarak tüm kursları düzenleyebilir veya silebilirsiniz.' : 'Oluşturduğunuz kurslar; taslaklar yalnızca size görünür.'}</p>
        </div>
        <Link to="/kurs/yeni" className="btn btn-primary">+ Yeni Kurs</Link>
      </div>

      {error && <div className="alert alert-error" role="alert">{error}</div>}
      {!courses && !error && <p className="status">Yükleniyor…</p>}
      {courses && courses.length === 0 && (
        <div className="empty-state card">
          <h2>Henüz kursunuz yok</h2>
          <p>İlk kursunuzu oluşturup bölümlerini ekleyin.</p>
          <Link to="/kurs/yeni" className="btn btn-primary">Kurs oluştur</Link>
        </div>
      )}

      {courses && courses.length > 0 && (
        <div className="table-wrap card">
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
                        <Link to={`/kurs/${c.id}`} className="strong-link">{c.title}</Link>
                        <small className="muted block">{c.category} · {LEVELS[c.level]} · {formatDate(c.createdAt)}</small>
                      </td>
                      {isAdmin && <td data-label="Eğitmen">{c.instructorName}</td>}
                      <td data-label="Durum">
                        {c.isPublished ? <span className="pill pill-ok">Yayında</span> : <span className="badge-draft">Taslak</span>}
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
                                <li key={s.enrollmentId}>
                                  <span><strong>{s.fullName}</strong> <small className="muted">{s.email}</small></span>
                                  <span className="progress" aria-label={`İlerleme %${s.progressPercent}`}>
                                    <span style={{ width: `${s.progressPercent}%` }} />
                                  </span>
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
