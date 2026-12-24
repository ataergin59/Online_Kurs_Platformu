const Icon = ({ children }) => (
  <svg className="icon" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2.6" strokeLinecap="round" strokeLinejoin="round" aria-hidden="true">
    {children}
  </svg>
)

export const CheckIcon = () => <Icon><path d="M4 12.5l5.5 5.5L20 6.5" strokeWidth="4" /></Icon>
export const LockIcon = () => <Icon><rect x="4.5" y="11" width="15" height="9.5" rx="1.5" /><path d="M8 11V7.5a4 4 0 0 1 8 0V11" /></Icon>
export const MenuIcon = ({ open }) => <Icon>{open ? <path d="M5 5l14 14M19 5L5 19" /> : <path d="M3 6h18M3 12h18M3 18h18" />}</Icon>
export const HeartIcon = ({ filled }) => (
  <Icon><path fill={filled ? 'currentColor' : 'none'} d="M12 20.5C5 15.5 3 12 3 8.8A4.8 4.8 0 0 1 12 6.6a4.8 4.8 0 0 1 9 2.2c0 3.2-2 6.7-9 11.7z" /></Icon>
)

/** Logo: yükselen bir hat ve üzerindeki durak. */
export const Logo = () => (
  <svg viewBox="0 0 48 32" aria-hidden="true">
    <path d="M0 26h13L33 6h15" fill="none" stroke="#d6001c" strokeWidth="8" />
    <circle cx="23" cy="16" r="8.5" fill="#fff" stroke="#000" strokeWidth="5" />
  </svg>
)
