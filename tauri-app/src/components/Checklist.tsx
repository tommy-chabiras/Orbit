import { useState, useEffect, useRef } from "react"
import { getChecklist, completeEntry, uncompleteEntry, createChecklistEntry, updateChecklistOrder, deleteChecklistEntry } from "../lib/api"
import { ChecklistEntry, Frequency, FrequencyValue } from "../types/checklist"
import styles from "./Checklist.module.css"
import ChecklistItem from "./ChecklistItem"
import { useSortable } from "@dnd-kit/react/sortable"
import { DragDropProvider } from "@dnd-kit/react"
import { move } from '@dnd-kit/helpers'

type SortableProps = {
	entry: ChecklistEntry
	index: number
	onComplete: (id: number) => void
	onUncomplete: (id: number) => void
	onDelete: (id: number) => void
}

type Props = {
	onComplete?: () => void
}

function SortableItem({ entry, index, onComplete, onUncomplete, onDelete }: SortableProps) {
	const { ref } = useSortable({ id: entry.id, index })

	return (
		<ChecklistItem
			ref={ref}
			entry={entry}
			onComplete={onComplete}
			onUncomplete={onUncomplete}
			onDelete={onDelete}
		/>
	)
}



export default function Checklist({ onComplete }: Props) {
	const [entries, setEntries] = useState<ChecklistEntry[]>([]);
	const [loading, setLoading] = useState(true);
	const [newTitle, setNewTitle] = useState("");
	const [frequency, setFrequency] = useState<Frequency>('Daily');
	const [targetCount, setTargetCount] = useState(1);
	const [adding, setAdding] = useState(false);
	const prevOrder = useRef<number[]>([]);


	const fetchEntries = async () => {
		const data = await getChecklist();
		if (data) setEntries(data);
		setLoading(false);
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
		else onComplete?.();
	};
	const handleDelete = async (id: number) => {
		const prev = entries;
		setEntries(prev => prev.filter(e => e.id !== id));

		const success = await deleteChecklistEntry(id);

		if (!success) {
			setEntries(prev);
		}
		else onComplete?.();
	}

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
		else onComplete?.();
	};

	const handleCreate = async () => {
		if (!newTitle.trim()) return;
		const newEntry = await createChecklistEntry({
			title: newTitle,
			frequency: FrequencyValue[frequency],
			targetCount
		});
		setEntries(prev => [...prev, newEntry]);


		setNewTitle("");
		setFrequency('Daily');
		setTargetCount(1);
	}


	if (loading) return <p>Loading...</p>;

	return (
		<div className={styles.container}>
			<div className={styles.upperSection}>

				<h2 className={styles.title}>Checklist</h2>

				<button className={styles.btn} onClick={() => setAdding(!adding)}>
					<svg xmlns="http://www.w3.org/2000/svg" height="35px" viewBox="0 -960 960 960" width="35px" fill="#e3e3e3">
						<path d="M440-440H200v-80h240v-240h80v240h240v80H520v240h-80v-240Z" />
					</svg>
				</button>
			</div>
			{adding &&
				<form className={styles.form}>
					<input
						type="text"
						placeholder="Add new entry..."
						value={newTitle}
						onChange={e => setNewTitle(e.target.value)}
						className={styles.titleInput}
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
						className={styles.targetInput}
					/>

					<button onClick={handleCreate} className={styles.button}>Add</button>
				</form>
			}
			<div>

				<DragDropProvider
					onDragOver={(event: any) => {
						if (!event.operation.source || !event.operation.target) return
						setEntries(prev => move(prev, event))
					}}
					onDragEnd={() => {
						const newOrder = entries.map(e => e.id)
						updateChecklistOrder(newOrder)
						prevOrder.current = newOrder
					}}
				>
					{entries.map((entry, index) => (
						<SortableItem
							key={entry.id}
							entry={entry}
							index={index}
							onComplete={handleComplete}
							onUncomplete={handleUncomplete}
							onDelete={handleDelete}
						/>
					))}
				</DragDropProvider>
			</div>
		</div>
	)
}