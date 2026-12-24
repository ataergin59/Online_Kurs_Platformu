import { useEffect, useState } from 'react'
import { Link, useParams } from 'react-router-dom'
import { api } from '../api/client'
import { useAuth } from '../auth/useAuth'
import CourseCard from '../components/CourseCard'
import { usePageTitle } from '../utils/usePageTitle'

/** Herkese açık eğitmen sayfası. */
export default function InstructorPage() {
  const { id } = useParams()
  const { user } = useAuth()
  const [instructor, setInstructor] = useState(null)
  const [error, setError] = useState('')

  useEffect(() => { api(`/instructors/${id}`).then(setInstructor).catch((err) => setError(err.message)) }, [id])

  usePageTitle(instructor?.fullName)

  if (error) {
    return (
      <section className="empty-state">
        <h1>Eğitmen bulunamadı</h1>
        <p>{error}</p>
        <Link to="/" className="btn btn-primary">Kurslara dön</Link>
      </section>
    )
  }
  if (!instructor) return <p className="status">Yükleniyor…</p>

  const initials = instructor.fullName.split(' ').map((w) => w[0]).slice(0, 2).join('')
  return (
    <section>
      <header className="instructor-head">
        <span className="avatar" aria-hidden="true">{initials}</span>
        <div>
          <h1>{instructor.fullName}</h1>
          {instructor.title && <p className="muted">{instructor.title}</p>}
          {instructor.expertise && <p><strong>Uzmanlık:</strong> {instructor.expertise}</p>}
          <p className="description lead">{instructor.bio || 'Eğitmen henüz tanıtım yazısı eklememiş.'}</p>
          {user?.instructorId === instructor.id && <Link to="/profilim" className="btn btn-ghost btn-sm">Profili düzenle</Link>}
        </div>
      </header>
      <h2>Kursları</h2>
      {instructor.courses.length === 0
        ? <p className="muted">Yayınlanmış kursu yok.</p>
        : <ul className="course-grid">{instructor.courses.map((c) => <li key={c.id}><CourseCard course={c} /></li>)}</ul>}
    </section>
  )
}
