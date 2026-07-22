import { useEffect, useState } from "react";
import CalendarGrid from "../components/CalendarGrid";
import Checklist from "../components/Checklist";
import styles from "./Home.module.css";

import { CalendarDay, CalendarStatus } from "../types/calendar";
import { getCalendar } from "../lib/api";

type Props = {
	onLogout: () => void;
}

type CalendarUpdate = {
	date: string;
	totalChange?: number;
	completedChange?: number;
	futureDays?: boolean;
};

export default function Home({ onLogout }: Props) {

	const [calendarDays, setCalendarDays] = useState<CalendarDay[]>([]);
	const [loading, setLoading] = useState(true);
	useEffect(() => {
		const loadCalendar = async () => {
			const data = await getCalendar(new Date().getFullYear());

			const fixed = data.map((d: CalendarDay) => ({
				...d,
				date: d.date.split("T")[0]
			}));

			setCalendarDays(fixed);
			setLoading(false);
		};

		loadCalendar();
	}, []);


	console.log(calendarDays);
	const updateCalendarDay = (update: CalendarUpdate) => {
		setCalendarDays(prev =>
			prev.map(day => {
				const shouldUpdate = update.futureDays
					? day.date >= update.date
					: day.date === update.date;


				if (!shouldUpdate) return day;

				const totalItems = day.totalItems + (update.totalChange ?? 0);

				const completedItems = day.completedItems + (update.completedChange ?? 0);

				let status: CalendarStatus;

				if (totalItems === 0 || completedItems === 0) {
					status = CalendarStatus.None;
				} else if (completedItems < totalItems) {
					status = CalendarStatus.Partial;
				} else {
					status = CalendarStatus.Complete;
				}

				return {
					...day,
					totalItems,
					completedItems,
					status
				};
			})
		);
	};

	if (loading) return <p>Loading...</p>;

	return (
		<div className={styles.con}>
		<h1>Dashboard</h1>
			<button onClick={onLogout}>Logout</button>
			<div className={styles.module_con}>

				<CalendarGrid entries={calendarDays} />
				<Checklist onCalendarUpdate={updateCalendarDay} />
			</div>
		</div>
	)
}