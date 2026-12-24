import { useEffect, useState } from 'react'
import { Link, useLocation } from 'react-router-dom'
import { api } from '../api/client'
import { formatDate, formatPrice } from '../utils/format'
import { usePageTitle } from '../utils/usePageTitle'

export default function OrdersPage() {
  const location = useLocation()
  const [orders, setOrders] = useState(null)
  const [error, setError] = useState('')

  usePageTitle('Siparişlerim')
  useEffect(() => { api('/orders/me').then(setOrders).catch((err) => setError(err.message)) }, [])

  return (
    <section>
      <div className="page-head">
        <h1>Siparişlerim</h1>
        <Link to="/kayitlarim" className="btn btn-ghost">Kayıtlarıma git</Link>
      </div>
      {location.state?.newOrderId && (
        <div className="alert alert-success" role="status">
          Satın alma tamamlandı, kurslar hesabınıza eklendi. <Link to="/kayitlarim">Öğrenmeye başlayın</Link>
        </div>
      )}
      {error && <div className="alert alert-error" role="alert">{error}</div>}
      {!orders && !error && <p className="status">Yükleniyor…</p>}
      {orders?.length === 0 && <div className="empty-state"><h2>Henüz siparişiniz yok</h2></div>}
      <ul className="order-list">
        {orders?.map((o) => (
          <li key={o.id} className="card">
            <div className="order-head">
              <strong>Sipariş #{o.id}</strong>
              <span className="muted">{formatDate(o.createdAt)}</span>
              <strong className="price">{formatPrice(o.total)}</strong>
            </div>
            <ul>
              {o.items.map((i, n) => (
                <li key={i.courseId ?? `silinmis-${n}`}>
                  {i.courseId ? <Link to={`/kurs/${i.courseId}`}>{i.courseTitle}</Link> : <span>{i.courseTitle} (kaldırıldı)</span>}
                  <span>{formatPrice(i.price)}</span>
                </li>
              ))}
            </ul>
          </li>
        ))}
      </ul>
    </section>
  )
}
