import { Link } from 'react-router-dom'
import { formatPrice, LEVELS } from '../utils/format'
import Rating from './Rating'

export default function CourseCard({ course }) {
  return (
    <article className="course-card">
      <div className="course-card-top">
        <span className="tag">{course.category}</span>
        <span className={`level level-${course.level.toLowerCase()}`}>{LEVELS[course.level]}</span>
      </div>
      <h3>
        <Link to={`/kurs/${course.id}`} className="stretched">{course.title}</Link>
      </h3>
      <p className="course-instructor">{course.instructorName}</p>
      <Rating average={course.averageRating} count={course.reviewCount} />
      <dl className="course-meta">
        <div><dt>Bölüm</dt><dd>{course.lessonCount}</dd></div>
        <div><dt>Öğrenci</dt><dd>{course.enrollmentCount}</dd></div>
      </dl>
      <div className="course-card-bottom">
        <strong className="price">{formatPrice(course.price)}</strong>
        {!course.isPublished && <span className="badge-draft">Taslak</span>}
      </div>
    </article>
  )
}
