import { useState } from "react"
import { useNavigate } from "react-router-dom"
import { login } from "../lib/api"
import styles from "./Login.module.css";

type LoginProps = {
	setLoggedIn: React.Dispatch<React.SetStateAction<boolean>>
}

export default function Login({ setLoggedIn }: LoginProps) {
	const navigate = useNavigate()
	const [username, setUsername] = useState("")
	const [password, setPassword] = useState("")
	const [rememberMe, setRememberMe] = useState(false)
	const [error, setError] = useState("")
	const [loading, setLoading] = useState(false)

	const handleLogin = async () => {
		setLoading(true)
		setError("")
		try {
			const data = await login(username, password)
			if (data.token) {
				if (rememberMe) {
					localStorage.setItem("token", data.token)
				} else {
					sessionStorage.setItem("token", data.token)
				}
				setLoggedIn(true);
				navigate("/");
			} else {
				setError("Invalid username or password")
			}
		} catch (err) {
			console.error(err);
			setError("Something went wrong")
		} finally {
			setLoading(false)
		}
	}

	return (
		<div className={styles.con}>
			<h1>Login</h1>
			<input type="text" placeholder="Username" value={username} onChange={e => setUsername(e.target.value)} />
			<input type="password" placeholder="Password" value={password} onChange={e => setPassword(e.target.value)} />
			<label>Remember me

				<input type="checkbox" checked={rememberMe} onChange={e => setRememberMe(e.target.checked)} />
			</label>
			<button onClick={handleLogin} disabled={loading}>{loading ? "Logging in..." : "Login"}</button>
			{error && <p>{error}</p>}
			<p>Don't have an account? <button onClick={() => navigate("/register")}>Register</button></p>
		</div>
	)
}