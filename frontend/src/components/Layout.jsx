import { useEffect, useState } from 'react'
import { Link, NavLink, Outlet, useNavigate } from 'react-router-dom'
import { API_BASE, setSlowHandler } from '../api/client'
import { useAuth } from '../auth/useAuth'
import { useCart } from '../cart/useCart'
import { ROLES } from '../utils/format'
import { Logo, MenuIcon } from './Icons'

const YEAR = new Date().getFullYear()

export default function Layout() {
  const { user, logout, isInstructor, isAdmin, isStudent } = useAuth()
  const { count } = useCart()
  const [menuOpen, setMenuOpen] = useState(false)
  const [slow, setSlow] = useState(false)
  const navigate = useNavigate()
  const close = () => setMenuOpen(false)

  useEffect(() => {
    setSlowHandler(setSlow)
    return () => setSlowHandler(() => {})
  }, [])

  const handleLogout = () => {
    logout()
    close()
    navigate('/')
  }

  return (
    <>
      <a className="skip-link" href="#icerik">İçeriğe geç</a>
      <header className="site-header">
        <div className="container header-inner">
          <Link to="/" className="brand" onClick={close}>
            <Logo />
            <span>Online Kurs</span>
          </Link>

          <button
            type="button"
            className="menu-toggle"
            aria-expanded={menuOpen}
            aria-controls="ana-menu"
            onClick={() => setMenuOpen((o) => !o)}
          >
            <span className="sr-only">Menüyü aç/kapat</span>
            <MenuIcon open={menuOpen} />
          </button>

          <nav id="ana-menu" className={`main-nav ${menuOpen ? 'open' : ''}`} aria-label="Ana menü">
            <ul>
              <li><NavLink to="/" end onClick={close}>Kurslar</NavLink></li>
              {isStudent && (
                <>
                  <li><NavLink to="/kayitlarim" onClick={close}>Kayıtlarım</NavLink></li>
                  <li><NavLink to="/favorilerim" onClick={close}>Favorilerim</NavLink></li>
                  <li>
                    <NavLink to="/sepet" onClick={close}>
                      Sepet{count > 0 && <span className="cart-badge">{count}<span className="sr-only"> kurs</span></span>}
                    </NavLink>
                  </li>
                </>
              )}
              {(isInstructor || isAdmin) && (
                <>
                  <li><NavLink to="/kurslarim" onClick={close}>{isAdmin ? 'Kurs yönetimi' : 'Kurslarım'}</NavLink></li>
                  <li><NavLink to="/kurs/yeni" onClick={close}>Kurs ekle</NavLink></li>
                  {isInstructor && <li><NavLink to="/profilim" onClick={close}>Profilim</NavLink></li>}
                </>
              )}
            </ul>
            <div className="nav-user">
              {user ? (
                <>
                  <NavLink to="/hesabim" className="user-chip" title="Hesap ayarları" onClick={close}>
                    {user.fullName} <small>{ROLES[user.role]}</small>
                  </NavLink>
                  <button type="button" className="btn btn-ghost btn-sm" onClick={handleLogout}>Çıkış</button>
                </>
              ) : (
                <>
                  <NavLink to="/giris" className="btn btn-ghost btn-sm" onClick={close}>Giriş yap</NavLink>
                  <NavLink to="/kayit" className="btn btn-primary btn-sm" onClick={close}>Kayıt ol</NavLink>
                </>
              )}
            </div>
          </nav>
        </div>
      </header>

      {slow && (
        <div className="slow-notice" role="status">
          <p className="container">Sunucu uyku modundan uyanıyor, ilk açılış bir dakikaya kadar sürebilir…</p>
        </div>
      )}
      <main id="icerik" className="container site-main">
        <Outlet />
      </main>

      <footer className="site-footer">
        <div className="container footer-inner">
          <p>© {YEAR} Online Kurs Platformu</p>
          <a href={`${API_BASE}/swagger`} target="_blank" rel="noopener noreferrer">API dokümantasyonu</a>
        </div>
      </footer>
    </>
  )
}
