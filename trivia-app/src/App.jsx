import { useState } from 'react'
import { getQuestions, checkAnswers } from './services/trivia'
import InitialState from './components/InitialState'
import QuizState from './components/QuizState'
import ResultsState from './components/ResultsState'
import ErrorMessage from './components/ErrorMessage'

const AppState = {
	INITIAL: 'initial',
	QUIZ: 'quiz',
	RESULTS: 'results',
}

const App = () => {
	const [appState, setAppState] = useState(AppState.INITIAL)
	const [errorMessage, setErrorMessage] = useState('')

	// Quiz state
	const [questionsObj, setQuestionsObj] = useState(null)
	const [currentQuestion, setCurrentQuestion] = useState(0)
	const [answers, setAnswers] = useState({})

	// Results state
	const [score, setScore] = useState(0)

	const question = questionsObj == null
		? null
		: questionsObj.questions[currentQuestion]

	const showErrorMessage = (message) => {
		setErrorMessage("Error: " + message)
		setTimeout(() => {
			setErrorMessage('')
		}, 3000);
	}

	// Get questions from the trivia service
	const loadQuestions = (questionCount) => {
		return getQuestions(questionCount)
			.then(value => {
				setQuestionsObj(value)
				setAnswers({})
				setCurrentQuestion(0)
			}).catch((error) => {
				showErrorMessage(error.response?.data?.message ?? error.message)
				throw error
			})
	}

	// Get questions and go to the quiz state
	const beginQuiz = (questionCount) => {
		return loadQuestions(questionCount)
			.then(() => {
				setAppState(AppState.QUIZ)
			})
			.catch(() => {
				setAppState(AppState.INITIAL)
			})
	}

	// Submit answers and go to the results state
	const finishQuiz = (answers) => {
		checkAnswers(questionsObj, answers)
			.then(result => {
				setScore(result.correctAnswerCount)
				setAppState(AppState.RESULTS)
			})
			.catch(error => {
				showErrorMessage(error.response?.data?.message ?? error.message)
				setAppState(AppState.INITIAL)
			})
	}

	// Answer the current question
	const answerQuestion = (answer) => {
		if (currentQuestion >= questionsObj.questions.length) {
			return
		}

		const newAnswers = { ...answers, [question.questionId]: answer.answerId }
		setAnswers(newAnswers)
		setCurrentQuestion(currentQuestion + 1)

		if (currentQuestion + 1 >= questionsObj.questions.length) {
			// Final question got answered, so finish the quiz
			finishQuiz(newAnswers)
		}
	}

	// Go to the previous question (to re-answer)
	const previousQuestion = () => {
		if (currentQuestion > 0) {
			setCurrentQuestion(currentQuestion - 1)
		}
	}

	// Go to the initial app state to start another quiz
	const resetToStart = () => {
		setAppState(AppState.INITIAL)
	}

	const getAppView = () => {
		switch (appState) {
		case AppState.INITIAL:
			return (
				<InitialState
					beginQuiz={beginQuiz}
					showErrorMessage={showErrorMessage}
				/>
			)
		case AppState.QUIZ:
			return (
				<QuizState
					question={question}
					questionNumber={currentQuestion + 1}
					answerQuestion={answerQuestion}
					previousQuestion={previousQuestion}
				/>
			)
		case AppState.RESULTS:
			return (
				<ResultsState
					questionsCorrect={score}
					totalQuestions={questionsObj.questions.length}
					resetToStart={resetToStart}
				/>
			)
		default:
			return null
		}
	}

	return (
		<div>
			{getAppView()}
			<ErrorMessage message={errorMessage} />
		</div>
	)
}

export default App