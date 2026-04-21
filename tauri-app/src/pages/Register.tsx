import { useState } from "react"
import { useNavigate } from "react-router-dom"
import { register } from "../lib/api"

export default function Register() {
	const navigate = useNavigate()
	const [username, setUsername] = useState("")
	const [password, setPassword] = useState("")
	const [error, setError] = useState("")
	const [loading, setLoading] = useState(false)

	const handleRegister = async () => {
		setLoading(true)
		setError("")
		try {
			const data = await register(username, password)
			if (data.token) {
				localStorage.setItem("token", data.token)
				navigate("/")
			} else {
				setError("Registration failed")
			}
		} catch {
			setError("Something went wrong")
		} finally {
			setLoading(false)
		}
	}

	return (
		<div>
			<h1>Register</h1>
			<input type="text" placeholder="Username" value={username} onChange={e => setUsername(e.target.value)} />
			<input type="password" placeholder="Password" value={password} onChange={e => setPassword(e.target.value)} />
			<button onClick={handleRegister} disabled={loading}>{loading ? "Registering..." : "Register"}</button>
			{error && <p>{error}</p>}
			<p>Already have an account? <button onClick={() => navigate("/login")}>Login</button></p>
		</div>
	)
}