import { useState, useRef, useEffect } from "react";
import { Goal } from "../types/goal";
import styles from "./Goals.module.css";
import { DragDropProvider } from "@dnd-kit/react";
import { createGoal, deleteGoal, getGoals, toggleGoalComplete, updateGoalOrder } from "../lib/goals";
import { move } from "@dnd-kit/helpers";
import GoalItem from "../components/GoalItem";
import { useSortable } from "@dnd-kit/react/sortable";

type SortableProps = {
	goal: Goal;
	index: number;
	onDelete: (id: number) => void;
	onToggle: (id: number) => void;
}

function SortableItem({ goal, index, onDelete, onToggle }: SortableProps) {
	const { ref, handleRef } = useSortable({ id: goal.id, index });

	return (
		<GoalItem
			ref={ref}
			handleref={handleRef}
			goal={goal}
			onDelete={onDelete}
			onToggle={onToggle}
		/>
	);
}

export default function Goals() {
	const [goals, setGoals] = useState<Goal[]>([]);
	const [loading, setLoading] = useState(true);
	const [title, setTitle] = useState("");
	const prevOrder = useRef<number[]>([]);

	useEffect(() => {
		fetchGoals();
	}, []);

	const fetchGoals = async () => {
		const data = await getGoals();
		if (data) setGoals(data);
		setLoading(false);
	};

	const handleCreate = async () => {
		if (!title.trim()) return;

		const newGoal = await createGoal({ title });
		setGoals(prev => [...prev, newGoal]);
		setTitle("");
	};

	const handleDelete = async (id: number) => {
		const prev = goals;
		setGoals(prev => prev.filter(g => g.id !== id));

		const success = await deleteGoal(id);
		if (!success) setGoals(prev);
	};

	const handleToggle = async (id: number) => {
		setGoals(prev =>
			prev.map(g => g.id === id ? { ...g, isCompleted: !g.isCompleted } : g)
		);
		await toggleGoalComplete(id);
	};

	if (loading) return <p>Loading...</p>;

	return (
		<div className={styles.container}>
			<h1 className={styles.title}>Life Goals</h1>

			<div className={styles.form}>
				<input
					type="text"
					placeholder="Add new goal..."
					value={title}
					onChange={e => setTitle(e.target.value)}
					onKeyDown={e => e.key === "Enter" && handleCreate()}
					className={styles.input}
				/>
				<button onClick={handleCreate} className={styles.button}>Add</button>
			</div>

			<div className={styles.goal_con}>
				<DragDropProvider
					onDragOver={(event: any) => {
						if (!event.operation.source || !event.operation.target) return;
						setGoals(prev => move(prev, event));
					}}
					onDragEnd={() => {
						const newOrder = goals.map(g => g.id);
						updateGoalOrder(newOrder);
						prevOrder.current = newOrder;
					}}
				>
					{goals.map((goal, index) => (
						<SortableItem
							key={goal.id}
							goal={goal}
							index={index}
							onDelete={handleDelete}
							onToggle={handleToggle}
						/>
					))}
				</DragDropProvider>
			</div>
		</div>
	);
}