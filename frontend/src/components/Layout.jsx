import { useEffect, useState } from 'react'
import { Link, NavLink, Outlet, useNavigate } from 'react-router-dom'
import { API_BASE, setSlowHandler } from '../api/client'
import { useAuth } from '../auth/useAuth'
import { useCart } from '../cart/useCart'
import { ROLES } from '../utils/format'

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
            <span className="brand-mark" aria-hidden="true">ok</span>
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
            <span aria-hidden="true">☰</span>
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
                  <li><NavLink to="/kurslarim" onClick={close}>{isAdmin ? 'Kurs Yönetimi' : 'Kurslarım'}</NavLink></li>
                  <li><NavLink to="/kurs/yeni" onClick={close}>Kurs Ekle</NavLink></li>
                  {isInstructor && <li><NavLink to="/profilim" onClick={close}>Profilim</NavLink></li>}
                </>
              )}
            </ul>
            <div className="nav-user">
              {user ? (
                <>
                  <span className="user-chip" title={user.email}>
                    {user.fullName} <small>{ROLES[user.role]}</small>
                  </span>
                  <button type="button" className="btn btn-ghost" onClick={handleLogout}>Çıkış</button>
                </>
              ) : (
                <>
                  <NavLink to="/giris" className="btn btn-ghost" onClick={close}>Giriş</NavLink>
                  <NavLink to="/kayit" className="btn btn-primary" onClick={close}>Kayıt Ol</NavLink>
                </>
              )}
            </div>
          </nav>
        </div>
      </header>

      <main id="icerik" className="container site-main">
        {slow && (
          <div className="alert slow-notice" role="status">
            Sunucu uyku modundan uyanıyor, ilk açılış bir dakikaya kadar sürebilir…
          </div>
        )}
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
