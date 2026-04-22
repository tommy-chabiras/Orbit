import { useState } from 'react'
import { useNavigate, useLocation } from 'react-router-dom'
import styles from './Nav.module.css'

const navItems = [
	{ label: 'Dashboard', path: '/' },
	{ label: 'Todos', path: '/todos' },
	{ label: 'Calendar', path: '/calendar' },
	{ label: 'Exercise', path: '/exercise' },
	{ label: 'Life Goals', path: '/goals' },
]

export default function Nav() {
	const navigate = useNavigate()
	const location = useLocation()
	const [visible, setVisible] = useState(false)

	return (
		<>
			<div
				className={styles.trigger}
				onMouseEnter={() => setVisible(true)}
			/>
			<nav
				className={`${styles.nav} ${visible ? styles.navVisible : ''}`}
				onMouseLeave={() => setVisible(false)}
			>
				{navItems.map(item => (
					<button
						key={item.path}
						className={`${styles.navItem} ${location.pathname === item.path ? styles.active : ''}`}
						onClick={() => navigate(item.path)}
					>
						{item.label}
					</button>
				))}
			</nav>
		</>
	)
}