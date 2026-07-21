export type Exercise = {
	id: number
	name: string
	description?: string
	order: number
}

export type ExerciseDetail = {
	id: number
	name: string
	description?: string
	sessions: WorkoutSession[]
}

export type WorkoutSession = {
	id: number
	date: string
	notes?: string
	sets: WorkoutSet[]
}

export type WorkoutSet = {
	id?: number
	setNumber : number
	reps: number
	weight: number
}