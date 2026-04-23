import axios from "axios";

const api = axios.create({
	baseURL: "http://localhost:5187/api"
})

api.interceptors.request.use((config) => {
	const token = localStorage.getItem("token") ?? sessionStorage.getItem("token");
	if (token) config.headers.Authorization = `Bearer ${token}`;
	return config;
})

export const login = (username: string, password: string) =>
	api.post("/auth/login", { username, password }).then(res => res.data);

export const register = (username: string, password: string) =>
	api.post("/auth/register", { username, password }).then(res => res.data);


// checklist
export const getChecklist = () => api.get("/checklist").then(res => res.data)
export const getChecklistEntry = (id: number) => api.get(`/checklist/${id}`).then(res => res.data)
export const createChecklistEntry = (body: any) => api.post("/checklist", body).then(res => res.data)
export const updateChecklistEntry = (id: number, body: any) => api.put(`/checklist/${id}`, body).then(res => res.data)
export const deleteChecklistEntry = (id: number) => api.delete(`/checklist/${id}`)

export const completeEntry = async (id: number) => {
	try {
		await api.post(`/checklist/${id}/complete`);
		return true;
	} catch {
		return false;
	}
}

export const uncompleteEntry = async (id: number) => {
	try {
		await api.delete(`/checklist/${id}/uncomplete`);
		return true;
	} catch {
		return false;
	}
}

export const updateChecklistOrder = (orderedIds: number[]) =>
	api.put("/checklist/order", orderedIds);



// Todos
export const getTodos = () => {
	api.get("/todos").then(res => res.data);
}

export const getTodo = (id: number) => {
	api.get(`/todos/${id}`).then(res => res.data);
}

export const createTodo = (body: any) => {
	api.post("/todos", body).then(res => res.data);
}

export const updateTodo = (id: number, body: any) => {
	api.put(`/todos/${id}`, body).then(res => res.data);
}

export const updateStatus = (id: number, status: number) => {
	api.patch(`/todos/${id}/status`, status);
}

export const toggleArchive = (id: number) => {
	api.patch(`/todos/${id}/toggle-archive`);
}

export const deleteTodo = (id: number) => {
	api.delete(`/todos/${id}`);
}