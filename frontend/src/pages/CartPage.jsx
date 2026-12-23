import { useState } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { useCart } from '../cart/useCart'
import { formatPrice } from '../utils/format'

export default function CartPage() {
  const { cart, error: loadError, remove, checkout } = useCart()
  const navigate = useNavigate()
  const [error, setError] = useState('')
  const [busy, setBusy] = useState(false)

  const run = async (action) => {
    setBusy(true)
    setError('')
    try {
      await action()
    } catch (err) {
      setError(err.message)
    } finally {
      setBusy(false)
    }
  }

  const buy = () => run(async () => {
    const order = await checkout()
    navigate('/siparislerim', { state: { newOrderId: order.id } })
  })

  if (!cart && !loadError) return <p className="status">Sepet yükleniyor…</p>

  return (
    <section>
      <div className="page-head">
        <h1>Sepetim</h1>
        <Link to="/siparislerim" className="btn btn-ghost">Geçmiş siparişler</Link>
      </div>
      {(error || loadError) && <div className="alert alert-error" role="alert">{error || loadError}</div>}

      {cart?.items.length === 0 && (
        <div className="empty-state card">
          <h2>Sepetiniz boş</h2>
          <p>Ücretli kursları sepete ekleyip birlikte satın alabilirsiniz.</p>
          <Link to="/" className="btn btn-primary">Kursları keşfet</Link>
        </div>
      )}

      {cart?.items.length > 0 && (
        <div className="detail-layout">
          <ul className="card cart-list">
            {cart.items.map((item) => (
              <li key={item.courseId}>
                <div>
                  <Link to={`/kurs/${item.courseId}`} className="strong-link">{item.title}</Link>
                  <span className="muted block">{item.category} · {item.instructorName}</span>
                </div>
                <strong>{formatPrice(item.price)}</strong>
                <button type="button" className="btn btn-ghost btn-sm danger-text" disabled={busy}
                  onClick={() => run(() => remove(item.courseId))}>Çıkar<span className="sr-only">: {item.title}</span></button>
              </li>
            ))}
          </ul>
          <aside className="card detail-side cart-side" aria-label="Sipariş özeti">
            <dl className="summary">
              <div><dt>Kurs sayısı</dt><dd>{cart.items.length}</dd></div>
              <div><dt>Toplam</dt><dd className="price">{formatPrice(cart.total)}</dd></div>
            </dl>
            <button type="button" className="btn btn-primary btn-block" disabled={busy} onClick={buy}>
              {busy ? 'İşleniyor…' : 'Satın Al'}
            </button>
            <p className="field-hint">Bu bir demo satın almadır: kart bilgisi istenmez, para çekilmez. Kurslar hesabınıza hemen eklenir.</p>
          </aside>
        </div>
      )}
    </section>
  )
}
