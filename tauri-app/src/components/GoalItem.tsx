import { forwardRef, useState } from "react";
import styles from "./GoalItem.module.css";
import { Goal, GoalStep } from "../types/goal";
import { createGoalStep, deleteGoalStep, toggleGoalStepComplete } from "../lib/goals";

type Props = {
	goal: Goal;
	onDelete: (id: number) => void;
	onToggle: (id: number) => void;
}

const GoalItem = forwardRef<HTMLDivElement, Props>(
	({ goal, onDelete, onToggle }, ref) => {
		const [expanded, setExpanded] = useState(false);
		const [steps, setSteps] = useState<GoalStep[]>(goal.steps ?? []);
		const [newStep, setNewStep] = useState("");


		console.log(steps);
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
			<div ref={ref} className={styles.item}>
				<div className={styles.header}>
					<div className={styles.left}>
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
							className={styles.deleteButton}
							onClick={() => onDelete(goal.id)}
						>
							Delete
						</button>
					</div>
				</div>

				{expanded && (
					<div className={styles.steps}>
						{steps.map(step => (
							<div key={step.id} className={styles.step}>
								<input
									type="checkbox"
									checked={step.isCompleted}
									onChange={() => handleToggleStep(step.id)}
									className={styles.checkbox}
								/>
								<span className={`${styles.stepTitle} ${step.isCompleted ? styles.completed : ""}`}>
									{step.title}
								</span>
								<button
									className={styles.deleteButton}
									onClick={() => handleDeleteStep(step.id)}
								>
									✕
								</button>
							</div>
						))}

						<div className={styles.addStep}>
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