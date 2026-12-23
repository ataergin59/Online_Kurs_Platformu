import { useCallback, useEffect, useState } from 'react'
import { api } from '../api/client'
import { useAuth } from '../auth/useAuth'
import { formatDate } from '../utils/format'
import FormField from './FormField'
import { Stars } from './Rating'

const LABELS = { 1: 'Çok kötü', 2: 'Kötü', 3: 'Orta', 4: 'İyi', 5: 'Çok iyi' }

/** Kurs değerlendirmeleri. Kayıtlı öğrenci puan verebilir, kendi yorumunu güncelleyip silebilir. */
export default function ReviewSection({ courseId, canReview, onChange }) {
  const { user, isAdmin } = useAuth()
  const [reviews, setReviews] = useState(null)
  const [error, setError] = useState('')
  const [editing, setEditing] = useState(false)

  const load = useCallback(
    () => api(`/courses/${courseId}/reviews`).then(setReviews).catch((err) => setError(err.message)),
    [courseId],
  )
  useEffect(() => { load() }, [load])

  const mine = reviews?.find((r) => r.userId === user?.id)

  const refresh = async () => {
    setEditing(false)
    await load()
    onChange?.()
  }

  const remove = async (review) => {
    if (!window.confirm('Değerlendirme silinsin mi?')) return
    try {
      await api(`/courses/${courseId}/reviews/${review.id}`, { method: 'DELETE' })
      await refresh()
    } catch (err) {
      setError(err.message)
    }
  }

  return (
    <section aria-labelledby="degerlendirmeler">
      <h2 id="degerlendirmeler">Değerlendirmeler</h2>
      {error && <div className="alert alert-error" role="alert">{error}</div>}
      {canReview && reviews && (!mine || editing) && (
        <ReviewForm key={mine?.id ?? 'yeni'} courseId={courseId} initial={mine} onSaved={refresh} onCancel={editing ? () => setEditing(false) : null} />
      )}
      {!reviews && !error && <p className="muted">Yükleniyor…</p>}
      {reviews?.length === 0 && <p className="muted">Bu kurs için henüz değerlendirme yok.</p>}
      {reviews?.length > 0 && (
        <ul className="review-list">
          {reviews.map((r) => (
            <li key={r.id}>
              <div className="review-head">
                <strong>{r.fullName}</strong>
                <Stars value={r.rating} />
                <span className="muted">{formatDate(r.createdAt)}</span>
              </div>
              {r.comment && <p className="description">{r.comment}</p>}
              {(r.userId === user?.id || isAdmin) && (
                <div className="form-actions">
                  {r.userId === user?.id && canReview && !editing && (
                    <button type="button" className="link-btn" onClick={() => setEditing(true)}>Düzenle</button>
                  )}
                  <button type="button" className="link-btn danger-text" onClick={() => remove(r)}>Sil</button>
                </div>
              )}
            </li>
          ))}
        </ul>
      )}
    </section>
  )
}

function ReviewForm({ courseId, initial, onSaved, onCancel }) {
  const [rating, setRating] = useState(initial?.rating ?? 0)
  const [comment, setComment] = useState(initial?.comment ?? '')
  const [error, setError] = useState('')
  const [busy, setBusy] = useState(false)

  const submit = async (e) => {
    e.preventDefault()
    if (!rating) {
      setError('Lütfen bir puan seçin.')
      return
    }
    setBusy(true)
    setError('')
    try {
      await api(`/courses/${courseId}/reviews/me`, { method: 'PUT', body: { rating, comment: comment.trim() } })
      await onSaved()
    } catch (err) {
      setError(err.message)
      setBusy(false)
    }
  }

  return (
    <form className="card form-grid review-form" onSubmit={submit} noValidate>
      <fieldset className="star-picker">
        <legend>Puanınız{rating > 0 && <span className="muted"> · {LABELS[rating]}</span>}</legend>
        {[1, 2, 3, 4, 5].map((n) => (
          <label key={n} className={n <= rating ? 'on' : ''}>
            <input type="radio" name="puan" value={n} checked={rating === n} onChange={() => setRating(n)} />
            <span aria-hidden="true">★</span>
            <span className="sr-only">{n} puan, {LABELS[n]}</span>
          </label>
        ))}
      </fieldset>
      <FormField label="Yorumunuz (isteğe bağlı)" as="textarea" value={comment} maxLength={1000} onChange={(e) => setComment(e.target.value)} />
      {error && <p className="field-error" role="alert">{error}</p>}
      <div className="form-actions">
        <button type="submit" className="btn btn-primary" disabled={busy}>{busy ? 'Kaydediliyor…' : 'Değerlendirmeyi Kaydet'}</button>
        {onCancel && <button type="button" className="btn btn-ghost" onClick={onCancel}>Vazgeç</button>}
      </div>
    </form>
  )
}
