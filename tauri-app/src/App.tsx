import { Routes, Route, Navigate, useNavigate, useLocation } from 'react-router-dom'
import Login from './pages/Login'
import Register from './pages/Register'
import Home from './pages/Home'
import Todos from './pages/Todos'
import Calendar from './pages/Calendar'
import Exercises from './pages/Exercises'
import Goals from './pages/Goals'
import Nav from './components/Nav'
import ExerciseDetails from './pages/ExerciseDetails'
import './App.css'
import { useState } from 'react'

const isLoggedIn = () =>
	!!(localStorage.getItem('token') ?? sessionStorage.getItem('token'))

const authRoutes = ['/login', '/register']

export default function App() {
	const navigate = useNavigate();
	const location = useLocation();

	const [loggedIn, setLoggedIn] = useState(isLoggedIn());

	const showNav = loggedIn && !authRoutes.includes(location.pathname);

	const handleLogout = () => {
		localStorage.removeItem('token');
		sessionStorage.removeItem('token');
		setLoggedIn(false);
		navigate('/login');
	}


	return (
		<div className="app">
			{showNav && <Nav onLogout={handleLogout} />}
			<main className={`main ${showNav ? 'with-nav' : ''}`}>
				<div className="content_container">

					<Routes>
						<Route path="/login" element={<Login setLoggedIn={setLoggedIn} />} />
						<Route path="/register" element={<Register />} />
						<Route path="/" element={isLoggedIn() ? <Home /> : <Navigate to="/login" />} />
						<Route path="/todos" element={isLoggedIn() ? <Todos /> : <Navigate to="/login" />} />
						<Route path="/calendar" element={isLoggedIn() ? <Calendar /> : <Navigate to="/login" />} />
						<Route path="/exercise" element={isLoggedIn() ? <Exercises /> : <Navigate to="/login" />} />
						<Route path="/goals" element={isLoggedIn() ? <Goals /> : <Navigate to="/login" />} />
						<Route
							path="/exercise/:id"
							element={isLoggedIn() ? <ExerciseDetails /> : <Navigate to="/login" />}
						/>
					</Routes>
				</div>
			</main>
		</div>
	)
}