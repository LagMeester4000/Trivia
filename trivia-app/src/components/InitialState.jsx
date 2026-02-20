import { useState } from "react"

const InitialState = ({ beginQuiz, showErrorMessage }) => {
	const [questionCount, setQuestionCount] = useState('10')
	const [isSubmitting, setIsSubmitting] = useState(false)

	const handleBegin = (e) => {
		e.preventDefault()

		const questionCountNumber = parseInt(questionCount)
		if (isNaN(questionCountNumber)) {
			showErrorMessage('Invalid number of questions')
			return
		}

		setIsSubmitting(true)
		beginQuiz(questionCountNumber)
			.then(() => setIsSubmitting(false))
	}

	return (
		<div>
			<h2>Trivia Game</h2>
			<form>
				<label>
					Amount of questions:
					<input
						name="questionCount"
						type="number"
						value={questionCount}
						onChange={e => setQuestionCount(e.target.value)}
					/>
				</label>
				<br/>
				<button
					type="submit"
					onClick={handleBegin}
					disabled={isSubmitting}
				> Begin quiz</button>
			</form>
		</div>
	)
}

export default InitialState