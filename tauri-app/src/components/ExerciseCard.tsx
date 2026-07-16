import { forwardRef } from "react"
import styles from "./ExerciseCard.module.css"
import { Exercise } from "../types/exercise";
import { useNavigate } from "react-router-dom";


type Props = {
	exercise: Exercise;
	onContextMenu?: (e: React.MouseEvent) => void;
}



const ExerciseCard = forwardRef<HTMLButtonElement, Props>(({ exercise, onContextMenu }, ref) => {

	const navigate = useNavigate();

	return (

		<button
			ref={ref}
			className={styles.container}
			onClick={() => navigate(`/exercise/${exercise.id}`)}
			onContextMenu={onContextMenu}
		>
			<p>{exercise.name}</p>
			<p>{exercise.description}</p>
		</button>

	)
})


export default ExerciseCard;