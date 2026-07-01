import { forwardRef } from "react"
import styles from "./ExerciseCard.module.css"
import { Exercise } from "../types/exercise";


type Props = {
	exercise: Exercise;
}

const ExerciseCard = forwardRef<HTMLDivElement, Props>(({exercise}, ref) => {
	return (
		<div ref={ref} className={styles.container}>

		</div>
	)
})


export default ExerciseCard;