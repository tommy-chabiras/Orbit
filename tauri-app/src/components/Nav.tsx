import { useNavigate, useLocation } from 'react-router-dom'
import styles from './Nav.module.css'

const navItems = [
	{ label: 'Dashboard', path: '/' },
	{ label: 'Todos', path: '/todos' },
	{ label: 'Calendar', path: '/calendar' },
	{ label: 'Exercise', path: '/exercise' },
	{ label: 'Life Goals', path: '/goals' },
]

type Props = {
	onLogout: () => void;
}


export default function Nav({ onLogout }: Props) {
	const navigate = useNavigate()
	const location = useLocation()

	return (
		<>
			<nav
				className={`${styles.nav} ${styles.navVisible}`}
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
				<button onClick={onLogout} className={styles.logout_btn}>Logout</button>
			</nav>
		</>
	)
}