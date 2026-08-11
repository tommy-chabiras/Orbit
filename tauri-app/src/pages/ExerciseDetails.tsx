import { useEffect, useRef, useState } from "react";
import { useParams } from "react-router-dom";
import { addSet, deleteSet, getExerciseDetails, getTodaySession, updateSet } from "../lib/exercises";
import { Exercise, ExerciseDetail, WorkoutSession, WorkoutSet } from "../types/exercise";
import styles from "./ExerciseDetails.module.css"

export default function ExerciseDetails() {
	const { id } = useParams();
	const [todaySession, setTodaySession] = useState<WorkoutSession>();
	const [exercise, setExercise] = useState<ExerciseDetail>();
	const [sets, setSets] = useState<WorkoutSet[]>([]);
	const [setNum, setSetNum] = useState<number>(0);
	const [oldSessions, setOldSessions] = useState<WorkoutSession[]>();
	const tempId = useRef(-1);


	useEffect(() => {
		console.log(todaySession);
	});

	useEffect(() => {
		if (!id) return;

		const fetchData = async () => {
			const [exerciseData, sessionData] = await Promise.all([
				getExerciseDetails(Number(id)),
				getTodaySession(Number(id)),
			]);

			setExercise(exerciseData);
			setTodaySession(sessionData);

			if (exerciseData) {
				const sessions: WorkoutSession[] = exerciseData.sessions;
				const todaySession: WorkoutSession = sessionData;
				if (sessions.length > 0) {

					const isToday = (date: string) => {
						const d = new Date(date);
						const today = new Date();

						return (
							d.getFullYear() === today.getFullYear() &&
							d.getMonth() === today.getMonth() &&
							d.getDate() === today.getDate()
						);
					};

					const oldSessions = sessions.filter((s) => !isToday(s.date) && s.sets.length > 0);

					setOldSessions(oldSessions);

					console.log(oldSessions);

					if (todaySession && todaySession.sets?.length > 0) {
						const mappedSets = todaySession.sets.map((s: WorkoutSet) => ({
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
			}
		}

		fetchData();
	}, [id]);

	const [editing, setEditing] = useState(false);

	function editField() {
		setEditing(true);
	}

	const handleAddSet = async () => {
		const nextSetNum = setNum + 1;

		const set: WorkoutSet = {
			id: tempId.current--,
			setNumber: nextSetNum,
			reps: 0,
			weight: 0,
		};

		setSetNum(nextSetNum);
		setSets(prev => [...prev, set]);

		const created = await addSet(Number(id), todaySession!.id, set);

		setSets(prev =>
			prev.map(s =>
				s.id === set.id
					? { ...s, id: created.id }
					: s
			)
		);
	}

	const handleSetUpdate = async (field: "reps" | "weight", val: number, set: WorkoutSet) => {
		setSets(prev => prev.map((s) => s.id === set.id ? { ...set, [field]: val } : s));
	}

	const handleSetBlur = async (set: WorkoutSet) => {
		if (set.id) {
			await updateSet(Number(id), todaySession!.id, set);
		}

	}

	const handleSetDelete = async (set: WorkoutSet) => {
		if (!todaySession || set.id === undefined) return;

		setSetNum(setNum - 1);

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


							<div className={styles.set_row} key={s.id}>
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
								<button onClick={() => handleSetDelete(s)} className="delete_btn">Delete</button>
							</div>
						))}
					</div>
					<button className={styles.set_btn} onClick={handleAddSet}>Add Set</button>
				</div>
				<div className={styles.bottom_section}>
					<h2>Previous Sessions</h2>
					<div className={styles.session_container} >
						{oldSessions?.map(session => (
							<div className={`${styles.session_card}`} key={session.id}>
								<h3>
									{new Date(session.date).toLocaleDateString("en-CA", {
										month: "long",
										day: "numeric",
										year: "numeric",
									})}
								</h3>
								<div className={styles.card_set}>
									{session.sets.map(set => (
										<div className={styles.set_con} key={set.setNumber}>
											<div>
												<p>Set:</p>
												<p>#{set.setNumber}</p>
											</div>
											<div>
												<p>Reps:</p>
												<p>{set.reps}</p>
											</div>
											<div>
												<p>Weight:</p>
												<p>{set.weight}</p>
											</div>
										</div>
									))}
								</div>
							</div>
						))}
					</div>
				</div>
			</div>
		</>
	);
}