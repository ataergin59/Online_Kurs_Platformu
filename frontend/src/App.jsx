import { Route, Routes } from 'react-router-dom'
import Layout from './components/Layout'
import ProtectedRoute from './components/ProtectedRoute'
import AccountPage from './pages/AccountPage'
import CartPage from './pages/CartPage'
import CertificatePage from './pages/CertificatePage'
import CourseDetailPage from './pages/CourseDetailPage'
import CourseFormPage from './pages/CourseFormPage'
import CoursesPage from './pages/CoursesPage'
import FavoritesPage from './pages/FavoritesPage'
import InstructorPage from './pages/InstructorPage'
import LessonPage from './pages/LessonPage'
import LoginPage from './pages/LoginPage'
import MyCoursesPage from './pages/MyCoursesPage'
import MyEnrollmentsPage from './pages/MyEnrollmentsPage'
import NotFoundPage from './pages/NotFoundPage'
import OrdersPage from './pages/OrdersPage'
import ProfilePage from './pages/ProfilePage'
import QuizPage from './pages/QuizPage'
import RegisterPage from './pages/RegisterPage'

const MANAGERS = ['Instructor', 'Admin']
const STUDENT = ['Student']

export default function App() {
  return (
    <Routes>
      <Route element={<Layout />}>
        <Route index element={<CoursesPage />} />
        <Route path="kurs/:id" element={<CourseDetailPage />} />
        <Route path="kurs/:id/ders/:lessonId" element={<LessonPage />} />
        <Route path="kurs/:id/sinav" element={<ProtectedRoute roles={STUDENT}><QuizPage /></ProtectedRoute>} />
        <Route path="sertifika/:code" element={<CertificatePage />} />
        <Route path="egitmen/:id" element={<InstructorPage />} />
        <Route path="kurs/yeni" element={<ProtectedRoute roles={MANAGERS}><CourseFormPage key="yeni" /></ProtectedRoute>} />
        <Route path="kurs/:id/duzenle" element={<ProtectedRoute roles={MANAGERS}><CourseFormPage key="duzenle" /></ProtectedRoute>} />
        <Route path="kurslarim" element={<ProtectedRoute roles={MANAGERS}><MyCoursesPage /></ProtectedRoute>} />
        <Route path="kayitlarim" element={<ProtectedRoute roles={STUDENT}><MyEnrollmentsPage /></ProtectedRoute>} />
        <Route path="favorilerim" element={<ProtectedRoute roles={STUDENT}><FavoritesPage /></ProtectedRoute>} />
        <Route path="sepet" element={<ProtectedRoute roles={STUDENT}><CartPage /></ProtectedRoute>} />
        <Route path="siparislerim" element={<ProtectedRoute roles={STUDENT}><OrdersPage /></ProtectedRoute>} />
        <Route path="profilim" element={<ProtectedRoute roles={['Instructor']}><ProfilePage /></ProtectedRoute>} />
        <Route path="hesabim" element={<ProtectedRoute><AccountPage /></ProtectedRoute>} />
        <Route path="giris" element={<LoginPage />} />
        <Route path="kayit" element={<RegisterPage />} />
        <Route path="*" element={<NotFoundPage />} />
      </Route>
    </Routes>
  )
}
