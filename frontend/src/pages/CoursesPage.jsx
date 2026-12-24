import { useEffect, useRef, useState } from 'react'
import { useSearchParams } from 'react-router-dom'
import { api } from '../api/client'
import CourseCard from '../components/CourseCard'
import NetworkMap, { Bundle } from '../components/NetworkMap'
import Pagination from '../components/Pagination'
import { LEVELS } from '../utils/format'
import { usePageTitle } from '../utils/usePageTitle'

const SORTS = {
  newest: 'En yeni',
  popular: 'En popüler',
  rating: 'En yüksek puan',
  title: 'Ada göre (A-Z)',
  price_asc: 'Fiyat (artan)',
  price_desc: 'Fiyat (azalan)',
  oldest: 'En eski',
}
const PAGE_SIZE = 9
const MAP_PAGE_SIZE = 50 // API'nin izin verdiği en büyük sayfa

/** Haritada her kurs bir durak olduğu için bütün sayfalar toplanır. */
async function fetchAllCourses() {
  const page = (n) => api('/courses', { query: { pageSize: MAP_PAGE_SIZE, sort: 'oldest', page: n } })
  const first = await page(1)
  const rest = await Promise.all(Array.from({ length: Math.max(0, first.totalPages - 1) }, (_, i) => page(i + 2)))
  return [first, ...rest].flatMap((p) => p.items)
}

