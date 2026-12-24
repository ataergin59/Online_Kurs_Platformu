import { useEffect, useState } from 'react'
import { Link, useParams } from 'react-router-dom'
import { api } from '../api/client'
import { Logo } from '../components/Icons'
import { LineName, RouteStrip } from '../components/Line'
import { formatDate, formatMinutes } from '../utils/format'
import { usePageTitle } from '../utils/usePageTitle'

const STOPS = 6 // süs çizgisindeki durak sayısı

/** Yazdırılabilir sertifika. Koda sahip herkes açıp doğrulayabilir. */
export default function CertificatePage() {
  const { code } = useParams()
  const [certificate, setCertificate] = useState(null)
  const [error, setError] = useState(null)

  useEffect(() => {
    api(`/certificates/${encodeURIComponent(code)}`).then(setCertificate).catch(setError)
  }, [code])

  usePageTitle(certificate && `Sertifika: ${certificate.courseTitle}`)

  if (error) {
    return (
      <section className="empty-state">
        <h1>{error.status === 404 ? 'Sertifika bulunamadı' : 'Sertifika açılamadı'}</h1>
        <p>{error.status === 404 ? `"${code}" koduyla verilmiş bir sertifika yok.` : error.message}</p>
        <Link to="/" className="btn btn-primary">Kurslara dön</Link>
      </section>
    )
  }
  if (!certificate) return <p className="status">Sertifika yükleniyor…</p>

  return (
    <section className="certificate-page">
      <div className="page-head no-print">
        <p className="muted">Bu sertifika Online Kurs Platformu tarafından doğrulanmıştır.</p>
        <button type="button" className="btn btn-primary" onClick={() => window.print()}>Yazdır / PDF kaydet</button>
      </div>
      <article className="certificate">
        <div className="certificate-top">
          <span className="certificate-brand"><Logo /> Online Kurs Platformu</span>
          {certificate.category && <LineName category={certificate.category} />}
        </div>
        <RouteStrip large category={certificate.category} total={STOPS} completed={STOPS} />
        <h1>Başarı sertifikası</h1>
        <p className="certificate-name">{certificate.studentName}</p>
        <p className="certificate-text">
          {formatMinutes(certificate.totalMinutes)} süreli <strong>{certificate.courseTitle}</strong> kursunun bütün bölümlerini
          tamamlamış ve bitirme sınavını <strong>{certificate.score}</strong> puanla geçmiştir.
        </p>
        <dl>
          <div><dt>Eğitmen</dt><dd>{certificate.instructorName}</dd></div>
          <div><dt>Tarih</dt><dd>{formatDate(certificate.issuedAt)}</dd></div>
          <div><dt>Doğrulama kodu</dt><dd>{certificate.code}</dd></div>
        </dl>
      </article>
    </section>
  )
}
