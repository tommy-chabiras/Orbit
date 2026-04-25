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
const DAYS = ['M', 'T', 'W', 'T', 'F', 'S', 'S']

function MonthGrid({ days, month, year, onHover, onLeave }: {
	days: CalendarDay[]
	month: number
	year: number
	onHover: (day: CalendarDay, x: number, y: number) => void
	onLeave: () => void
}) {
	const firstDay = new Date(year, month, 1)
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
		<div className={styles.monthBlock}>
			<p className={styles.monthLabel}>{MONTHS[month]}</p>
			<div className={styles.dayLabels}>
				{DAYS.map((d, i) => <span key={i}>{d}</span>)}
			</div>
			<div className={styles.grid}>
				{weeks.map((week, wi) => (
					<div key={wi} className={styles.week}>
						{week.map((day, di) => (
							<div
								key={di}
								className={styles.day}
								style={{ background: day ? statusColor[day.status] : 'transparent' }}
								onMouseEnter={e => day && onHover(day, e.clientX, e.clientY)}
								onMouseLeave={onLeave}
							/>
						))}
					</div>
				))}
			</div>
		</div>
	)
}

export default function CalendarGrid() {
	const [days, setDays] = useState<CalendarDay[]>([])
	const [loading, setLoading] = useState(true)
	const [tooltip, setTooltip] = useState<{ day: CalendarDay, x: number, y: number } | null>(null)
	const year = new Date().getFullYear()

	useEffect(() => {
		getCalendar(year).then(data => {
			const fixed = data.map((d: CalendarDay) => ({
				...d,
				date: d.date.split('T')[0]
			}))
			setDays(fixed)
			setLoading(false)
		})
	}, [])

	if (loading) return <p>Loading...</p>
	const sortedDays = [...days].sort((a, b) => new Date(a.date).getTime() - new Date(b.date).getTime())

	const firstDay = new Date(year, 0, 1)
	const offset = (firstDay.getDay() + 6) % 7
	const allWeeks: (CalendarDay | null)[][] = []
	let week: (CalendarDay | null)[] = Array(offset).fill(null)

	for (const day of sortedDays) {
		week.push(day)
		if (week.length === 7) {
			allWeeks.push(week)
			week = []
		}
	}

	if (week.length > 0) {
		while (week.length < 7) week.push(null)
		allWeeks.push(week)
	}

	const getMonth = (dateStr: string) => parseInt(dateStr.split('-')[1]) - 1
	const getDate = (dateStr: string) => parseInt(dateStr.split('-')[2])

	const july1Week = allWeeks.findIndex(w =>
		w.some(d => d && getMonth(d.date) === 6 && getDate(d.date) === 1)
	)

	const firstWeeks = allWeeks.slice(0, july1Week + 1).map(week =>
		week.map(day => day && getMonth(day.date) >= 6 ? null : day)
	)

	const secondWeeks = allWeeks.slice(july1Week).map(week =>
		week.map(day => (day && getMonth(day.date) < 6) ? null : day ?? null)
	)

	const formatDate = (dateStr: string) => {
		const [year, month, day] = dateStr.split('T')[0].split('-').map(Number)
		return new Date(year, month - 1, day).toLocaleDateString('en-US', { month: 'short', day: 'numeric' })
	}


	const renderGrid = (weeks: (CalendarDay | null)[][], months: string[]) => (
		<div className={styles.block}>
			<div className={styles.monthLabels}>
				{months.map(m => <span key={m}>{m}</span>)}
			</div>
			<div className={styles.gridWrapper}>
				<div className={styles.dayLabels}>
					{['M', 'T', 'W', 'T', 'F', 'S', 'S'].map((d, i) => <span key={i}>{d}</span>)}
				</div>
				<div className={styles.grid}>
					{weeks.map((week, wi) => (
						<div key={wi} className={styles.week}>
							{week.map((day, di) => (
								<div
									key={di}
									className={day ? styles.day : styles.dayNull}
									style={{ background: day ? statusColor[day.status] : "transparent" }}
									onMouseEnter={e => day && setTooltip({ day, x: e.clientX, y: e.clientY })}
									onMouseLeave={() => setTooltip(null)}
								/>
							))}
						</div>
					))}
				</div>
			</div>
		</div>
	)

	return (
		<div className={styles.container}>
			<h3 className={styles.title}>{year}</h3>

			{renderGrid(firstWeeks, ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun'])}
			{renderGrid(secondWeeks, ['Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'])}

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
					<p>{formatDate(tooltip.day.date)}</p>
					<p>{tooltip.day.completedItems}/{tooltip.day.totalItems} completed</p>
				</div>
			)}
		</div>
	)
}	