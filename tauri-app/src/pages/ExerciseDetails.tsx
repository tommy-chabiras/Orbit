import { useEffect, useState } from "react";
import { useParams } from "react-router-dom";
import { addSet, deleteSet, getExerciseDetails, getTodaySession, updateSet } from "../lib/exercises";
import { Exercise, WorkoutSession, WorkoutSet } from "../types/exercise";
import styles from "./ExerciseDetails.module.css"

export default function ExerciseDetails() {
	const { id } = useParams();
	const [todaySession, setTodaySession] = useState<WorkoutSession>();
	const [exercise, setExercise] = useState<Exercise>();
	const [sets, setSets] = useState<WorkoutSet[]>([]);
	const [setNum, setSetNum] = useState<number>(0);


	useEffect(() => {
		if (!id) return;

		const fetchData = async () => {
			const [exerciseData, sessionData] = await Promise.all([
				getExerciseDetails(Number(id)),
				getTodaySession(Number(id))
			]);
			setExercise(exerciseData);
			setTodaySession(sessionData);

			if (sessionData?.sets?.length > 0) {
				const mappedSets = sessionData.sets.map((s: WorkoutSet) => ({
					id: s.id,
					reps: s.reps,
					weight: s.weight,
					setNumber: s.setNumber
				}));
				setSets(mappedSets);

				const maxSetNum = Math.max(...mappedSets.map((s: WorkoutSet) => s.setNumber));
				setSetNum(maxSetNum);
			}

		}

		fetchData();
	}, [id]);

	const [editing, setEditing] = useState(false);

	function editField() {
		setEditing(true);
	}


	useEffect(() => {
		console.log(sets);
	}, [sets])

	const handleAddSet = async () => {
		const nextSetNum = setNum + 1;

		const set: WorkoutSet = {
			setNumber: nextSetNum,
			reps: 0,
			weight: 0,
		};
		
		setSetNum(nextSetNum);
		setSets(prev => [...prev, set]);

		const created = await addSet(Number(id), todaySession!.id, set);
		setSets(prev => prev.map((s) => s.setNumber === set.setNumber ? { ...s, id: created.id } : s));
	}

	const handleSetUpdate = async (field: "reps" | "weight", val: number, set: WorkoutSet) => {
		setSets(prev => prev.map((s) => s.setNumber === set.setNumber ? { ...set, [field]: val } : s));
	}

	const handleSetBlur = async (set: WorkoutSet) => {
		if (set.id) {
			await updateSet(Number(id), todaySession!.id, set);
		}

	}

	const handleSetDelete = async (set: WorkoutSet) => {
		if (!todaySession || set.id === undefined) return;

		setSets(prev => prev.filter(s => s.id !== set.id));

		await deleteSet(Number(id), todaySession.id, set.id);
	}


	if (!exercise) return <p>Loading...</p>;

	return (
		<>
			<div className={styles.container}>
				<h1>{exercise.name}</h1>
				{exercise.description && <p>{exercise.description}</p>}

				<div className={styles.set_container} >
					<div className={styles.row_container} >
						{sets.map(s => (


							<div className={styles.set_row} key={s.setNumber}>
								<div className={styles.input_con}>
									<label>Weight</label>
									<input className={`${styles.input} input`}
										value={s.weight}
										onChange={(e) => handleSetUpdate("weight", Number(e.target.value), s)}
										onBlur={() => handleSetBlur(s)}
									/>
								</div>
								<div className={styles.input_con}>
									<label>Reps</label>
									<input
										className={`${styles.input} input`}
										value={s.reps}
										onChange={(e) => handleSetUpdate("reps", Number(e.target.value), s)}
										onBlur={() => handleSetBlur(s)}
									/>
								</div>
								<button onClick={() => handleSetDelete(s)}>Delete</button>
							</div>
						))}
					</div>
					<button className={styles.set_btn} onClick={handleAddSet}>Add Set</button>
				</div>
				<div>

				</div>
			</div>
		</>
	);
}