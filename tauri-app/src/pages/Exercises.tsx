import { move } from "@dnd-kit/helpers"
import ExerciseCard from "../components/ExerciseCard"
import { createExercise, deleteExercise, getExercises, updateExerciseOrder } from "../lib/exercises"
import type { Exercise } from "../types/exercise"
import styles from "./Exercises.module.css"
import { useEffect, useRef, useState } from "react"
import { DragDropProvider } from "@dnd-kit/react"
import { useSortable } from "@dnd-kit/react/sortable"

type SortableProps = {
	exercise: Exercise
	index: number
	onContextMenu: (e: React.MouseEvent, id: number) => void;
}

type MenuState =
	| null
	| {
		x: number;
		y: number;
		exerciseId?: number;
	};

function SortableItem({ exercise, index, onContextMenu }: SortableProps) {
	const { ref } = useSortable({ id: exercise.id, index })

	return (
		<ExerciseCard
			ref={ref}
			exercise={exercise}
			onContextMenu={(e) => onContextMenu(e, exercise.id)}
		/>

	)
}

export default function Exercises() {
	const [exercises, setExercises] = useState<Exercise[]>([]);
	const [loading, setLoading] = useState(true);
	const [expanded, setExpanded] = useState(false);
	const [name, setName] = useState("");
	const [description, setDescription] = useState("");
	const prevOrder = useRef<number[]>([]);
	const [menu, setMenu] = useState<MenuState>(null);


	const onContextMenu = (e: React.MouseEvent, id: number) => {
		e.preventDefault();

		setMenu({
			x: e.clientX,
			y: e.clientY,
			exerciseId: id,
		});
	};

	const formRef = useRef<HTMLFormElement>(null);


	const fetchExercises = async () => {
		const data = await getExercises();
		if (data) setExercises(data);
		setLoading(false);
	}

	useEffect(() => {
    fetchExercises();
}, []);

	useEffect(() => {
		const handlePointerDown = (e: PointerEvent) => {
			if (!menu) return;

			if (e.button === 0 || e.button === 2) {
				setMenu(null);
				return;
			}
		};

		window.addEventListener("pointerdown", handlePointerDown);

		return () => {
			window.removeEventListener("pointerdown", handlePointerDown);
		};
	}, [menu])



	const handleCreate = async (e: any) => {
		e.preventDefault();

		if (!name.trim()) return;

		const newExercise = await createExercise({
			name,
			description
		});

		setExercises(prev => [...prev, newExercise]);

		setName("");
		setDescription("");
		setExpanded(false);
	}

	const handleDelete = async (id: number) => {

		const prev = exercises;
		setExercises(prev => prev.filter(p => p.id !== id));



		const success = await deleteExercise(id);
		if (!success) setExercises(prev);
		setMenu(null);
	}

	const handleBlur = (e: React.FocusEvent) => {
		if (formRef.current && !formRef.current.contains(e.relatedTarget as Node)) {
			setExpanded(false);
		}
	}

	if (loading) return <p>Loading...</p>;

	return (
		<div >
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
						<form onSubmit={handleCreate} className={styles.form} ref={formRef} onBlur={handleBlur} tabIndex={-1}>
							<div className={styles.form_top}>
								<input className={styles.input} type="text" placeholder="Add new exercise..." onChange={(e) => setName(e.target.value)} autoFocus />
								<button type="submit" className={styles.form_btn}>Add</button>
							</div>
							<textarea placeholder="Enter a description..." onChange={(e) => setDescription(e.target.value)}></textarea>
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
							onContextMenu={onContextMenu}
						/>
					))}
				</DragDropProvider>
			</div>
			{menu && (
				<div
					className="contextMenu"
					style={{
						position: "fixed",
						top: menu.y,
						left: menu.x,
					}}
					onPointerDown={(e) => e.stopPropagation()}
					onClick={(e) => e.stopPropagation()}
				>
					{menu?.exerciseId != null && (
						<>
							<button onClick={async () => {
								const id = menu.exerciseId!;
								setMenu(null);
								await handleDelete(id);
							}}>
								Delete
							</button>

							<button onClick={() => handleUpdate(menu.exerciseId!)}>
								Edit
							</button>
						</>
					)}
				</div>
			)
			}
		</div >
	)
}