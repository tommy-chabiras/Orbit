export type Frequency = "Daily" | "Weekly" | "Monthly"

export const FrequencyValue = {
  Daily: 0,
  Weekly: 1,
  Monthly: 2
} as const

export type ChecklistEntry = {
	id: number
	title: string
	description?: string
	frequency: Frequency
	targetCount: number
	currentCount: number
	isComplete: boolean
	createdAt: string
}