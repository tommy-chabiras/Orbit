import { useState } from 'react'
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
const DAYS = ['S', 'M', 'T', 'W', 'T', 'F', 'S']


type Props = {
	entries: CalendarDay[];
};



export default function CalendarGrid({ entries }: Props) {
	const [tooltip, setTooltip] = useState<{ day: CalendarDay, x: number, y: number } | null>(null)
	const year = new Date().getFullYear()

	const days = entries;


	const sortedDays = [...days].sort((a, b) => new Date(a.date).getTime() - new Date(b.date).getTime())

	const firstDay = new Date(year, 0, 1)
	const offset = firstDay.getDay();
	const allWeeks: (CalendarDay | null)[][] = []
	let week: (CalendarDay | null)[] = Array(offset).fill(null)


	const dayRows: (CalendarDay | null)[][] = Array.from({ length: 7 }, () => []);

	for (let i = 0; i < offset; i++) {
		dayRows[i][0] = null;
	}

	for (let i = 0; i < sortedDays.length; i++) {
		const row = i % 7;
		const col = Math.floor(i / 7);
		week.push(sortedDays[i]);
		dayRows[row][col] = sortedDays[i];

		if (week.length === 7) {
			allWeeks.push(week);
			week = [];
		}
	}

	if (week.length > 0) {
		while (week.length < 7) week.push(null)
		allWeeks.push(week)
	}




	const createDayRows = (weeks: (CalendarDay | null)[][]) => {
		const rows = Array.from(
			{ length: 7 },
			() => [] as (CalendarDay | null)[]
		);

		weeks.forEach((week, col) => {
			week.forEach((day, row) => {
				rows[row][col] = day;
			});
		});

		return rows;
	};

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


	const firstDayRows = createDayRows(firstWeeks);
	const secondDayRows = createDayRows(secondWeeks);

	const formatDate = (dateStr: string) => {
		const [year, month, day] = dateStr.split('T')[0].split('-').map(Number)
		return new Date(year, month - 1, day).toLocaleDateString('en-US', { month: 'short', day: 'numeric' })
	}

	const getMonthFromDateString = (date: string) => {
		const [year, month] = date.split("-").map(Number);
		return month - 1;
	};

	const getMonthStartColumns = (
		weeks: (CalendarDay | null)[][],
		startMonth: number
	) => {
		const labels = [];

		for (let month = startMonth; month < startMonth + 6; month++) {

			const startCol = weeks.findIndex(week =>
				week.length === 7 &&
				week.every(day =>
					day === null ||
					getMonthFromDateString(day.date) === month
				)
			);

			labels.push({
				name: new Date(2026, month).toLocaleString("default", {
					month: "short"
				}),
				startCol: startCol === -1 ? 0 : startCol
			});
		}

		return labels;
	};

	const getMonthLabels = (
		weeks: (CalendarDay | null)[][],
		startMonth: number
	) => {
		const months = getMonthStartColumns(weeks, startMonth);
		console.log(months);
		return months.map((month, i) => ({
			name: month.name,
			colSpan:
				i === months.length - 1
					? weeks.length - month.startCol
					: months[i + 1].startCol - month.startCol
		}));
	};



	const renderGrid = (
		weeks: (CalendarDay | null)[][],
		rows: (CalendarDay | null)[][],
		startMonth: number
	) => {
		const monthLabels = getMonthLabels(weeks, startMonth);

		return (
			<table className={styles.table}>
				<thead>
					<tr>
						<td></td>
						{monthLabels.map(month => (
							<td key={month.name} colSpan={month.colSpan}>
								<span className={styles.monthLabels}>
									{month.name}
								</span>
							</td>
						))}
					</tr>
				</thead>

				<tbody>
					{rows.map((row, i) => (
						<tr key={i}>
							<td>
								<span className={styles.day_label_txt}>
									{DAYS[i]}
								</span>
							</td>

							{row.map((day, j) => (
								<td key={j}>
									<div
										className={day ? styles.day : styles.dayNull}
										style={{ background: day ? statusColor[day.status] : "transparent" }}
										onMouseEnter={e => day && setTooltip({ day, x: e.clientX, y: e.clientY })}
										onMouseLeave={() => setTooltip(null)}
									/>
								</td>
							))}
						</tr>
					))}
				</tbody>
			</table>
		);
	};

	return (
		<div className={styles.container}>
			<h3 className={styles.title}>{year}</h3>

			{renderGrid(firstWeeks, firstDayRows, 0)}
			{renderGrid(secondWeeks, secondDayRows, 6)}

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