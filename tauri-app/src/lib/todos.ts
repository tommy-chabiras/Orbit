import api from "./api";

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
	console.log(body);
	const res = await api.put(`/todos/${id}`, body)
	return res.status >= 200 && res.status < 300;
}


export const toggleArchive = async (id: number) => {
	const res = await api.patch(`/todos/${id}/toggle-archive`);
	return res.status >= 200 && res.status < 300;
}

export const deleteTodo = async (id: number) => {
	const res = await api.delete(`/todos/${id}`);
	return res.status >= 200 && res.status < 300;
}

export const updateTodosOrder = async (orderedIds: number[]) => {
	const res = await api.put("/todos/order", orderedIds);
	return res.status >= 200 && res.status < 300;
}