import { useState, useRef } from "react";
import { Priority, PriorityLabel, Status, Todo } from "../types/todo";
import styles from "./Todos.module.css";

export default function Todos() {
	const [todos, setTodos] = useState<Todo[]>([]);
	const [loading, setLoading] = useState(true);
	const [expanded, setExpanded] = useState(false);

	const [title, setTitle] = useState("");
	const [description, setDescription] = useState("");
	const [priority, setPriority] = useState<Priority>(Priority.Low);
	const [deadline, setDeadline] = useState("");

	const formRef = useRef<HTMLDivElement>(null);

	const handleBlur = (e: React.FocusEvent) => {
		if (formRef.current && !formRef.current.contains(e.relatedTarget as Node)) {
			if (!title.trim()) setExpanded(false);
		}
	}

	function handleCreate() {
		if (!title.trim()) return

		setTitle("")
		setDescription("")
		setPriority(Priority.Low)
		setDeadline("")
		setExpanded(false)
	}

	return (
		<div className={styles.container}>
			<h1 className={styles.title}>Todos</h1>

			<div className={styles.form} ref={formRef} onBlur={handleBlur} tabIndex={-1}>
				<div className={styles.mainRow}>
					<input
						type="text"
						placeholder="Add new todo..."
						value={title}
						onChange={e => setTitle(e.target.value)}
						onKeyDown={e => e.key === "Enter" && handleCreate()}
						className={styles.input}
						onFocus={() => setExpanded(true)}
						tabIndex={1}
					/>
					<button
						onClick={handleCreate}
						className={styles.button}
						tabIndex={5}
					>
						Add
					</button>
				</div>

				{expanded && (
					<div className={styles.expanded}>
						<div className={styles.fieldCon}>
							<label htmlFor="description">Description (optional)</label>
							<input
								id="description"
								type="text"
								placeholder="Enter a description..."
								value={description}
								onChange={e => setDescription(e.target.value)}
								className={styles.input}
								tabIndex={2}
							/>
						</div>

						<div className={styles.row}>
							<div className={styles.fieldCon}>
								<label htmlFor="priority">Priority</label>
								<select
									id="priority"
									value={priority}
									onChange={e => setPriority(Number(e.target.value) as Priority)}
									className={styles.select}
									tabIndex={3}
								>
									<option value={Priority.Low}>{PriorityLabel[Priority.Low]}</option>
									<option value={Priority.Medium}>{PriorityLabel[Priority.Medium]}</option>
									<option value={Priority.High}>{PriorityLabel[Priority.High]}</option>
								</select>
							</div>
							<div className={styles.fieldCon}>
								<label htmlFor="deadline">Deadline (optional)</label>
								<input
									id="deadline"
									type="datetime-local"
									value={deadline}
									onChange={e => setDeadline(e.target.value)}
									className={styles.input}
									tabIndex={4}
								/>
							</div>
						</div>
					</div>
				)}
			</div>
		</div>
	)
}