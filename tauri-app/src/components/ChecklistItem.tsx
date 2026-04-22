import { forwardRef } from 'react'
import styles from './ChecklistItem.module.css'
import { ChecklistEntry, FrequencyLabel } from '../types/checklist'

type Props = {
	entry: ChecklistEntry
	onComplete: (id: number) => void
	onUncomplete: (id: number) => void
}

const ChecklistItem = forwardRef<HTMLDivElement, Props>(({ entry, onComplete, onUncomplete }, ref) => {
	return (
		<div ref={ref} className={`${styles.item} ${entry.isComplete ? styles.completed : ''}`}>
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
						{!entry.isComplete && (
							<button className={styles.button} onClick={() => onComplete(entry.id)}>+1</button>
						)}
						{entry.currentCount > 0 && (
							<button className={styles.button} onClick={() => onUncomplete(entry.id)}>Undo</button>
						)}
					</>
				)}
				<p className={styles.title}>{entry.title}</p>
				<p className={styles.frequency}>{FrequencyLabel[entry.frequency]}</p>
			</div>
		</div>
	)
})

export default ChecklistItem