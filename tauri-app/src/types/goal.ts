export type GoalStep = {
    id: number;
    title: string;
    isCompleted: boolean;
    order: number;
}

export type Goal = {
    id: number;
    title: string;
    isCompleted: boolean;
    order: number;
    steps: GoalStep[];
}

export type CreateGoalStepDto = {
	title: string;
};