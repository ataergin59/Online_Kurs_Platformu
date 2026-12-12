/** Sayfa numaraları; çok sayfa varsa aradaki sayfaları "…" ile kısaltır. */
function pageList(current, total) {
  const pages = new Set([1, total, current - 1, current, current + 1])
  const sorted = [...pages].filter((p) => p >= 1 && p <= total).sort((a, b) => a - b)
  const out = []
  sorted.forEach((p, i) => {
    if (i > 0 && p - sorted[i - 1] > 1) out.push('…' + p)
    out.push(p)
  })
  return out
}

export default function Pagination({ page, totalPages, onChange }) {
  if (totalPages <= 1) return null

  return (
    <nav className="pagination" aria-label="Sayfalama">
      <button type="button" className="btn btn-ghost" disabled={page <= 1} onClick={() => onChange(page - 1)}>
        ‹ Önceki
      </button>
      <ol>
        {pageList(page, totalPages).map((p) =>
          typeof p === 'string' ? (
            <li key={p} aria-hidden="true" className="gap">…</li>
          ) : (
            <li key={p}>
              <button
                type="button"
                className={p === page ? 'current' : ''}
                aria-current={p === page ? 'page' : undefined}
                aria-label={`Sayfa ${p}`}
                onClick={() => onChange(p)}
              >
                {p}
              </button>
            </li>
          ),
        )}
      </ol>
      <button type="button" className="btn btn-ghost" disabled={page >= totalPages} onClick={() => onChange(page + 1)}>
        Sonraki ›
      </button>
    </nav>
  )
}
