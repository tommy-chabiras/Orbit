export type Frequency = 'Daily' | 'Weekly' | 'Monthly'

export const FrequencyLabel: Record<number, Frequency> = {
  0: 'Daily',
  1: 'Weekly',
  2: 'Monthly'
}

export const FrequencyValue: Record<Frequency, number> = {
  Daily: 0,
  Weekly: 1,
  Monthly: 2
} as const

export type ChecklistEntry = {
	id: number
	title: string
	description?: string
	frequency: number
	targetCount: number
	currentCount: number
	isComplete: boolean
	createdAt: string
	order: number
}
