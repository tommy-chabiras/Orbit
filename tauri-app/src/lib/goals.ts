
import { CreateGoalStepDto, GoalStep } from "../types/goal";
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
    return res.data;
}

export const deleteGoal = async (id: number) => {
    return await api.delete(`/goals/${id}`);
}

export const toggleGoalComplete = async (id: number) => {
	return await api.patch(`/goals/${id}/toggle`);
}

export const updateGoalOrder = async (orderedIds: number[]) => {
	await api.put("/goals/order", orderedIds);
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

export const updateGoalStep = async (goalId: number, id: number , goalStep: any) => {
    const res = await api.put(`/goals/${goalId}/steps/${id}`, goalStep);
    return res.data;
}

export const deleteGoalStep = async (goalId: number, id: number) => {
	return await api.delete(`/goals/${goalId}/steps/${id}`);
}

export const toggleGoalStepComplete = async (goalId: number, id: number) => {
	return await api.patch(`/goals/${goalId}/steps/${id}/toggle`);
}

export const updateGoalStepOrder = async (goalId: number, orderedIds: number[]) => {
	await api.put(`/goals/${goalId}/steps/order`, orderedIds);
}