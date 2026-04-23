export enum Priority {
	Low = 0,
	Medium = 1,
	High = 2
}

export const PriorityLabel: Record<Priority, string> = {
	[Priority.Low]: "Low",
	[Priority.Medium]: "Medium",
	[Priority.High]: "High"
}

export enum Status {
	NotStarted = 0,
	InProgress = 1,
	Completed = 2
}

export const StatusLabel: Record<Status, string> = {
	[Status.NotStarted]: "Not Started",
	[Status.InProgress]: "In Progress",
	[Status.Completed]: "Completed"
}

export type Todo = {
	id: number
	title: string
	description?: string
	priority: Priority
	status: Status
	isArchived: boolean
	createdAt: string
	completedAt: string
	deadline: string
	userId: number
	order: number
}