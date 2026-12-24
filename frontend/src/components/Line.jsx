import { Link } from 'react-router-dom'
import { lineOf, lineStyle } from '../utils/lines'
import { CheckIcon, LockIcon } from './Icons'

const MAX_STOPS = 14

/** Hattın kodu ve adı. */
export function LineName({ category }) {
  return (
    <span className="line-name" style={lineStyle(category)}>
      <span className="line-badge" aria-hidden="true">{lineOf(category).code}</span>
      {category}
    </span>
  )
}

/**
 * Yatay güzergâh: her bölüm bir durak. completed verilirse geçilen duraklar ve bulunulan yer işaretlenir.
 * Çok bölümlü kurslarda duraklar tek tek çizilmez, yalnızca uçlar gösterilir.
 */
export function RouteStrip({ category, total, completed, label, large = false }) {
  const tracked = completed !== undefined
  const drawn = total > MAX_STOPS ? 2 : total
  const done = !tracked || total === 0 ? 0 : total === 1 ? Number(completed > 0) : Math.min(1, completed / (total - 1))
  const state = (i) => {
    if (!tracked || total > MAX_STOPS) return tracked && i === 0 && completed > 0 ? 'visited' : ''
    if (i < completed) return 'visited'
    return i === completed ? 'here' : ''
  }
  const aria = label ? { role: 'img', 'aria-label': label } : { 'aria-hidden': true }
  return (
    <div className={`route ${tracked ? 'route-progress' : ''} ${large ? 'route-lg' : ''} ${total === 0 ? 'route-empty' : ''}`}
      style={{ ...lineStyle(category), '--done': done }} {...aria}>
      {done > 0 && <span className="route-done" />}
      {Array.from({ length: drawn }, (_, i) => <span key={i} className={`route-stop ${state(i)}`} />)}
    </div>
  )
}

/**
 * Dikey güzergâh. stops: { key, title, note, side, to, state: 'passed' | 'here' | 'locked' | '', terminal, hereLabel, current }
 * tracked: öğrencinin ilerlemesi gösteriliyorsa henüz geçilmeyen yol soluk çizilir.
 */
export function StopList({ category, stops, tracked = false, compact = false }) {
  return (
    <ol className={`stops ${tracked ? 'tracked' : ''} ${compact ? 'compact' : ''}`} style={lineStyle(category)}>
      {stops.map((s) => {
        const body = (
          <>
            <span className="stop-mark" aria-hidden="true">{s.state === 'passed' && <CheckIcon />}</span>
            <span className="stop-title">
              {s.title}
              {s.state === 'passed' && <span className="sr-only"> (tamamlandı)</span>}
              {s.note && <span className="stop-note">{s.note}</span>}
            </span>
            <span className="stop-side">
              {s.hereLabel && <span className="here-tag">{s.hereLabel}</span>}
              {s.side}
              {s.state === 'locked' && <><LockIcon /><span className="sr-only">Kilitli</span></>}
            </span>
          </>
        )
        return (
          <li key={s.key} className={`${s.state ?? ''} ${s.terminal ? 'terminal' : ''}`}>
            {s.to
              ? <Link to={s.to} className="stop" aria-current={s.current ? 'page' : undefined}>{body}</Link>
              : <div className="stop">{body}</div>}
          </li>
        )
      })}
    </ol>
  )
}

/** Sayfa başındaki, hattın rengini taşıyan tam genişlikte bant. */
export function LineBand({ category, children }) {
  const light = lineOf(category).on === '#000000'
  return (
    <header className={`band ${light ? 'light-line' : ''}`} style={lineStyle(category)}>
      <div className="container band-inner">{children}</div>
    </header>
  )
}
