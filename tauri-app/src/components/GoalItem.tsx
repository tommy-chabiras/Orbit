import { forwardRef, useRef, useState } from "react";
import styles from "./GoalItem.module.css";
import { Goal, GoalStep } from "../types/goal";
import { createGoalStep, deleteGoalStep, toggleGoalStepComplete, updateGoalStepOrder } from "../lib/goals";
import { useSortable } from "@dnd-kit/react/sortable";
import { DragDropProvider } from "@dnd-kit/react";
import { move } from "@dnd-kit/helpers";

type Props = {
	goal: Goal;
	onDelete: (id: number) => void;
	onToggle: (id: number) => void;
	handleref: any;
}

type SortableProps = {
	step: GoalStep;
	index: number;
	onDelete: (id: number) => void;
	onToggle: (id: number) => void;
}

function SortableItem({ step, index, onDelete, onToggle }: SortableProps) {
	const { ref, handleRef } = useSortable({ id: step.id, index });

	return (
		<div className={styles.step} ref={ref}>
			<div ref={handleRef} className={styles.drag_area}></div>
			<div className={styles.step_left}>
				<input
					type="checkbox"
					checked={step.isCompleted}
					onChange={() => onToggle(step.id)}
					className={styles.step_checkbox}
				/>
				<span className={`${styles.step_title} ${step.isCompleted ? styles.completed : ""}`}>
					{step.title}
				</span>
			</div>
			<button
				className={`${styles.step_delete} delete_btn`}
				onClick={() => onDelete(step.id)}
			>
				✕
			</button>
		</div>
	);
}


const GoalItem = forwardRef<HTMLDivElement, Props>(
	({ goal, onDelete, onToggle, handleref }, ref) => {
		const [expanded, setExpanded] = useState(false);
		const [steps, setSteps] = useState<GoalStep[]>(goal.steps ?? []);
		const [newStep, setNewStep] = useState("");
		const prevOrder = useRef<number[]>([]);


		const handleAddStep = async () => {
			if (!newStep.trim()) return;

			const step = await createGoalStep(goal.id, {
				title: newStep
			});

			setSteps(prev => [...prev, step]);
			setNewStep("");
		};

		const handleToggleStep = async (stepId: number) => {
			setSteps(prev =>
				prev.map(s => s.id === stepId ? { ...s, isCompleted: !s.isCompleted } : s)
			);
			await toggleGoalStepComplete(goal.id, stepId);
		};

		const handleDeleteStep = async (stepId: number) => {
			setSteps(prev => prev.filter(s => s.id !== stepId));
			await deleteGoalStep(goal.id, stepId);
		};

		return (
			<div ref={ref} className={`${styles.item} card`}>
				<div className={styles.header} >
					<div ref={handleref} className={styles.drag_area}></div>
					<div className={styles.left} >
						<input
							type="checkbox"
							checked={goal.isCompleted}
							onChange={() => onToggle(goal.id)}
							className={styles.checkbox}
						/>
						<span className={`${styles.title} ${goal.isCompleted ? styles.completed : ""}`}>
							{goal.title}
						</span>
					</div>

					<div className={styles.actions}>
						<button
							className={styles.expandButton}
							onClick={() => setExpanded(prev => !prev)}
						>
							{expanded ? "▲" : "▼"}
						</button>
						<button
							className={`${styles.deleteButton} delete_btn`}
							onClick={() => onDelete(goal.id)}
						>
							Delete
						</button>
					</div>
				</div>

				{expanded && (
					<div className={styles.steps}>
						<DragDropProvider
							onDragOver={(event: any) => {
								if (!event.operation.source || !event.operation.target) return;
								setSteps(prev => move(prev, event))
							}}
							onDragEnd={() => {
								const newOrder = steps.map(s => s.id);
								updateGoalStepOrder(goal.id, newOrder);
								prevOrder.current = newOrder;
							}}
						>

							{steps.map((step, index) => (
								<SortableItem
									key={step.id}
									step={step}
									index={index}
									onDelete={handleDeleteStep}
									onToggle={handleToggleStep}
								/>
							))}
						</DragDropProvider>

						<div className={styles.add_step}>
							<input
								type="text"
								placeholder="Add a step..."
								value={newStep}
								onChange={e => setNewStep(e.target.value)}
								onKeyDown={e => e.key === "Enter" && handleAddStep()}
								className={styles.input}
							/>
							<button onClick={handleAddStep} className={styles.button}>Add</button>
						</div>
					</div>
				)}
			</div>
		);
	}
);

export default GoalItem;