import { useEffect, useState } from 'react'
import { Link, useParams } from 'react-router-dom'
import { api } from '../api/client'
import { usePageTitle } from '../utils/usePageTitle'

const LETTERS = ['A', 'B', 'C', 'D']

/** Kurs bitirme sınavı. Geçme puanına ulaşan öğrenci sertifika kazanır. */
export default function QuizPage() {
  const { id } = useParams()
  const [quiz, setQuiz] = useState(null)
  const [answers, setAnswers] = useState({}) // soru id -> seçenek sırası
  const [result, setResult] = useState(null)
  const [error, setError] = useState('')
  const [busy, setBusy] = useState(false)

  usePageTitle(quiz && `Bitirme sınavı: ${quiz.courseTitle}`)

  useEffect(() => {
    api(`/courses/${id}/quiz`).then(setQuiz).catch((err) => setError(err.message))
  }, [id])

  if (!quiz) {
    return error ? (
      <section className="empty-state">
        <h1>Sınav açılamadı</h1>
        <p>{error}</p>
        <Link to={`/kurs/${id}`} className="btn btn-primary">Kursa dön</Link>
      </section>
    ) : <p className="status">Sınav yükleniyor…</p>
  }

  const answered = Object.keys(answers).length

  const submit = async (e) => {
    e.preventDefault()
    if (answered < quiz.questions.length) {
      setError(`Lütfen bütün soruları cevaplayın (${answered}/${quiz.questions.length}).`)
      return
    }
    setBusy(true)
    setError('')
    try {
      const body = { answers: Object.entries(answers).map(([questionId, optionIndex]) => ({ questionId: Number(questionId), optionIndex })) }
      setResult(await api(`/courses/${id}/quiz/attempts`, { method: 'POST', body }))
      window.scrollTo({ top: 0, behavior: 'smooth' })
    } catch (err) {
      setError(err.message)
    } finally {
      setBusy(false)
    }
  }

  const retry = () => {
    setResult(null)
    setAnswers({})
    window.scrollTo({ top: 0 })
  }

  return (
    <section className="quiz-page">
      <nav aria-label="Konum" className="breadcrumb">
        <Link to={`/kurs/${id}`}>{quiz.courseTitle}</Link>
      </nav>
      <h1 style={{ marginBottom: '0.75rem' }}>Bitirme sınavı</h1>
      <p className="muted" style={{ margin: '0 0 2.5rem' }}>{quiz.questions.length} soru var, geçme puanı {quiz.passScore}. İstediğiniz kadar tekrar girebilirsiniz.</p>

      {result && (
        <div className={`card quiz-result ${result.passed ? 'passed' : 'failed'}`} role="status">
          <p className="score">{result.score}</p>
          <div>
            <h2>{result.passed ? 'Tebrikler, sınavı geçtiniz!' : 'Bu sefer olmadı'}</h2>
            <p>
              {result.questionCount} sorudan {result.correctCount} tanesini doğru cevapladınız.
              {!result.passed && ' Yanlış cevaplar aşağıda işaretli; ilgili bölümlere bakıp yeniden deneyebilirsiniz.'}
            </p>
            <div className="form-actions">
              {result.passed
                ? <Link to={`/sertifika/${result.certificateCode}`} className="btn btn-primary">Sertifikayı gör</Link>
                : <button type="button" className="btn btn-primary" onClick={retry}>Tekrar dene</button>}
              <Link to={`/kurs/${id}`} className="btn btn-ghost">Kursa dön</Link>
            </div>
          </div>
        </div>
      )}

      <form onSubmit={submit} className="form-grid" noValidate>
        {quiz.questions.map((q, i) => {
          const wrong = result?.wrongQuestionIds.includes(q.id)
          return (
            <fieldset key={q.id} className={`question ${result ? (wrong ? 'wrong' : 'right') : ''}`} disabled={Boolean(result)}>
              <legend>{i + 1}. {q.text}</legend>
              {q.options.map((option, oi) => (
                <label key={LETTERS[oi]} className={answers[q.id] === oi ? 'selected' : ''}>
                  <input type="radio" name={`soru-${q.id}`} checked={answers[q.id] === oi}
                    onChange={() => setAnswers((a) => ({ ...a, [q.id]: oi }))} />
                  <span><strong>{LETTERS[oi]})</strong> {option}</span>
                </label>
              ))}
              {result && <p className={wrong ? 'field-error' : 'right-note'}>{wrong ? 'Yanlış cevap' : 'Doğru cevap'}</p>}
            </fieldset>
          )
        })}
        {error && <div className="alert alert-error" role="alert">{error}</div>}
        {!result && (
          <div className="form-actions">
            <button type="submit" className="btn btn-primary" disabled={busy}>{busy ? 'Değerlendiriliyor…' : 'Sınavı bitir'}</button>
            <span className="muted">{answered}/{quiz.questions.length} cevaplandı</span>
          </div>
        )}
      </form>
    </section>
  )
}
