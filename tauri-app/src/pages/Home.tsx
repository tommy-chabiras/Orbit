import Checklist from "../components/Checklist"

type Props = {
	onLogout: () => void
}

export default function Home({ onLogout }: Props) {
	return (
		<div>
			<h1>Dashboard</h1>
			<button onClick={onLogout}>Logout</button>
			<Checklist />
		</div>
	)
}