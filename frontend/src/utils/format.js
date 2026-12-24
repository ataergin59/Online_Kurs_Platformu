export const LEVELS = {
  Beginner: 'Başlangıç',
  Intermediate: 'Orta',
  Advanced: 'İleri',
}

/** Cümle içinde: "başlangıç seviyesi", "orta seviye" */
export const levelPhrase = (level) => (level === 'Beginner' ? 'başlangıç seviyesi' : `${LEVELS[level].toLocaleLowerCase('tr')} seviye`)

export const ROLES = {
  Admin: 'Yönetici',
  Instructor: 'Eğitmen',
  Student: 'Öğrenci',
}

const currency = new Intl.NumberFormat('tr-TR', { style: 'currency', currency: 'TRY' })
export const formatPrice = (price) => (Number(price) === 0 ? 'Ücretsiz' : currency.format(price))

export const formatDate = (iso) =>
  new Date(iso).toLocaleDateString('tr-TR', { day: 'numeric', month: 'long', year: 'numeric' })

export const formatMinutes = (min) => {
  const h = Math.floor(min / 60)
  const m = min % 60
  return h ? `${h} sa ${m ? `${m} dk` : ''}`.trim() : `${m} dk`
}
