import { Link } from 'react-router-dom'
import { usePageTitle } from '../utils/usePageTitle'

export default function NotFoundPage() {
  usePageTitle('Sayfa bulunamadı')
  return (
    <section className="empty-state">
      <h1>Bu hatta böyle bir durak yok</h1>
      <p>Aradığınız sayfa taşınmış ya da hiç var olmamış olabilir.</p>
      <Link to="/" className="btn btn-primary">Kurslara dön</Link>
    </section>
  )
}
