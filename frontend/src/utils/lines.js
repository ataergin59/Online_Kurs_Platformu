// Her kategori bir metro hattıdır: sabit bir rengi ve adından türeyen bir kodu vardır.

/** Bilinen kategorilerin renkleri. "on", rengin üzerine yazılan yazının rengidir. */
const KNOWN = {
  'Yazılım': { color: '#d6001c', on: '#ffffff' },
  'Veri Bilimi': { color: '#007a3d', on: '#ffffff' },
  'Tasarım': { color: '#f59ac0', on: '#000000' },
  'Veritabanı': { color: '#0b4fd0', on: '#ffffff' },
  'Siber Güvenlik': { color: '#6a2c91', on: '#ffffff' },
  'Bulut ve DevOps': { color: '#00b3a6', on: '#000000' },
  'Pazarlama': { color: '#ff7a00', on: '#000000' },
  'Kişisel Gelişim': { color: '#ffc800', on: '#000000' },
  'Yabancı Dil': { color: '#58b7f0', on: '#000000' },
}
export const KNOWN_CATEGORIES = Object.keys(KNOWN)

/** Eğitmenlerin açtığı yeni kategoriler için yedek renkler. */
const SPARE = [
  { color: '#8a4b1f', on: '#ffffff' },
  { color: '#5c6670', on: '#ffffff' },
  { color: '#a3c614', on: '#000000' },
  { color: '#a0005a', on: '#ffffff' },
  { color: '#0f6b78', on: '#ffffff' },
]
export const ALL_COLORS = [...Object.values(KNOWN), ...SPARE]

const key = (category) => (category ?? '').trim().toLocaleLowerCase('tr')
const byKey = new Map(Object.entries(KNOWN).map(([name, c]) => [key(name), c]))

/** "Bulut ve DevOps" → "BD", "Tasarım" → "T" */
export function lineCode(category) {
  const words = key(category).split(/[^\p{L}\p{N}]+/u).filter((w) => w && w !== 've')
  return words.slice(0, 2).map((w) => [...w][0].toLocaleUpperCase('tr')).join('') || '?'
}

/** Kategorinin hattı: { name, code, color, on }. Aynı kategori her zaman aynı rengi alır. */
export function lineOf(category) {
  const name = (category ?? '').trim()
  const known = byKey.get(key(name))
  const hash = [...key(name)].reduce((h, c) => (h * 31 + c.codePointAt(0)) >>> 0, 7)
  return { name, code: lineCode(name), ...(known ?? SPARE[hash % SPARE.length]) }
}

/** Hattın renklerini CSS değişkeni olarak verir; bileşenler --line, --on-line ve --line-pale kullanır. */
export const lineStyle = (category) => {
  const { color, on } = lineOf(category)
  return { '--line': color, '--on-line': on, '--line-pale': `color-mix(in srgb, ${color} 26%, #fff)` }
}
