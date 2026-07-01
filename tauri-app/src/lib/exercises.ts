
import api from "./api";

export const getExercises = async () => {
	const res = await api.get("/exercises");
	return res.data;
}

export const getExercise = async (id: number) => {
	const res = await api.get(`/exercises/${id}`);
	return res.data;
}

export const createExercise = async (exercise: any) => {
	const res = await api.post("/exercises", exercise);
	return res.data;
}

export const updateExercise = async (id: number, exercise: any) => {
	const res = await api.put(`/exercises/${id}`, exercise);
	return res.status >= 200 && res.status < 300;
}

export const deleteExercise = async (id: number) => {
	const res = await api.delete(`/exercises/${id}`);
	return res.status >= 200 && res.status < 300;
}


export const updateExerciseOrder = async (orderedIds: number[]) => {
	const res = await api.put("/exercises/order", orderedIds);
	return res.status >= 200 && res.status < 300;

}

// Workout Sessions
export const createSession = async (exerciseId: number, date?: string, notes?: string) => {
	const res = await api.post(`/exercises/${exerciseId}/sessions`, { date, notes });
	return res.data;
}

export const deleteSession = async (exerciseId: number, sessionId: number) => {
	const res = await api.delete(`/exercises/${exerciseId}/sessions/${sessionId}`);
	return res.status >= 200 && res.status < 300;
}


// Sets
export const addSet = async (exerciseId: number, sessionId: number, reps: number, weight: number) => {
	const res = await api.post(`/exercises/${exerciseId}/sessions/${sessionId}/sets`, { reps, weight });
	return res.data;
}

export const updateSet = async (exerciseId: number, sessionId: number, setId: number, reps: number, weight: number) => {
	const res = await api.put(`/exercises/${exerciseId}/sessions/${sessionId}/sets/${setId}`, { reps, weight });
	return res.status >= 200 && res.status < 300;
}

export const deleteSet = async (exerciseId: number, sessionId: number, setId: number) => {
	const res = await api.delete(`/exercises/${exerciseId}/sessions/${sessionId}/sets/${setId}`);
	return res.status >= 200 && res.status < 300;
}