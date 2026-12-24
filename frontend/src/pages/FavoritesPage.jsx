import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { api } from '../api/client'
import CourseCard from '../components/CourseCard'
import { usePageTitle } from '../utils/usePageTitle'

export default function FavoritesPage() {
  const [courses, setCourses] = useState(null)
  const [error, setError] = useState('')

  usePageTitle('Favorilerim')
  useEffect(() => { api('/favorites').then(setCourses).catch((err) => setError(err.message)) }, [])

  return (
    <section>
      <div className="page-head"><h1>Favorilerim</h1></div>
      {error && <div className="alert alert-error" role="alert">{error}</div>}
      {!courses && !error && <p className="status">Yükleniyor…</p>}
      {courses?.length === 0 && (
        <div className="empty-state">
          <h2>Henüz favoriniz yok</h2>
          <p>Kurs sayfasındaki “Favorilere ekle” düğmesiyle kursları burada toplayabilirsiniz.</p>
          <Link to="/" className="btn btn-primary">Kursları keşfet</Link>
        </div>
      )}
      {courses?.length > 0 && (
        <ul className="course-grid">{courses.map((c) => <li key={c.id}><CourseCard course={c} /></li>)}</ul>
      )}
    </section>
  )
}
