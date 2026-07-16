import { FormEvent, useEffect, useState } from "react";
import { useParams } from "react-router-dom";
import { addSet, createSession, getExerciseDetails, getTodaySession } from "../lib/exercises";
import { Exercise, WorkoutSession, WorkoutSet } from "../types/exercise";
import styles from "./ExerciseDetails.module.css"

export default function ExerciseDetails() {
	const { id } = useParams();
	const [todaySession, setTodaySession] = useState<WorkoutSession>();
	const [exercise, setExercise] = useState<Exercise>();
	const [notes, setNotes] = useState("");
	const [sets, setSets] = useState<WorkoutSet[]>([{ reps: 0, weight: 0 }]);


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
				setSets(sessionData.sets.map((s: any) => ({ id: s.id, reps: s.reps, weight: s.weight })));
			}
		}

		fetchData();
	}, [id]);

	const [editing, setEditing] = useState(false);

	function editField() {
		setEditing(true);
	}

	const addRow = async (e?: FormEvent) => {
		e?.preventDefault();
		setSets(prev => [...prev, { reps: 0, weight: 0 }]);
		addSet(Number(id), todaySession!.id , 0, 0);
	}


	const changeSet = async (field: "reps" | "weight", val: number, index?: number) => {
		if (index) {
			setSets(prev => prev.map((s, i) => i == index ? { ...s, [field]: val } : s));
		}
		else {
			addRow();
		}
	}



	if (!exercise) return <p>Loading...</p>;

	return (
		<>
			<div>
				<h1>{exercise.name}</h1>
				{exercise.description && <p>{exercise.description}</p>}


				<div className={styles.set_container}>

					<div className={styles.set_row}>
						<div className={styles.input_con}>
							<label>Weight</label>
							<input className={`${styles.input} input`}
								value={sets[sets.length - 1].weight}
								onChange={(e) => changeSet("weight", Number(e.target.value))}
							/>
						</div>
						<div className={styles.input_con}>
							<label>Reps</label>
							<input
								className={`${styles.input} input`}
								value={sets[sets.length - 1].reps}
								onChange={(e) => changeSet("reps", Number(e.target.value))}
							/>
						</div>
					</div>
					<button className={styles.set_btn} onClick={addRow}>Add Set</button>
				</div>
				<div>

				</div>
			</div>
		</>
	);
}