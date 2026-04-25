import CalendarGrid from "../components/CalendarGrid";
import Checklist from "../components/Checklist";
import styles from "./Home.module.css";

type Props = {
	onLogout: () => void;
}

export default function Home({ onLogout }: Props) {
	return (
		<div>
			<h1>Dashboard</h1>
			<button onClick={onLogout}>Logout</button>
			<div className={styles.lowerContainer}>

				<CalendarGrid />
				<Checklist />
			</div>
		</div>
	)
}