import { useState, useRef, useEffect } from "react";
import { Priority, PriorityLabel, Status, Todo } from "../types/todo";
import styles from "./Todos.module.css";
import { DragDropProvider } from "@dnd-kit/react"
import { createTodo, deleteTodo, getTodos, updateStatus, updateTodosOrder } from "../lib/api";
import { move } from "@dnd-kit/helpers";
import TodoItem from "../components/TodoItem";
import { useSortable } from "@dnd-kit/react/sortable";

type SortableProps = {
	todo: Todo
	index: number
	onUpdate: (id: number, updates: Partial<Todo>) => void
	onDelete: (id: number) => void
}

export default function Todos() {
	const [todos, setTodos] = useState<Todo[]>([]);
	const [loading, setLoading] = useState(true);
	const [expanded, setExpanded] = useState(false);

	const [title, setTitle] = useState("");
	const [description, setDescription] = useState("");
	const [priority, setPriority] = useState<Priority>(Priority.Low);
	const [deadline, setDeadline] = useState<string | null>(null);

	const formRef = useRef<HTMLDivElement>(null);

	useEffect(() => {
		fetchEntries()
	}, [])

	const handleBlur = (e: React.FocusEvent) => {
		if (formRef.current && !formRef.current.contains(e.relatedTarget as Node)) {
			if (!title.trim()) setExpanded(false);
		}
	}

	const fetchEntries = async () => {
		const data = await getTodos()
		if (data) setTodos(data)
		setLoading(false)
	}

	const handleDelete = async (id: number) => {
		const prev = todos;
		setTodos(prev => prev.filter(t => t.id !== id));

		const success = await deleteTodo(id);

		if (!success) {
			setTodos(prev);
		}
	}

	const handleStatusUpdate = async (id: number, status: Status) => {
		const prev = todos;

		setTodos(prev =>
			prev.map(t =>
				t.id === id ? { ...t, status } : t
			)
		);

		const success = await updateStatus(id, status);

		if (!success) {
			setTodos(prev);
		}
	};

	const handleCreate = async () => {
		if (!title.trim()) return;

		const newTodo = await createTodo({
			title,
			priority,
			description,
			deadline,

		});

		setTodos(prev => [...prev, newTodo]);

		setTitle("");
		setDescription("");
		setPriority(Priority.Low);
		setDeadline(null);
		setExpanded(false);
	}

	const prevOrder = useRef<number[]>([]);


	function SortableItem({ todo, index, onStatusChange, onDelete }: SortableProps) {
		const { ref } = useSortable({ id: todo.id, index })

		return (
			<TodoItem
				ref={ref}
				todo={todo}
				onStatusChange={onStatusChange}
				onDelete={onDelete}
			/>
		)
	}

	if (loading) return <p>Loading...</p>;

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
									type="date"
									value={deadline ?? ""}
									onChange={e => setDeadline(e.target.value || null)}
									className={styles.input}
									tabIndex={4}
								/>
							</div>
						</div>
					</div>
				)}
			</div>
			<div>
				<DragDropProvider
					onDragOver={(event: any) => {
						if (!event.operation.source || !event.operation.target) return
						setTodos(prev => move(prev, event))
					}}
					onDragEnd={() => {
						const newOrder = todos.map(e => e.id)
						updateTodosOrder(newOrder)
						prevOrder.current = newOrder
					}}
				>
					{todos.map((todo, index) => (
						<SortableItem
							key={todo.id}
							todo={todo}
							index={index}
							onStatusChange={handleStatusUpdate}
							onDelete={handleDelete}
						/>
					))}
				</DragDropProvider>
			</div>
		</div>
	)
}