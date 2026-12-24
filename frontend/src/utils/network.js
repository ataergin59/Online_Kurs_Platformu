// Ana sayfadaki ağ haritasının geometrisi. Hatlar soldan yan yana girer, 45° ile sırayla ayrılır.

export const MAP = {
  width: 1200,
  bundleTop: 26,   // ilk hattın demetteki yüksekliği
  bundleGap: 13,   // demette iki hat arası
  trackTop: 74,    // ilk hattın ayrıldıktan sonraki yüksekliği
  trackGap: 58,    // ayrılmış iki hat arası
  splitX: 660,     // hatların yatay ilerlemeye başladığı x
  end: 1150,       // en uzun hattın son durağı
  maxStops: 10,    // bir hatta gösterilen en fazla durak
}

/** Kursları kategoriye göre hatlara böler; en çok kursu olan hat en üsttedir. */
export function groupIntoLines(courses) {
  const groups = new Map()
  for (const c of courses) {
    if (!groups.has(c.category)) groups.set(c.category, [])
    groups.get(c.category).push(c)
  }
  return [...groups].map(([category, items]) => ({ category, courses: items }))
    .sort((a, b) => b.courses.length - a.courses.length || a.category.localeCompare(b.category, 'tr'))
}

/** Hatların SVG yollarını ve durak konumlarını hesaplar. */
export function layoutNetwork(lines) {
  const longest = Math.max(1, ...lines.map((l) => Math.min(l.courses.length, MAP.maxStops)))
  const first = MAP.splitX + 60
  const step = Math.min(110, longest > 1 ? (MAP.end - first) / (longest - 1) : 0)

  const tracks = lines.map((line, i) => {
    const from = MAP.bundleTop + i * MAP.bundleGap
    const y = MAP.trackTop + i * MAP.trackGap
    const turn = MAP.splitX - (y - from) // 45°: yatayda da düşeyde de aynı mesafe
    const stops = line.courses.slice(0, MAP.maxStops).map((course, n) => ({ course, x: first + n * step, y }))
    const endX = stops.length ? stops[stops.length - 1].x : first
    return { ...line, y, endX, stops, path: `M-1500 ${from}H${turn}L${MAP.splitX} ${y}H${endX}` }
  })
  return { tracks, height: MAP.trackTop + Math.max(0, lines.length - 1) * MAP.trackGap + 40 }
}
