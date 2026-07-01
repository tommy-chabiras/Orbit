import { Routes, Route, Navigate, useNavigate, useLocation } from 'react-router-dom'
import Login from './pages/Login'
import Register from './pages/Register'
import Home from './pages/Home'
import Todos from './pages/Todos'
import Calendar from './pages/Calendar'
import Exercise from './pages/Exercises'
import Goals from './pages/Goals'
import Nav from './components/Nav'
import './App.css'

const isLoggedIn = () =>
  !!(localStorage.getItem('token') ?? sessionStorage.getItem('token'))

const authRoutes = ['/login', '/register']

export default function App() {
  const navigate = useNavigate()
  const location = useLocation()
  const showNav = isLoggedIn() && !authRoutes.includes(location.pathname)

  const handleLogout = () => {
    localStorage.removeItem('token')
    sessionStorage.removeItem('token')
    navigate('/login')
  }

  return (
    <div className="app">
      {showNav && <Nav />}
      <main className={`main ${showNav ? 'with-nav' : ''}`}>
        <Routes>
          <Route path="/login" element={<Login />} />
          <Route path="/register" element={<Register />} />
          <Route path="/" element={isLoggedIn() ? <Home onLogout={handleLogout} /> : <Navigate to="/login" />} />
          <Route path="/todos" element={isLoggedIn() ? <Todos /> : <Navigate to="/login" />} />
          <Route path="/calendar" element={isLoggedIn() ? <Calendar /> : <Navigate to="/login" />} />
          <Route path="/exercise" element={isLoggedIn() ? <Exercise /> : <Navigate to="/login" />} />
          <Route path="/goals" element={isLoggedIn() ? <Goals /> : <Navigate to="/login" />} />
        </Routes>
      </main>
    </div>
  )
}