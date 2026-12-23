import { useCallback, useEffect, useState } from 'react'
import { api } from '../api/client'
import FormField from './FormField'

const EMPTY = { text: '', options: ['', '', '', ''], correctIndex: 0 }
const LETTERS = ['A', 'B', 'C', 'D']

/** Kurs düzenleme ekranında bitirme sınavı sorularını ekleme / silme. */
export default function QuizManager({ courseId }) {
  const [questions, setQuestions] = useState([])
  const [form, setForm] = useState(EMPTY)
  const [errors, setErrors] = useState({})
  const [message, setMessage] = useState('')
  const [busy, setBusy] = useState(false)

  const load = useCallback(
    () => api(`/courses/${courseId}/quiz/questions`).then(setQuestions).catch((err) => setMessage(err.message)),
    [courseId],
  )
  useEffect(() => { load() }, [load])

  const setOption = (index, value) =>
    setForm((f) => ({ ...f, options: f.options.map((o, i) => (i === index ? value : o)) }))

  const submit = async (e) => {
    e.preventDefault()
    const local = {}
    if (form.text.trim().length < 5) local.text = 'Soru en az 5 karakter olmalıdır.'
    if (form.options.some((o) => !o.trim())) local.options = 'Dört seçeneği de doldurun.'
    setErrors(local)
    setMessage('')
    if (Object.keys(local).length) return
    setBusy(true)
    try {
      await api(`/courses/${courseId}/quiz/questions`, { method: 'POST', body: form })
      setForm(EMPTY)
      await load()
    } catch (err) {
      setErrors(err.fieldErrors ?? {})
      setMessage(err.message)
    } finally {
      setBusy(false)
    }
  }

  const remove = async (q) => {
    if (!window.confirm('Bu soru silinsin mi?')) return
    try {
      await api(`/courses/${courseId}/quiz/questions/${q.id}`, { method: 'DELETE' })
      await load()
    } catch (err) {
      setMessage(err.message)
    }
  }

  return (
    <section className="card lesson-manager" aria-labelledby="sinav-yonetimi">
      <h2 id="sinav-yonetimi">Bitirme sınavı</h2>
      <p className="muted">Bölümleri tamamlayan öğrenci bu sınava girer; 70 ve üzeri puan alan sertifika kazanır.</p>
      {message && <div className="alert alert-error" role="alert">{message}</div>}
      {questions.length === 0 ? (
        <p className="muted">Henüz soru yok. Soru eklenene kadar bu kurs için sertifika verilmez.</p>
      ) : (
        <ol className="manage-list">
          {questions.map((q, i) => (
            <li key={q.id} className="question-item">
              <span className="lesson-no">{i + 1}</span>
              <span className="manage-title">{q.text} <small className="block">Doğru cevap: {LETTERS[q.correctIndex]}) {q.options[q.correctIndex]}</small></span>
              <button type="button" className="btn btn-ghost btn-sm danger-text" onClick={() => remove(q)}>Sil</button>
            </li>
          ))}
        </ol>
      )}
      <form className="form-grid lesson-form" onSubmit={submit} noValidate>
        <h3>Yeni soru ekle</h3>
        <FormField label="Soru" value={form.text} maxLength={500} error={errors.text} onChange={(e) => setForm((f) => ({ ...f, text: e.target.value }))} />
        <fieldset className="option-editor">
          <legend>Seçenekler <span className="muted">(doğru olanı işaretleyin)</span></legend>
          {form.options.map((o, i) => (
            <div key={LETTERS[i]} className="option-row">
              <input type="radio" name="dogru" aria-label={`${LETTERS[i]} seçeneği doğru`} checked={form.correctIndex === i}
                onChange={() => setForm((f) => ({ ...f, correctIndex: i }))} />
              <div className="field"><input aria-label={`${LETTERS[i]} seçeneği`} placeholder={`${LETTERS[i]} seçeneği`} value={o} maxLength={200} onChange={(e) => setOption(i, e.target.value)} /></div>
            </div>
          ))}
          {errors.options && <p className="field-error" role="alert">{errors.options}</p>}
        </fieldset>
        <div className="form-actions">
          <button type="submit" className="btn btn-primary" disabled={busy}>{busy ? 'Kaydediliyor…' : 'Soru Ekle'}</button>
        </div>
      </form>
    </section>
  )
}
