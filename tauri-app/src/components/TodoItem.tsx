import { forwardRef, useState } from 'react'
import styles from './TodoItem.module.css'
import EditableField from './EditableField'
import { PriorityLabel, Status, StatusLabel, Todo, Priority } from '../types/todo'

type Props = {
	todo: Todo
	onDelete: (id: number) => void
	onUpdate: (id: number, updates: Partial<Todo>) => void
}

const formatDate = (date: string) => {
	const [year, month, day] = date.split('T')[0].split('-');

	return new Date(Number(year), Number(month) - 1, Number(day))
		.toLocaleDateString('en-US', {
			year: 'numeric',
			month: 'short',
			day: 'numeric'
		});
};

const TodoItem = forwardRef<HTMLDivElement, Props>(
	({ todo, onDelete, onUpdate }, ref) => {

		const [expanded, setExpanded] = useState(false)


		return (
			<div ref={ref} className={`${styles.item} card`}>
				<div className={styles.left}>

					<EditableField
						value={todo.title}
						onSave={(val) => onUpdate(todo.id, { title: val })}
						className={styles.title}
						renderDisplay={(v) => v}
					/>

					<EditableField
						value={todo.priority}
						type="select"
						options={(Object.values(Priority)
							.filter(v => typeof v === "number") as Priority[])
							.map((p) => ({
								value: p,
								label: PriorityLabel[p]
							}))}
						onSave={(val) => onUpdate(todo.id, { priority: Number(val) as Priority })}
						className={styles.priority}
						renderDisplay={(v) => PriorityLabel[v]}
					/>

					<EditableField
						value={todo.status}
						type="select"
						options={(Object.values(Status)
							.filter(v => typeof v === "number") as Status[])
							.map((s) => ({
								value: s,
								label: StatusLabel[s]
							}))}
						onSave={(val) => onUpdate(todo.id, { status: Number(val) as Status })}
						className={styles.status}
						renderDisplay={(v) => StatusLabel[v]}
					/>


					<EditableField
						value={todo.deadline ? todo.deadline.slice(0, 10) : ''}
						type="date"
						onSave={(val) => onUpdate(todo.id, { deadline: val })}
						className={styles.deadline}
						renderDisplay={(v) => (
							v ? formatDate(v) : 'No deadline'
						)}
					/>
				</div>

				<div className={styles.centre}>
					{todo.description && (
						<EditableField
							value={todo.description}
							type="textarea"
							onSave={(val) => onUpdate(todo.id, { description: val })}
							className={`${styles.description} ${!expanded ? styles.collapsed : ''}`}
							renderDisplay={(v) => (
								<p onClick={() => setExpanded(prev => !prev)}>
									{v}
								</p>
							)}
						/>
					)}
				</div>

				<div className={styles.right}>
					<button
						className={styles.deleteButton}
						onClick={() => onDelete(todo.id)}
					>
						Delete
					</button>
				</div>
			</div>
		)
	})

export default TodoItem