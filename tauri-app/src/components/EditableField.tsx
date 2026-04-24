import { useState } from 'react'

type EditableFieldProps<T> = {
	value: T
	onSave: (value: T) => void
	renderDisplay: (value: T) => React.ReactNode
	type?: 'text' | 'textarea' | 'select' | 'date'
	options?: { label: string; value: any }[] // for select
	className?: string
}

export default function EditableField<T>({
	value,
	onSave,
	renderDisplay,
	type = 'text',
	options = [],
	className
}: EditableFieldProps<T>) {

	const [editing, setEditing] = useState(false)
	const [localValue, setLocalValue] = useState<any>(value)

	const startEdit = () => {
		setLocalValue(value)
		setEditing(true)
	}

	const save = () => {
		setEditing(false)
		if (localValue !== value) {
			onSave(localValue)
		}
	}

	const cancel = () => {
		setEditing(false)
		setLocalValue(value)
	}

	const handleKeyDown = (e: React.KeyboardEvent) => {
		if (e.key === 'Enter') save()
		if (e.key === 'Escape') cancel()
	}

	// handle blur properly (only when leaving whole container)
	const handleBlurCapture = (e: React.FocusEvent) => {
		if (!e.currentTarget.contains(e.relatedTarget as Node)) {
			save()
		}
	}

	if (!editing) {
		return (
			<span className={className} onDoubleClick={startEdit}>
				{renderDisplay(value)}
			</span>
		)
	}

	return (
		<div tabIndex={-1} onBlurCapture={handleBlurCapture} className={className}>
			{type === 'text' && (
				<input
					value={localValue}
					onChange={e => setLocalValue(e.target.value)}
					onKeyDown={handleKeyDown}
					autoFocus
				/>
			)}

			{type === 'textarea' && (
				<textarea
					value={localValue}
					onChange={e => setLocalValue(e.target.value)}
					onKeyDown={handleKeyDown}
					autoFocus
				/>
			)}

			{type === 'date' && (
				<input
					type="date"
					value={localValue || ''}
					onChange={e => setLocalValue(e.target.value)}
					onKeyDown={handleKeyDown}
					autoFocus
				/>
			)}

			{type === 'select' && (
				<select
					value={localValue}
					onChange={(e) => {
						const val = e.target.value as unknown as T
						setLocalValue(val)
						onSave(val) // instant save for dropdown
						setEditing(false)
					}}
					autoFocus
				>
					{options.map(opt => (
						<option key={opt.value} value={opt.value}>
							{opt.label}
						</option>
					))}
				</select>
			)}
		</div>
	)
}