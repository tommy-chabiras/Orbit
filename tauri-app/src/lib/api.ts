const BASE_URL = "http://localhost:5187/api";

const getToken = () => localStorage.getItem("token") ?? sessionStorage.getItem("token")

export const api = {
	get: (path: string) => {
		fetch(`${BASE_URL}${path}`, {
			headers: { Authorization: `Bearer ${getToken()}` }
		}).then(res => res.json())
	},
	post: (path: string, body?: any) => {
		fetch(`${BASE_URL}${path}`, {
			method: "POST",
			headers: { Authorization: `Bearer ${getToken()}` },
			body: body ? JSON.stringify(body) : undefined
		}).then(res => res.json())
	},
	put: (path: string, body?: any) => {
		fetch(`${BASE_URL}${path}`, {
			method: "PUT",
			headers: {
				"Content-Type": "application/json",
				Authorization: `Bearer ${getToken()}`
			},
			body: JSON.stringify(body)
		}).then(res => res.json())
	},
	delete: (path: string) => {
		fetch(`${BASE_URL}${path}`, {
			method: 'DELETE',
			headers: { Authorization: `Bearer ${getToken()}` }
		})
	}
}

export const login = (username: string, password: string) =>
	fetch(`${BASE_URL}/auth/login`, {
		method: "POST",
		headers: { "Content-Type": "application/json" },
		body: JSON.stringify({ username, password })
	}).then(res => res.json())

export const register = (username: string, password: string) =>
	fetch(`${BASE_URL}/auth/register`, {
		method: "POST",
		headers: { "Content-Type": "application/json" },
		body: JSON.stringify({ username, password })
	}).then(res => res.json())