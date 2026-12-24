const number = new Intl.NumberFormat('tr-TR', { minimumFractionDigits: 1, maximumFractionDigits: 1 })

/** Ortalama puan ve değerlendirme sayısı. */
export default function Rating({ average, count }) {
  if (!count) return <span className="rating muted">Henüz puanlanmadı</span>
  return (
    <span className="rating">
      <Stars value={average} />
      <strong>{number.format(average)}</strong>
      <span className="muted">({count})<span className="sr-only"> değerlendirme</span></span>
    </span>
  )
}

export function Stars({ value }) {
  const full = Math.round(value)
  return (
    <span className="stars" role="img" aria-label={`5 üzerinden ${number.format(value)} puan`}>
      {'★'.repeat(full)}<span className="stars-empty">{'★'.repeat(5 - full)}</span>
    </span>
  )
}
