import { useState, useEffect } from "react"
import { getChecklist, completeEntry, uncompleteEntry, createChecklistEntry } from "../lib/api"
import { ChecklistEntry, FrequencyValue } from "../types/checklist"
import styles from "./Checklist.module.css"

export default function Checklist() {
	const [entries, setEntries] = useState<ChecklistEntry[]>([])
	const [loading, setLoading] = useState(true)
	const [newTitle, setNewTitle] = useState("")

	const fetchEntries = async () => {
		const data = await getChecklist()
		console.log("checklist data:", data)
		if (data) setEntries(data)
		setLoading(false)
	}
	useEffect(() => {
		fetchEntries()
	}, [])

	const handleComplete = async (id: number) => {
		await completeEntry(id)
		fetchEntries()
	}

	const handleUncomplete = async (id: number) => {
		await uncompleteEntry(id)
		fetchEntries()
	}

	const handleCreate = async () => {
		if (!newTitle.trim()) return
		await createChecklistEntry({ title: newTitle, frequency: FrequencyValue.Daily, targetCount: 1 })
		setNewTitle("")
		fetchEntries()
	}

	if (loading) return <p>Loading...</p>

	return (
		<div className={styles.container}>
			<h2 className={styles.title}>Checklist</h2>

			<div>
				<input
					type="text"
					placeholder="Add new entry..."
					value={newTitle}
					onChange={e => setNewTitle(e.target.value)}
					onKeyDown={e => e.key === "Enter" && handleCreate()}
				/>
				<button onClick={handleCreate}>Add</button>
			</div>

			{entries.map(entry => (
				<div className={styles.entry} key={entry.id}>
					<p>{entry.title}</p>
					<p>{entry.currentCount}/{entry.targetCount}</p>
					<p>{entry.frequency}</p>
					{!entry.isComplete && (
						<button onClick={() => handleComplete(entry.id)}>
							{entry.targetCount === 1 ? "Complete" : "+1"}
						</button>
					)}
					{entry.currentCount > 0 && (
						<button onClick={() => handleUncomplete(entry.id)}>Undo</button>
					)}
				</div>
			))}
		</div>
	)
}