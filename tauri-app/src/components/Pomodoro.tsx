import { useEffect, useState } from "react";



export default function Pomodoro() {
	const [endTime, setEndTime] = useState<number | null>(null);
	const [remaining, setRemaining] = useState(0);

	const startTimer = (minutes: number) => {
		const end = Date.now() + minutes * 60 * 1000;

		setEndTime(end);
		setRemaining(minutes * 60)
	}

	useEffect(() => {
		if (!endTime) return;

		const interval = setInterval(() => {
			
		})

	}, [endTime]);

	return (
		<div>

		</div>
	);
}