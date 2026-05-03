
import { CreateGoalStepDto } from "../types/goal";
import api from "./api";

export const getGoals = async () => {
	const res = await api.get("/goals");
	return res.data;
}

export const createGoal = async (goal: any) => {
	const res = await api.post("/goals", goal);
	return res.data;
}

export const updateGoal = async (id: number, goal: any) => {
	const res = await api.put(`/goals/${id}`, goal);
	return res.status >= 200 && res.status < 300;
}

export const deleteGoal = async (id: number) => {
	const res = await api.delete(`/goals/${id}`);
	return res.status >= 200 && res.status < 300;
}

export const toggleGoalComplete = async (id: number) => {
	const res = await api.patch(`/goals/${id}/toggle`);
	return res.status >= 200 && res.status < 300;
}

export const updateGoalOrder = async (orderedIds: number[]) => {
	const res = await api.put("/goals/order", orderedIds);
	return res.status >= 200 && res.status < 300;

}

// Goal Steps
export const getGoalSteps = async (goalId: number) => {
	const res = await api.get(`/goals/${goalId}/steps`);
	return res.data;
}

export const createGoalStep = async (goalId: number, goalStep: CreateGoalStepDto) => {
	const res = await api.post(`/goals/${goalId}/steps`, goalStep);
	return res.data;
}

export const updateGoalStep = async (goalId: number, id: number, goalStep: any) => {
	const res = await api.put(`/goals/${goalId}/steps/${id}`, goalStep);
	return res.status >= 200 && res.status < 300;
}

export const deleteGoalStep = async (goalId: number, id: number) => {
	const res = await api.delete(`/goals/${goalId}/steps/${id}`);
	return res.status >= 200 && res.status < 300;
}

export const toggleGoalStepComplete = async (goalId: number, id: number) => {
	const res = await api.patch(`/goals/${goalId}/steps/${id}/toggle`);
	return res.status >= 200 && res.status < 300;
}

export const updateGoalStepOrder = async (goalId: number, orderedIds: number[]) => {
	const res = await api.put(`/goals/${goalId}/steps/order`, orderedIds);
	return res.status >= 200 && res.status < 300;
}