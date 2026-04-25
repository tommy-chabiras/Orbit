import { useCallback, useState } from "react";
import CalendarGrid from "../components/CalendarGrid";
import Checklist from "../components/Checklist";
import styles from "./Home.module.css";

type Props = {
	onLogout: () => void;
}

export default function Home({ onLogout }: Props) {
	const [calendarKey, setCalendarKey] = useState(0)

	const refreshCalendar = useCallback(() => {
		setCalendarKey(prev => prev + 1)
	}, [])

	return (
		<div>
			<h1>Dashboard</h1>
			<button onClick={onLogout}>Logout</button>
			<div className={styles.lowerContainer}>

				<CalendarGrid key={calendarKey} />
				<Checklist onComplete={refreshCalendar} />
			</div>
		</div>
	)
}