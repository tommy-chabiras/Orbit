import { forwardRef } from "react"
import styles from "./ExerciseCard.module.css"
import { Exercise } from "../types/exercise";


type Props = {
	exercise: Exercise;
	onContextMenu?: (e: React.MouseEvent) => void;
}



const ExerciseCard = forwardRef<HTMLButtonElement, Props>(({ exercise, onContextMenu }, ref) => {



	return (

		<button ref={ref} className={styles.container} onContextMenu={onContextMenu}>
			<p>{exercise.name}</p>
			<p>{exercise.description}</p>
		</button>

	)
})


export default ExerciseCard;