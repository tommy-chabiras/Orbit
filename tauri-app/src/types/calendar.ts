export enum CalendarStatus {
	None = 0,
	Partial = 1,
	Complete = 2,
	FullWeek = 3,
	FullMonth = 4
}

export type CalendarDay = {
	date: string
	status: CalendarStatus
	totalItems: number
	completedItems: number
}


export type CalendarUpdate = {
	date: string;
	totalChange?: number;
	completedChange?: number;
	futureDays?: boolean;
};