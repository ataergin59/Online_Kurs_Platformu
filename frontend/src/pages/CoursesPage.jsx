import { useEffect, useState } from 'react'
import { useSearchParams } from 'react-router-dom'
import { api } from '../api/client'
import CourseCard from '../components/CourseCard'
import Pagination from '../components/Pagination'
import { LEVELS } from '../utils/format'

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

export default function CoursesPage() {
  const [params, setParams] = useSearchParams()
  // Son tamamlanan isteğin sonucu; hangi sorguya ait olduğu "key" ile tutulur.
  const [fetched, setFetched] = useState({ key: null, data: null, error: '' })
  const [categories, setCategories] = useState([])

  const filters = {
    search: params.get('search') ?? '',
    category: params.get('category') ?? '',
    level: params.get('level') ?? '',
    maxPrice: params.get('maxPrice') ?? '',
    sort: params.get('sort') ?? 'newest',
    page: Number(params.get('page')) || 1,
  }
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
    api('/courses/categories').then(setCategories).catch(() => setCategories([]))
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

  const clearAll = () => setParams(new URLSearchParams())
  const hasFilters = filters.search || filters.category || filters.level || filters.maxPrice

  return (
    <>
      <section className="hero">
        <h1>Öğrenmeye bugün başlayın</h1>
        <p>Yazılımdan tasarıma, siber güvenlikten yabancı dile kurslar. Bölümleri tamamlayın, sınavı geçin, sertifikanızı alın.</p>
      </section>

      <section aria-labelledby="filtre-baslik" className="filters card">
        <h2 id="filtre-baslik" className="sr-only">Kurs arama ve filtreleme</h2>
        <form role="search" onSubmit={(e) => { e.preventDefault(); setFilter('search', searchText.trim()) }}>
          <div className="field filter-search">
            <label htmlFor="arama">Kurs ara</label>
            <input id="arama" type="search" placeholder="Başlık veya açıklamada ara…"
              value={searchText} maxLength={100} onChange={(e) => setSearchText(e.target.value)} />
          </div>
          <div className="field">
            <label htmlFor="kategori">Kategori</label>
            <select id="kategori" value={filters.category} onChange={(e) => setFilter('category', e.target.value)}>
              <option value="">Tümü</option>
              {categories.map((c) => <option key={c} value={c}>{c}</option>)}
            </select>
          </div>
          <div className="field">
            <label htmlFor="seviye">Seviye</label>
            <select id="seviye" value={filters.level} onChange={(e) => setFilter('level', e.target.value)}>
              <option value="">Tümü</option>
              {Object.entries(LEVELS).map(([v, l]) => <option key={v} value={v}>{l}</option>)}
            </select>
          </div>
          <div className="field">
            <label htmlFor="fiyat">En yüksek fiyat</label>
            <select id="fiyat" value={filters.maxPrice} onChange={(e) => setFilter('maxPrice', e.target.value)}>
              <option value="">Fark etmez</option>
              <option value="0">Yalnızca ücretsiz</option>
              <option value="200">200 ₺ ve altı</option>
              <option value="300">300 ₺ ve altı</option>
              <option value="400">400 ₺ ve altı</option>
            </select>
          </div>
          <div className="field">
            <label htmlFor="sirala">Sırala</label>
            <select id="sirala" value={filters.sort} onChange={(e) => setFilter('sort', e.target.value)}>
              {Object.entries(SORTS).map(([v, l]) => <option key={v} value={v}>{l}</option>)}
            </select>
          </div>
        </form>
      </section>

      <section aria-live="polite" aria-busy={loading}>
        <div className="list-head">
          <p className="muted">
            {result ? `${result.totalCount} kurs bulundu` : ' '}
          </p>
          {hasFilters && <button type="button" className="btn btn-ghost" onClick={clearAll}>Filtreleri temizle</button>}
        </div>

        {error && !loading && <div className="alert alert-error" role="alert">{error}</div>}
        {loading && !result && <p className="status">Kurslar yükleniyor…</p>}

        {result && result.items.length === 0 && !loading && (
          <div className="empty-state">
            <h2>Sonuç bulunamadı</h2>
            <p>Aramanızı veya filtrelerinizi değiştirmeyi deneyin.</p>
          </div>
        )}

        {result && result.items.length > 0 && (
          <ul className={`course-grid ${loading ? 'is-loading' : ''}`}>
            {result.items.map((c) => <li key={c.id}><CourseCard course={c} /></li>)}
          </ul>
        )}

        {result && (
          <Pagination page={result.page} totalPages={result.totalPages}
            onChange={(p) => { setFilter('page', p); window.scrollTo({ top: 0, behavior: 'smooth' }) }} />
        )}
      </section>
    </>
  )
}
