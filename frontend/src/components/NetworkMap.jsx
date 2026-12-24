import { useState } from 'react'
import { Link } from 'react-router-dom'
import { KNOWN_CATEGORIES, lineOf, lineStyle } from '../utils/lines'
import { groupIntoLines, layoutNetwork, MAP } from '../utils/network'
import { RouteStrip } from './Line'

// Kurslar yüklenene kadar hatlar duraksız çizilir.
const PLACEHOLDER = KNOWN_CATEGORIES.map((category) => ({ category, courses: [] }))

/** Bütün kursların metro haritası. Bir hatta tıklanınca liste o kategoriye süzülür; geniş ekranda duraklar kurslara gider. */
export default function NetworkMap({ courses, selected, linkFor, onSelect }) {
  const [hovered, setHovered] = useState(null)
  const lines = courses?.length ? groupIntoLines(courses) : PLACEHOLDER
  const { tracks, height } = layoutNetwork(lines)
  const longest = Math.max(1, ...lines.map((l) => Math.min(l.courses.length, MAP.maxStops)))
  const firstX = MAP.splitX + 48
  const isOn = (category) => !selected || selected === category
  const lineLabel = (line) => `${line.category} hattı${line.courses.length ? `, ${line.courses.length} kurs` : ''}`

  return (
    <>
      <svg className="network" viewBox={`0 0 ${MAP.width} ${height}`} role="group" aria-label="Kurs hatları haritası">
        {/* Alttaki hatlar önce ayrılır; demette üst üste binmemesi için sondan başa çizilir. */}
        {[...tracks].reverse().map((t) => {
          const { code } = lineOf(t.category)
          const stop = t.stops.find((s) => s.course.id === hovered)
          return (
            <g key={t.category} style={lineStyle(t.category)} className={isOn(t.category) ? '' : 'dim'}>
              <Link to={linkFor(t.category)} onClick={onSelect} aria-label={lineLabel(t)} aria-current={selected === t.category || undefined} preventScrollReset>
                <path className="network-hit" d={`M${MAP.splitX} ${t.y - 8}H${t.endX + 50}`} />
                <path className="network-line" d={t.path} pathLength="1" />
                <path className="network-line" d={`M${t.endX} ${t.y}h30`} pathLength="1" />
                <text x={firstX} y={t.y - 23} className="network-label">
                  {stop ? stop.course.title : t.category}
                  {!stop && t.courses.length > 0 && <tspan className="network-count" dx="9">{t.courses.length} kurs</tspan>}
                </text>
                <circle className="network-end" cx={t.endX + 34} cy={t.y} r="16" />
                <text className="network-code" x={t.endX + 34} y={t.y + 6.5}>{code}</text>
              </Link>
              {/* Aynı kurslar aşağıdaki listede de var; klavye sırasını uzatmamak için duraklar atlanır. */}
              {t.stops.map((s) => (
                <Link key={s.course.id} to={`/kurs/${s.course.id}`} className="network-station" tabIndex={-1} aria-hidden="true"
                  onMouseEnter={() => setHovered(s.course.id)} onMouseLeave={() => setHovered(null)}>
                  <circle cx={s.x} cy={s.y} r="17" fill="transparent" />
                  <circle className="network-stop" cx={s.x} cy={s.y} r="9" />
                </Link>
              ))}
            </g>
          )
        })}
      </svg>

      <ul className="line-list" aria-label="Kurs hatları">
        {lines.map((l) => (
          <li key={l.category} style={lineStyle(l.category)}>
            <Link to={linkFor(l.category)} onClick={onSelect} aria-current={selected === l.category || undefined} preventScrollReset>
              <span className="line-badge" aria-hidden="true">{lineOf(l.category).code}</span>
              <span className="line-label">{l.category}{l.courses.length > 0 && <small>{l.courses.length} kurs</small>}</span>
              <span className="track" style={{ width: `${(100 * Math.min(l.courses.length, MAP.maxStops)) / longest}%` }}><RouteStrip category={l.category} total={Math.min(l.courses.length, MAP.maxStops)} /></span>
            </Link>
          </li>
        ))}
      </ul>
    </>
  )
}

/** Hatların yan yana girdiği şerit (dar ekran ve giriş sayfaları). */
export function Bundle() {
  return <div className="bundle" aria-hidden="true">{KNOWN_CATEGORIES.map((c) => <span key={c} style={lineStyle(c)} />)}</div>
}
