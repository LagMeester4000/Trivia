
const QuizState = ({ question, questionNumber, answerQuestion, previousQuestion }) => {
	if (question == null) {
		return <div></div>
	}

	return (
		<div>
			<h2>Quiz</h2>
			<h3>Question {questionNumber}: {question.questionText}</h3>
			<p>Choose an answer:</p>
			{
				question.answers.map(it => (
					<div>
						<button
							key={it.answerId}
							type="button"
							onClick={() => answerQuestion(it)}
						>
							{it.answerText}
						</button>
					</div>
				))
			}
			<br />
			<button type="button" onClick={previousQuestion}>
				Previous question
			</button>
		</div>
	)
}

export default QuizState