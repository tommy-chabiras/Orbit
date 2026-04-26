import axios from "axios";

const api = axios.create({
	baseURL: "http://localhost:5187/api"
})

api.interceptors.request.use((config) => {
	const token = localStorage.getItem("token") ?? sessionStorage.getItem("token");
	if (token) config.headers.Authorization = `Bearer ${token}`;
	return config;
})

export default api;

// Auth
export const login = async (username: string, password: string) => {
	const res = await api.post("/auth/login", { username, password })
	return res.data
}

export const register = async (username: string, password: string) => {
	const res = await api.post("/auth/register", { username, password })
	return res.data
}

// Checklist
export const getChecklist = async () => {
	const res = await api.get("/checklist")
	return res.data
}

export const getChecklistEntry = async (id: number) => {
	const res = await api.get(`/checklist/${id}`)
	return res.data
}

export const createChecklistEntry = async (body: any) => {
	const res = await api.post("/checklist", body)
	return res.data
}

export const updateChecklistEntry = async (id: number, body: any) => {
	const res = await api.put(`/checklist/${id}`, body)
	return res.data
}

export const deleteChecklistEntry = async (id: number) => {
	return await api.delete(`/checklist/${id}`)
}

export const completeEntry = async (id: number) => {
	try {
		await api.post(`/checklist/${id}/complete`)
		return true
	} catch {
		return false
	}
}

export const uncompleteEntry = async (id: number) => {
	try {
		await api.delete(`/checklist/${id}/uncomplete`)
		return true
	} catch {
		return false
	}
}

export const updateChecklistOrder = async (orderedIds: number[]) => {
	await api.put("/checklist/order", orderedIds)
}


export const getCalendar = async (year: number) => {
	const res = await api.get(`/checklist/calendar?year=${year}`)
	return res.data
}

// Todos
export const getTodos = async () => {
	const res = await api.get("/todos")
	return res.data
}

export const getTodo = async (id: number) => {
	const res = await api.get(`/todos/${id}`)
	return res.data
}

export const createTodo = async (body: any) => {
	const res = await api.post("/todos", {
		...body,
		deadline: body.deadline ? new Date(body.deadline).toISOString() : null
	})
	return res.data
}

export const updateTodo = async (id: number, body: any) => {
	const res = await api.put(`/todos/${id}`, body)
	return res.data
}

export const updateStatus = async (id: number, status: number) => {
	return await api.patch(`/todos/${id}/status`, { status });
}

export const toggleArchive = async (id: number) => {
	return await api.patch(`/todos/${id}/toggle-archive`);
}

export const deleteTodo = async (id: number) => {
	return await api.delete(`/todos/${id}`);
}

export const updateTodosOrder = async (orderedIds: number[]) => {
	await api.put("/todos/order", orderedIds);
}