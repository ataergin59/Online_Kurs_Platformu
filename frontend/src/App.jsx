import { Route, Routes } from 'react-router-dom'
import Layout from './components/Layout'
import NotFoundPage from './pages/NotFoundPage'

export default function App() {
  return (
    <Routes>
      <Route element={<Layout />}>
        <Route index element={<p className="status">Kurs listesi yakında.</p>} />
        <Route path="*" element={<NotFoundPage />} />
      </Route>
    </Routes>
  )
}
