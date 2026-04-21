import { Routes, Route, Navigate, useNavigate } from 'react-router-dom'
import Login from './pages/Login'
import Register from './pages/Register'
import Home from './pages/Home'

const isLoggedIn = () =>
	!!(localStorage.getItem('token') ?? sessionStorage.getItem('token'))

export default function App() {
	const navigate = useNavigate()

	const handleLogout = () => {
		localStorage.removeItem('token')
		sessionStorage.removeItem('token')
		navigate('/login')
	}

	return (
		<Routes>
			<Route path="/login" element={<Login />} />
			<Route path="/register" element={<Register />} />
			<Route path="/" element={isLoggedIn() ? <Home onLogout={handleLogout} /> : <Navigate to="/login" />} />
		</Routes>
	)
}
