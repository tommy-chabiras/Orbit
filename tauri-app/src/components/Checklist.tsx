import { useState, useEffect } from "react"
import { getChecklist, completeEntry, uncompleteEntry, createChecklistEntry } from "../lib/api"
import { ChecklistEntry, Frequency, FrequencyValue } from "../types/checklist"
import styles from "./Checklist.module.css"
import ChecklistItem from "./ChecklistItem"

export default function Checklist() {
	const [entries, setEntries] = useState<ChecklistEntry[]>([])
	const [loading, setLoading] = useState(true)
	const [newTitle, setNewTitle] = useState("")
	const [frequency, setFrequency] = useState<Frequency>('Daily')
	const [targetCount, setTargetCount] = useState(1)

	const fetchEntries = async () => {
		const data = await getChecklist()
		if (data) setEntries(data)
		setLoading(false)
	}

	useEffect(() => {
		fetchEntries()
	}, [])

	const handleComplete = async (id: number) => {
		setEntries(prev =>
			prev.map(entry =>
				entry.id === id
					? {
						...entry,
						currentCount: entry.currentCount + 1,
						isComplete: entry.currentCount + 1 >= entry.targetCount
					}
					: entry
			)
		);

		const success = await completeEntry(id);

		if (!success) {
			setEntries(prev =>
				prev.map(entry =>
					entry.id === id
						? {
							...entry,
							currentCount: Math.max(0, entry.currentCount - 1),
							isComplete: false
						}
						: entry
				)
			);
		}
	};

	const handleUncomplete = async (id: number) => {
		setEntries(prev =>
			prev.map(entry =>
				entry.id === id
					? {
						...entry,
						currentCount: Math.max(0, entry.currentCount - 1),
						isComplete: false
					}
					: entry
			)
		);

		const success = await uncompleteEntry(id);

		if (!success) {
			setEntries(prev =>
				prev.map(entry =>
					entry.id === id
						? {
							...entry,
							currentCount: entry.currentCount + 1,
							isComplete: entry.currentCount + 1 >= entry.targetCount
						}
						: entry
				)
			);
		}
	};

	const handleCreate = async () => {
		if (!newTitle.trim()) return
		await createChecklistEntry({
			title: newTitle,
			frequency: FrequencyValue[frequency],
			targetCount
		})
		setNewTitle("")
		setFrequency('Daily')
		setTargetCount(1)
		fetchEntries()
	}

	if (loading) return <p>Loading...</p>

	return (
		<div className={styles.container}>
			<h2 className={styles.title}>Checklist</h2>

			<div className={styles.form}>
				<input
					type="text"
					placeholder="Add new entry..."
					value={newTitle}
					onChange={e => setNewTitle(e.target.value)}
					onKeyDown={e => e.key === "Enter" && handleCreate()}
					className={styles.input}
				/>

				<select
					value={frequency}
					onChange={e => setFrequency(e.target.value as Frequency)}
					className={styles.select}
				>
					<option value="Daily">Daily</option>
					<option value="Weekly">Weekly</option>
					<option value="Monthly">Monthly</option>
				</select>

				<input
					type="number"
					min={1}
					value={targetCount}
					onChange={e => setTargetCount(Number(e.target.value))}
					className={styles.input}
				/>

				<button onClick={handleCreate} className={styles.button}>Add</button>
			</div>

			{entries.map(entry => (
				<ChecklistItem
					key={entry.id}
					entry={entry}
					onComplete={handleComplete}
					onUncomplete={handleUncomplete}
				/>
			))}
		</div>
	)
}