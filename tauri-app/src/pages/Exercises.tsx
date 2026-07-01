import { move } from "@dnd-kit/helpers"
import ExerciseCard from "../components/ExerciseCard"
import { createExercise, getExercises, updateExerciseOrder } from "../lib/exercises"
import type { Exercise } from "../types/exercise"
import styles from "./Exercises.module.css"
import { useEffect, useRef, useState } from "react"
import { DragDropProvider } from "@dnd-kit/react"
import { useSortable } from "@dnd-kit/react/sortable"

type SortableProps = {
	exercise: Exercise
	index: number
}


function SortableItem({ exercise, index }: SortableProps) {
	const { ref } = useSortable({ id: exercise.id, index })

	return (
		<ExerciseCard
			ref={ref}
			exercise={exercise}
		/>

	)
}

export default function Exercises() {
	const [exercises, setExercises] = useState<Exercise[]>([]);
	const [loading, setLoading] = useState(true);
	const [expanded, setExpanded] = useState(false);
	const [title, setTitle] = useState("");
	const [description, setDescription] = useState("");
	const prevOrder = useRef<number[]>([]);


	const formRef = useRef<HTMLFormElement>(null);


	const fetchExercises = async () => {
		const data = await getExercises();
		if (data) setExercises(data);
		setLoading(false);
	}

	useEffect(() => {
		fetchExercises()
	}, [])



	const handleCreate = async () => {
		if (!title.trim()) return;

		const newExercise = await createExercise({
			title,
			description
		});

		setExercises(prev => [...prev, newExercise]);

		setTitle("");
		setDescription("");
		setExpanded(false);
	}

	const handleBlur = (e: React.FocusEvent) => {
		if (formRef.current && !formRef.current.contains(e.relatedTarget as Node)) {
			setExpanded(false);
		}
	}

	if (loading) return <p>Loading...</p>;

	return (
		<div>
			<h1>Exercise</h1>
			<div className={styles.wrapper}>

				<div className={`${styles.container} ${expanded ? styles.expanded : ""}`}>
					{!expanded && (

						<button className={styles.add_btn} onClick={() => setExpanded(!expanded)}>
							<svg xmlns="http://www.w3.org/2000/svg" height="35px" viewBox="0 -960 960 960" width="35px" fill="#e3e3e3">
								<path d="M440-440H200v-80h240v-240h80v240h240v80H520v240h-80v-240Z" />
							</svg>
						</button>
					)}
					{expanded && (
						<form className={styles.form} ref={formRef} onBlur={handleBlur} tabIndex={-1}>
							<div className={styles.form_top}>
								<input className={styles.input} type="text" placeholder="Add new exercise..." autoFocus />
								<button className={styles.form_btn}>Add</button>
							</div>
							<textarea placeholder="Enter a description..."></textarea>
						</form>
					)}
				</div>
			</div>
			<div className={styles.exercise_con}>
				<DragDropProvider
					onDragOver={(event: any) => {
						if (!event.operation.source || !event.operation.target) return
						setExercises(prev => move(prev, event))
					}}
					onDragEnd={() => {
						const newOrder = exercises.map(e => e.id)
						updateExerciseOrder(newOrder)
						prevOrder.current = newOrder
					}}
				>

					{exercises.map((exercise, index) => (
						<SortableItem
							key={exercise.id}
							exercise={exercise}
							index={index}
						/>
					))}
				</DragDropProvider>
			</div>

		</div>
	)
}