import { forwardRef, useState } from 'react'
import styles from './TodoItem.module.css'
import { PriorityLabel, Status, StatusLabel, Todo } from '../types/todo'

type Props = {
	todo: Todo
	onStatusChange: (id: number, status: Status) => void
	onDelete: (id: number) => void
}

const formatDate = (date: string) =>
	new Date(date).toLocaleDateString('en-US', {
		year: 'numeric',
		month: 'short',
		day: 'numeric'
	})


const TodoItem = forwardRef<HTMLDivElement, Props>(({ todo, onStatusChange, onDelete }, ref) => {
	const [expanded, setExpanded] = useState(false);

	return (
		<div ref={ref} className={`${styles.item}`}>
			<div className={styles.left}>

				<p className={styles.title}>{todo.title}</p>
				<p className={styles.priority}>{PriorityLabel[todo.priority]}</p>
				<p className={styles.status}>{StatusLabel[todo.status]}</p>

				<p className={styles.deadline}>{todo.deadline ? formatDate(todo.deadline) : 'No deadline'}</p>
			</div>
			<div>

				{todo.description && (
					<p
						className={`${styles.description} ${!expanded ? styles.collapsed : ''}`}
						onClick={() => setExpanded(prev => !prev)}
					>
						{todo.description}
					</p>
				)}
			</div>
			<div>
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