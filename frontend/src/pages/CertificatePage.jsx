import { useEffect, useState } from 'react'
import { Link, useParams } from 'react-router-dom'
import { api } from '../api/client'
import { formatDate, formatMinutes } from '../utils/format'

/** Yazdırılabilir sertifika. Koda sahip herkes açıp doğrulayabilir. */
export default function CertificatePage() {
  const { code } = useParams()
  const [certificate, setCertificate] = useState(null)
  const [error, setError] = useState(null)

  useEffect(() => {
    api(`/certificates/${encodeURIComponent(code)}`).then(setCertificate).catch(setError)
  }, [code])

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
        <p className="muted">✓ Bu sertifika Online Kurs Platformu tarafından doğrulanmıştır.</p>
        <button type="button" className="btn btn-primary" onClick={() => window.print()}>Yazdır / PDF kaydet</button>
      </div>
      <article className="certificate">
        <p className="certificate-brand"><span className="brand-mark" aria-hidden="true">ok</span> Online Kurs Platformu</p>
        <h1>Başarı Sertifikası</h1>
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