export default function CoursesPage() {
  const [params, setParams] = useSearchParams()
  // Son tamamlanan isteğin sonucu; hangi sorguya ait olduğu "key" ile tutulur.
  const [fetched, setFetched] = useState({ key: null, data: null, error: '' })
  const [allCourses, setAllCourses] = useState(null)
  const [moreOpen, setMoreOpen] = useState(false)
  const listRef = useRef(null)

  const filters = {
    search: params.get('search') ?? '',
    category: params.get('category') ?? '',
    level: params.get('level') ?? '',
    maxPrice: params.get('maxPrice') ?? '',
    sort: params.get('sort') ?? 'newest',
    page: Number(params.get('page')) || 1,
  }
  usePageTitle(filters.category ? `${filters.category} kursları` : '')
  const categories = [...new Set(allCourses?.map((c) => c.category))].sort((a, b) => a.localeCompare(b, 'tr'))
  const queryKey = params.toString()
  const result = fetched.data
  const error = fetched.error
  const loading = fetched.key !== queryKey

  // Arama kutusu adres çubuğundan bağımsız yazılabilir; adres dışarıdan değişirse (geri tuşu) kutu da güncellenir.
  const [searchText, setSearchText] = useState(filters.search)
  const [syncedSearch, setSyncedSearch] = useState(filters.search)
  if (syncedSearch !== filters.search) {
    setSyncedSearch(filters.search)
    setSearchText(filters.search)
  }

  useEffect(() => {
    fetchAllCourses().then(setAllCourses).catch(() => setAllCourses([]))
  }, [])

  useEffect(() => {
    let cancelled = false
    const current = Object.fromEntries(new URLSearchParams(queryKey))
    api('/courses', { query: { pageSize: PAGE_SIZE, ...current } })
      .then((data) => { if (!cancelled) setFetched({ key: queryKey, data, error: '' }) })
      .catch((err) => { if (!cancelled) setFetched((f) => ({ ...f, key: queryKey, error: err.message })) })
    return () => { cancelled = true }
  }, [queryKey])

  // Arama kutusu: yazmayı bitirince (400 ms) adres çubuğunu güncelle.
  useEffect(() => {
    if (searchText.trim() === syncedSearch) return
    const t = setTimeout(() => {
      setParams((prev) => {
        const next = new URLSearchParams(prev)
        if (searchText.trim()) next.set('search', searchText.trim())
        else next.delete('search')
        next.delete('page')
        return next
      })
    }, 400)
    return () => clearTimeout(t)
  }, [searchText, syncedSearch, setParams])

  function setFilter(key, value) {
    const next = new URLSearchParams(params)
    if (value === '' || value === null || value === undefined) next.delete(key)
    else next.set(key, value)
    if (key !== 'page') next.delete('page')
    setParams(next)
  }

  /** Haritadaki hattın adresi; seçili hatta yeniden tıklanınca seçim kalkar. */
  const lineLink = (category) => {
    const next = new URLSearchParams(params)
    next.delete('page')
    if (filters.category === category) next.delete('category')
    else next.set('category', category)
    return { search: next.toString() }
  }
  const scrollToList = () => listRef.current?.scrollIntoView({ behavior: 'smooth' })

  const clearAll = () => setParams(new URLSearchParams())
  const hasFilters = filters.search || filters.category || filters.level || filters.maxPrice

  return (
    <>
      <section className="hero">
        <Bundle />
        <div className="hero-copy">
          <h1>Hattınızı seçin, yola çıkın.</h1>
          <p>Her kurs bir hat, her bölüm bir durak. Son durakta sınav var; geçen sertifikasını alır.</p>
        </div>
        <NetworkMap courses={allCourses} selected={filters.category} linkFor={lineLink} onSelect={scrollToList} />
      </section>

      <section ref={listRef} aria-labelledby="filtre-baslik" className="filters card">
        <h2 id="filtre-baslik" className="sr-only">Kurs arama ve filtreleme</h2>
        <form role="search" onSubmit={(e) => { e.preventDefault(); setFilter('search', searchText.trim()) }}>
          <div className="field filter-search">
            <label htmlFor="arama">Kurs ara</label>
            <input id="arama" type="search" placeholder="Başlıkta veya açıklamada ara"
              value={searchText} maxLength={100} onChange={(e) => setSearchText(e.target.value)} />
          </div>
          <button type="button" className="btn btn-ghost filter-toggle" aria-expanded={moreOpen} aria-controls="diger-filtreler"
            onClick={() => setMoreOpen((o) => !o)}>
            Filtreler
          </button>
          <div id="diger-filtreler" className={`filter-more ${moreOpen ? 'open' : ''}`}>
            <Select id="kategori" label="Kategori" value={filters.category} onChange={(v) => setFilter('category', v)}
              options={[['', 'Tümü'], ...categories.map((c) => [c, c])]} />
            <Select id="seviye" label="Seviye" value={filters.level} onChange={(v) => setFilter('level', v)}
              options={[['', 'Tümü'], ...Object.entries(LEVELS)]} />
            <Select id="fiyat" label="En yüksek fiyat" value={filters.maxPrice} onChange={(v) => setFilter('maxPrice', v)}
              options={[['', 'Fark etmez'], ['0', 'Yalnızca ücretsiz'], ['200', '200 ₺ ve altı'], ['300', '300 ₺ ve altı'], ['400', '400 ₺ ve altı']]} />
            <Select id="sirala" label="Sırala" value={filters.sort} onChange={(v) => setFilter('sort', v)} options={Object.entries(SORTS)} />
          </div>
        </form>
      </section>

      <section aria-live="polite" aria-busy={loading}>
        <div className="list-head">
          <h2>
            {filters.search ? `“${filters.search}” araması` : filters.category || 'Bütün kurslar'}
            {result && <small>{result.totalCount} kurs</small>}
          </h2>
          {hasFilters && <button type="button" className="btn btn-ghost btn-sm" onClick={clearAll}>Filtreleri temizle</button>}
        </div>

        {error && !loading && <div className="alert alert-error" role="alert">{error}</div>}
        {loading && !result && <p className="status">Kurslar yükleniyor…</p>}

        {result && result.items.length === 0 && !loading && (
          <div className="empty-state">
            <h3>Bu seçimle eşleşen kurs yok</h3>
            <p>Aramayı kısaltın ya da filtreleri temizleyin.</p>
          </div>
        )}

        {result && result.items.length > 0 && (
          <ul className={`course-grid ${loading ? 'is-loading' : ''}`}>
            {result.items.map((c) => <li key={c.id}><CourseCard course={c} /></li>)}
          </ul>
        )}

        {result && (
          <Pagination page={result.page} totalPages={result.totalPages} onChange={(p) => { setFilter('page', p); scrollToList() }} />
        )}
      </section>
    </>
  )
}

function Select({ id, label, value, options, onChange }) {
  return (
    <div className="field">
      <label htmlFor={id}>{label}</label>
      <select id={id} value={value} onChange={(e) => onChange(e.target.value)}>
        {options.map(([v, text]) => <option key={v} value={v}>{text}</option>)}
      </select>
    </div>
  )
}
