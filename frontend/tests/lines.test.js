import assert from 'node:assert/strict'
import { test } from 'node:test'
import { ALL_COLORS, KNOWN_CATEGORIES, lineCode, lineOf } from '../src/utils/lines.js'
import { groupIntoLines, layoutNetwork, MAP } from '../src/utils/network.js'

const luminance = (hex) => {
  const [r, g, b] = [1, 3, 5].map((i) => parseInt(hex.slice(i, i + 2), 16) / 255)
    .map((c) => (c <= 0.03928 ? c / 12.92 : ((c + 0.055) / 1.055) ** 2.4))
  return 0.2126 * r + 0.7152 * g + 0.0722 * b
}
const contrast = (a, b) => {
  const [hi, lo] = [luminance(a), luminance(b)].sort((x, y) => y - x)
  return (hi + 0.05) / (lo + 0.05)
}

test('hat kodu kategorinin baş harfleridir, "ve" sayılmaz', () => {
  assert.equal(lineCode('Bulut ve DevOps'), 'BD')
  assert.equal(lineCode('Tasarım'), 'T')
  assert.equal(lineCode('iş analizi'), 'İA')
  assert.equal(lineCode(''), '?')
  assert.equal(new Set(KNOWN_CATEGORIES.map(lineCode)).size, KNOWN_CATEGORIES.length)
})

test('hat rengi büyük-küçük harften etkilenmez, bilinmeyen kategoride sabittir', () => {
  assert.equal(lineOf(' yazılım ').color, lineOf('Yazılım').color)
  assert.equal(lineOf('Müzik').color, lineOf('müzik').color)
  assert.ok(lineOf(undefined).color)
})

test('hat üzerindeki yazı okunur (en az 4,5:1)', () => {
  for (const { color, on } of ALL_COLORS) assert.ok(contrast(color, on) >= 4.5, `${color}: ${contrast(color, on).toFixed(2)}`)
})

const courses = (counts) => Object.entries(counts).flatMap(([category, n]) => Array.from({ length: n }, (_, i) => ({ id: `${category}${i}`, category })))

test('en uzun hat üsttedir ve duraklar haritanın içinde kalır', () => {
  const lines = groupIntoLines(courses({ A: 1, B: 25, C: 3 }))
  assert.deepEqual(lines.map((l) => l.category), ['B', 'C', 'A'])
  const { tracks } = layoutNetwork(lines)
  assert.equal(tracks[0].stops.length, MAP.maxStops)
  assert.equal(tracks[0].courses.length, 25)
  for (const t of tracks) for (const s of t.stops) assert.ok(s.x > MAP.splitX && s.x <= MAP.end)
})

test('hatlar kesişmez: alttaki hat demetten daha önce ayrılır', () => {
  const { tracks } = layoutNetwork(groupIntoLines(courses({ A: 1, B: 1, C: 1, D: 1 })))
  const turns = tracks.map((t) => Number(/H(-?[\d.]+)L/.exec(t.path)[1]))
  assert.deepEqual(turns, [...turns].sort((a, b) => b - a))
})

test('tek kurs ve boş liste hata vermez', () => {
  assert.ok(!layoutNetwork(groupIntoLines(courses({ A: 1 }))).tracks[0].path.includes('NaN'))
  assert.deepEqual(layoutNetwork([]).tracks, [])
})
