import { Link } from 'react-router-dom'
import { formatPrice, levelPhrase } from '../utils/format'
import { LineName, RouteStrip } from './Line'
import Rating from './Rating'

/** Listedeki kurs: üstte bölüm sayısı kadar durağı olan hat, altında bilgiler. */
export default function CourseCard({ course }) {
  return (
    <article className="course-card">
      <RouteStrip category={course.category} total={course.lessonCount} />
      <div className="course-card-head">
        <LineName category={course.category} />
        {!course.isPublished && <span className="badge-draft">Taslak</span>}
      </div>
      <h3><Link to={`/kurs/${course.id}`} className="stretched">{course.title}</Link></h3>
      <p>{course.instructorName}</p>
      <p>{course.lessonCount} bölüm, {levelPhrase(course.level)}</p>
      <div className="course-card-bottom">
        <strong className="price">{formatPrice(course.price)}</strong>
        <Rating average={course.averageRating} count={course.reviewCount} />
      </div>
    </article>
  )
}
