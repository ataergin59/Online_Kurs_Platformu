import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { api } from '../api/client'
import { formatDate } from '../utils/format'
import { lineOf, lineStyle } from '../utils/lines'

const money = new Intl.NumberFormat('tr-TR', { style: 'currency', currency: 'TRY', maximumFractionDigits: 0 })

/** Eğitmenin bütün kurslarının özeti ve cevap bekleyen sorular. */
export default function InstructorSummary() {
  const [summary, setSummary] = useState(null)
  const [error, setError] = useState('')
  useEffect(() => { api('/instructors/me/summary').then(setSummary).catch((err) => setError(err.message)) }, [])

  if (error) return <div className="alert alert-error" role="alert">Özet yüklenemedi: {error}</div>
  if (!summary) return null

  const pending = summary.pendingQuestions
  return (
    <div className="instructor-summary">
      <dl className="figures card">
        <div><dt>öğrenci</dt><dd>{summary.studentCount}</dd></div>
        <div><dt>kurs kaydı</dt><dd>{summary.enrollmentCount}</dd></div>
        <div><dt>kursu bitirenlerin oranı</dt><dd>%{summary.completionPercent}</dd></div>
        <div><dt>toplam satış</dt><dd>{money.format(summary.revenue)}</dd></div>
      </dl>
      {pending.length > 0 && (
        <section className="pending" aria-labelledby="bekleyen-sorular">
          <h2 id="bekleyen-sorular">{pending.length} soru cevabınızı bekliyor</h2>
          <ul>
            {pending.map((q) => (
              <li key={q.id} style={lineStyle(q.category)}>
                <span className="line-badge" aria-hidden="true">{lineOf(q.category).code}</span>
                <div>
                  <p><strong>{q.text}</strong></p>
                  <p className="muted">{q.studentName}, {formatDate(q.createdAt)}. {q.courseTitle}: {q.lessonTitle}</p>
                </div>
                <Link to={`/kurs/${q.courseId}/ders/${q.lessonId}#sorular`} className="btn btn-ghost btn-sm">Yanıtla</Link>
              </li>
            ))}
          </ul>
        </section>
      )}
    </div>
  )
}
