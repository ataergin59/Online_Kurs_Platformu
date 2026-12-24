import { useCallback, useEffect, useRef, useState } from 'react'
import { useLocation } from 'react-router-dom'
import { api } from '../api/client'
import { useAuth } from '../auth/useAuth'
import { formatDate } from '../utils/format'
import FormField from './FormField'

/** Dersin altındaki soru-cevap. Kayıtlı öğrenci sorar, kursun eğitmeni veya yönetici yanıtlar. */
export default function QuestionSection({ courseId, lessonId, canAsk, canAnswer }) {
  const { user } = useAuth()
  const { hash } = useLocation()
  const base = `/courses/${courseId}/lessons/${lessonId}/questions`
  const [questions, setQuestions] = useState(null)
  const [error, setError] = useState('')
  const [answering, setAnswering] = useState(null) // yanıtlanan sorunun id'si
  const sectionRef = useRef(null)
  const loaded = questions !== null

  const load = useCallback(
    () => api(base).then((list) => { setQuestions(list); setError('') }).catch((err) => setError(err.message)),
    [base],
  )
  useEffect(() => { load() }, [load])

  // Eğitmen panelindeki "Yanıtla" bağlantısı doğrudan sorulara gelir.
  useEffect(() => { if (loaded && hash === '#sorular') sectionRef.current?.scrollIntoView() }, [loaded, hash])

  const ask = async (text) => {
    await api(base, { method: 'POST', body: { text } })
    await load()
  }
  const answer = async (id, text) => {
    await api(`${base}/${id}/answer`, { method: 'PUT', body: { text } })
    setAnswering(null)
    await load()
  }
  const remove = async (id) => {
    if (!window.confirm('Soru ve varsa yanıtı silinsin mi?')) return
    try {
      await api(`${base}/${id}`, { method: 'DELETE' })
      await load()
    } catch (err) {
      setError(err.message)
    }
  }

  return (
    <section id="sorular" ref={sectionRef} className="questions" aria-labelledby="sorular-baslik">
      <h2 id="sorular-baslik">Sorular</h2>
      {error && <div className="alert alert-error" role="alert">{error}</div>}
      {canAsk && <TextForm label="Bu bölümle ilgili sorunuz" submitLabel="Soruyu gönder" minLength={5} maxLength={1000} onSubmit={ask} />}
      {!loaded && !error && <p className="muted">Sorular yükleniyor…</p>}
      {loaded && questions.length === 0 && (
        <p className="muted">{canAsk ? 'Henüz soru yok. İlk soruyu siz sorun; eğitmen burada yanıtlar.' : 'Bu bölümde henüz soru yok.'}</p>
      )}
      <ul className="question-list">
        {questions?.map((q) => (
          <li key={q.id}>
            <div className="review-head"><strong>{q.studentName}</strong><span className="muted">{formatDate(q.createdAt)}</span></div>
            <p className="description question-text">{q.text}</p>
            {q.answer && answering !== q.id && (
              <div className="answer">
                <div className="review-head"><strong>Eğitmenin yanıtı</strong><span className="muted">{formatDate(q.answeredAt)}</span></div>
                <p className="description">{q.answer}</p>
              </div>
            )}
            {answering === q.id ? (
              <TextForm className="answer-form" label="Yanıtınız" submitLabel="Yanıtı kaydet" initial={q.answer ?? ''} minLength={2} maxLength={2000}
                onSubmit={(text) => answer(q.id, text)} onCancel={() => setAnswering(null)} />
            ) : (
              <div className="form-actions">
                {canAnswer && <button type="button" className="link-btn" onClick={() => setAnswering(q.id)}>{q.answer ? 'Yanıtı düzenle' : 'Yanıtla'}</button>}
                {(canAnswer || q.userId === user?.id) && <button type="button" className="link-btn danger-text" onClick={() => remove(q.id)}>Sil</button>}
                {!q.answer && !canAnswer && <span className="muted">Yanıt bekliyor</span>}
              </div>
            )}
          </li>
        ))}
      </ul>
    </section>
  )
}

function TextForm({ label, submitLabel, initial = '', minLength, maxLength, onSubmit, onCancel, className = '' }) {
  const [text, setText] = useState(initial)
  const [error, setError] = useState('')
  const [busy, setBusy] = useState(false)

  const submit = async (e) => {
    e.preventDefault()
    const value = text.trim()
    if (value.length < minLength) {
      setError(`En az ${minLength} karakter yazın.`)
      return
    }
    setBusy(true)
    setError('')
    try {
      await onSubmit(value)
      setText('')
    } catch (err) {
      setError(err.fieldErrors?.text?.join(' ') ?? err.message)
    } finally {
      setBusy(false)
    }
  }

  return (
    <form className={`form-grid ${className}`} onSubmit={submit} noValidate>
      <FormField label={label} as="textarea" value={text} maxLength={maxLength} error={error} onChange={(e) => setText(e.target.value)} />
      <div className="form-actions">
        <button type="submit" className="btn btn-primary" disabled={busy}>{busy ? 'Gönderiliyor…' : submitLabel}</button>
        {onCancel && <button type="button" className="btn btn-ghost" onClick={onCancel}>Vazgeç</button>}
      </div>
    </form>
  )
}
