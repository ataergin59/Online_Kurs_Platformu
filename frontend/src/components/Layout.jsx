import { useState } from 'react'
import { Link, NavLink, Outlet, useNavigate } from 'react-router-dom'
import { useAuth } from '../auth/useAuth'
import { ROLES } from '../utils/format'

const YEAR = new Date().getFullYear()

export default function Layout() {
  const { user, logout, isInstructor, isAdmin, isStudent } = useAuth()
  const [menuOpen, setMenuOpen] = useState(false)
  const navigate = useNavigate()
  const close = () => setMenuOpen(false)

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
              {isStudent && <li><NavLink to="/kayitlarim" onClick={close}>Kayıtlarım</NavLink></li>}
              {(isInstructor || isAdmin) && (
                <>
                  <li><NavLink to="/kurslarim" onClick={close}>{isAdmin ? 'Kurs Yönetimi' : 'Kurslarım'}</NavLink></li>
                  <li><NavLink to="/kurs/yeni" onClick={close}>Kurs Ekle</NavLink></li>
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
        <Outlet />
      </main>

      <footer className="site-footer">
        <div className="container">
          <p>© {YEAR} Online Kurs Platformu · BMB315 Dönem Projesi</p>
        </div>
      </footer>
    </>
  )
}
