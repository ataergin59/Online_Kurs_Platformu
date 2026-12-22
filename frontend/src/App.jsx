import { Route, Routes } from 'react-router-dom'
import Layout from './components/Layout'
import ProtectedRoute from './components/ProtectedRoute'
import CourseDetailPage from './pages/CourseDetailPage'
import CourseFormPage from './pages/CourseFormPage'
import CoursesPage from './pages/CoursesPage'
import LoginPage from './pages/LoginPage'
import MyCoursesPage from './pages/MyCoursesPage'
import MyEnrollmentsPage from './pages/MyEnrollmentsPage'
import NotFoundPage from './pages/NotFoundPage'
import RegisterPage from './pages/RegisterPage'

const MANAGERS = ['Instructor', 'Admin']

export default function App() {
  return (
    <Routes>
      <Route element={<Layout />}>
        <Route index element={<CoursesPage />} />
        <Route path="kurs/:id" element={<CourseDetailPage />} />
        <Route path="kurs/yeni" element={<ProtectedRoute roles={MANAGERS}><CourseFormPage key="yeni" /></ProtectedRoute>} />
        <Route path="kurs/:id/duzenle" element={<ProtectedRoute roles={MANAGERS}><CourseFormPage key="duzenle" /></ProtectedRoute>} />
        <Route path="kurslarim" element={<ProtectedRoute roles={MANAGERS}><MyCoursesPage /></ProtectedRoute>} />
        <Route path="kayitlarim" element={<ProtectedRoute roles={['Student']}><MyEnrollmentsPage /></ProtectedRoute>} />
        <Route path="giris" element={<LoginPage />} />
        <Route path="kayit" element={<RegisterPage />} />
        <Route path="*" element={<NotFoundPage />} />
      </Route>
    </Routes>
  )
}
