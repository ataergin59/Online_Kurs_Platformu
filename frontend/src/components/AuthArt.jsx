import { KNOWN_CATEGORIES, lineOf } from '../utils/lines'

/** Giriş ve kayıt sayfalarındaki çizim: bütün hatların geçtiği aktarma durağı. */
export default function AuthArt() {
  const middle = (KNOWN_CATEGORIES.length - 1) / 2
  return (
    <div className="auth-art" aria-hidden="true">
      <svg viewBox="0 0 640 640" preserveAspectRatio="xMidYMid slice">
        {KNOWN_CATEGORIES.map((category, i) => {
          const offset = (i - middle) * 26
          const bend = offset * 0.414 // 45° dönüşte hatların aralığı korunur
          return (
            <path key={category} fill="none" stroke={lineOf(category).color} strokeWidth="26"
              d={`M${320 + offset} -400V${330 - bend}L${1320 + offset} ${1330 - bend}`} />
          )
        })}
        <rect x="190" y="172" width="260" height="60" rx="30" fill="#fff" stroke="#000" strokeWidth="13" />
      </svg>
    </div>
  )
}
