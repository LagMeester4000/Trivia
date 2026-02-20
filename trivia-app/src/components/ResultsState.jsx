
const ResultsState = ({ questionsCorrect, totalQuestions, resetToStart }) => {
	return (
		<div>
			<h2>Results</h2>
			<p>Score: {questionsCorrect}/{totalQuestions}</p>
			<button type="button" onClick={resetToStart}>Try another quiz</button>
		</div>
	)
}

export default ResultsState