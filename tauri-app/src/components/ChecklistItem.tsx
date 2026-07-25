import { forwardRef } from 'react'
import styles from './ChecklistItem.module.css'
import { ChecklistEntry, FrequencyLabel } from '../types/checklist'

type Props = {
	entry: ChecklistEntry
	onComplete: (id: number) => void
	onUncomplete: (id: number) => void
	onDelete: (id: number) => void
}

const ChecklistItem = forwardRef<HTMLDivElement, Props>(({ entry, onComplete, onUncomplete, onDelete }, ref) => {
	return (
		<div ref={ref} className={`${styles.item} card`}>
			<div className={styles.left}>
				{entry.targetCount === 1 ? (
					<input
						type="checkbox"
						className={styles.checkbox}
						checked={entry.isComplete}
						onChange={() => entry.isComplete ? onUncomplete(entry.id) : onComplete(entry.id)}
					/>
				) : (
					<>
						<p className={styles.count}>{entry.currentCount}/{entry.targetCount}</p>
						<div className={styles.btn_con}>
							{!entry.isComplete && (
								<button className={styles.button} onClick={() => onComplete(entry.id)}>+1</button>
							)}
							{entry.currentCount > 0 && (
								<button className={styles.button} onClick={() => onUncomplete(entry.id)}>-1</button>
							)}
						</div>
					</>
				)}
			</div>
				<div className={styles.centre}>
					<p className={`${styles.title}  ${entry.isComplete ? "completed" : ''}`}>{entry.title}</p>
				</div>
			<div className={styles.right}>
				<p className={styles.frequency}>{FrequencyLabel[entry.frequency]}</p>
				<button
					className="delete_btn"
					onClick={() => onDelete(entry.id)}
				>
					Delete
				</button>
			</div>
		</div>
	)
})

export default ChecklistItem