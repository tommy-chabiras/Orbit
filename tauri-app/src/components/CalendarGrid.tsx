import { useState, useEffect } from 'react'
import { getCalendar } from '../lib/api'
import { CalendarDay, CalendarStatus } from '../types/calendar'
import styles from './CalendarGrid.module.css'

const statusColor: Record<CalendarStatus, string> = {
	[CalendarStatus.None]: '#1e1e1e',
	[CalendarStatus.Partial]: '#2d5a27',
	[CalendarStatus.Complete]: '#3a9e35',
	[CalendarStatus.FullWeek]: '#2f6eb5',
	[CalendarStatus.FullMonth]: '#9b59b6'
}

const MONTHS = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun', 'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec']
const DAYS = ['Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat', 'Sun']


export default function CalendarGrid() {
	const [days, setDays] = useState<CalendarDay[]>([])
	const [loading, setLoading] = useState(true)
	const [tooltip, setTooltip] = useState<{ day: CalendarDay, x: number, y: number } | null>(null)
	const year = new Date().getFullYear()

	useEffect(() => {
		getCalendar(year).then(data => {
			setDays(data)
			setLoading(false)
		})
	}, [])

	if (loading) return <p>Loading...</p>

	const firstDay = new Date(year, 0, 1)
	const offset = (firstDay.getDay() + 6) % 7
	const weeks: (CalendarDay | null)[][] = []
	let week: (CalendarDay | null)[] = Array(offset).fill(null)

	for (const day of days) {
		week.push(day)
		if (week.length === 7) {
			weeks.push(week)
			week = []
		}
	}

	if (week.length > 0) {
		while (week.length < 7) week.push(null)
		weeks.push(week)
	}

	return (
		<div className={styles.container}>
			<h3 className={styles.title}>{year}</h3>

			<div className={styles.wrapper}>
				<div className={styles.dayLabels}>
					{DAYS.map(d => <span key={d}>{d}</span>)}
				</div>

				<div className={styles.grid}>
					{weeks.map((week, wi) => (
						<div key={wi} className={styles.week}>
							{week.map((day, di) => (
								<div
									key={di}
									className={styles.day}
									style={{ background: day ? statusColor[day.status] : 'transparent' }}
									onMouseEnter={e => day && setTooltip({ day, x: e.clientX, y: e.clientY })}
									onMouseLeave={() => setTooltip(null)}
								/>
							))}
						</div>
					))}
				</div>
			</div>

			<div className={styles.months}>
				{MONTHS.map(m => <span key={m}>{m}</span>)}
			</div>

			<div className={styles.legend}>
				<span>Less</span>
				{Object.values(CalendarStatus)
					.filter(v => typeof v === 'number')
					.map(status => (
						<div
							key={status}
							className={styles.legendBox}
							style={{ background: statusColor[status as CalendarStatus] }}
						/>
					))}
				<span>More</span>
			</div>

			{tooltip && (
				<div
					className={styles.tooltip}
					style={{ left: tooltip.x + 10, top: tooltip.y + 10 }}
				>
					<p>{new Date(tooltip.day.date).toLocaleDateString('en-US', { month: 'short', day: 'numeric' })}</p>
					<p>{tooltip.day.completedItems}/{tooltip.day.totalItems} completed</p>
				</div>
			)}
		</div>
	)
}