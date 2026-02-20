import axios from "axios"

const logError = (error) => {
	console.log("Trivia service error:", error.response?.data || error.message)
}

export const getQuestions = async (count) => {
	try {
		const questions = await axios.get(`/questions?count=${count}`)
		return questions.data
	}
	catch (error) {
		logError(error)
		throw error
	}
}

export const checkAnswers = async (questions, answers) => {
	try {
		const results = await axios.post('/checkanswers', {
			sessionId: questions.sessionId,
			answers,
		})
		return results.data
	}
	catch (error) {
		logError(error)
		throw error
	}
}
