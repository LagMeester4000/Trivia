using Microsoft.Extensions.Caching.Memory;
using Moq;
using Trivia.Api.Data.Services;
using Trivia.Api.Models;

namespace Trivia.UnitTests;

public class TriviaServiceTests
{
	static readonly OpenTdbResponse TestQuestions = new OpenTdbResponse {
		ResponseCode = 0,
		Results = [
			new OpenTdbResponseQuestion {
				Type = "multiple",
				Difficulty = "easy",
				Category = "First category",
				Question = "Question Number 1",
				CorrectAnswer = "The Correct Answer",
				IncorrectAnswers = [
					"Incorrect Answer 1",
					"Incorrect Answer 2",
					"Incorrect Answer 3",
				],
			},
			new OpenTdbResponseQuestion {
				Type = "boolean",
				Difficulty = "hard",
				Category = "Second Category",
				Question = "Question Number 2",
				CorrectAnswer = "True",
				IncorrectAnswers = [
					"False",
				],
			},
		],
	};

	private static TriviaService MakeTriviaServiceWithTestData()
	{
		var memoryCache = new MemoryCache(new MemoryCacheOptions());
		var triviaRepo = new Mock<ITriviaApiRepository>();
		triviaRepo
			.Setup(m => m.GetTriviaAsync(TestQuestions.Results!.Count))
			.ReturnsAsync(TestQuestions);
		return new TriviaService(triviaRepo.Object, memoryCache);
	}

	private static (Guid questionId, Guid answerId) GetQuestionAndAnswerId(
		TriviaSessionResponse session,
		string questionText,
		string answerText
	)
	{
		var question = session.Questions.First(v => v.QuestionText == questionText)!;
		var answerId = question.Answers.First(v => v.AnswerText == answerText)!;
		return (question.QuestionId, answerId.AnswerId);
	}

	[Fact]
	public async Task GetTriviaSessionAsync_HasNoSessions_ReturnsValidSessionData()
	{
		// Arrange
		var triviaService = MakeTriviaServiceWithTestData();

		// Act
		var results = await triviaService.GetTriviaSessionAsync(TestQuestions.Results!.Count);
		// Get the multiple choice question
		var firstResult = results.Questions.FirstOrDefault(
			v => v.QuestionText == "Question Number 1");
		var firstTest = TestQuestions.Results[0];

		// Assert
		Assert.NotEqual(Guid.Empty, results.SessionId);
		Assert.Equal(TestQuestions.Results!.Count, results.Questions.Count);
		Assert.NotNull(firstResult);
		Assert.Equal(firstTest.IncorrectAnswers.Count + 1, firstResult.Answers.Count);
		Assert.Contains(firstResult.Answers, v => v.AnswerText == firstTest.CorrectAnswer);
		foreach (var incorrect in firstTest.IncorrectAnswers)
		{
			Assert.Contains(firstResult.Answers, v => v.AnswerText == incorrect);
		}
	}

	[Fact]
	public async Task CheckAnswers_GivenCorrectAnswers_ReturnsCorrectScore()
	{
		// Arrange
		var triviaService = MakeTriviaServiceWithTestData();

		// Act
		var session = await triviaService.GetTriviaSessionAsync(TestQuestions.Results!.Count);
		// Answer both questions correctly
		var (question1, answer1) = GetQuestionAndAnswerId(
			session,
			"Question Number 1",
			"The Correct Answer"
		);
		var (question2, answer2) = GetQuestionAndAnswerId(
			session,
			"Question Number 2",
			"True"
		);
		var results = triviaService.CheckAnswers(new CheckAnswersRequest(
				session.SessionId,
				new Dictionary<Guid, Guid> {
					[question1] = answer1,
					[question2] = answer2,
				}
			)
		);

		// Assert
		Assert.Equal(2, results.CorrectAnswerCount);
		Assert.Equal(2, results.QuestionCount);
	}

	[Fact]
	public async Task CheckAnswers_GivenIncorrectAnswers_ReturnsCorrectScore()
	{
		// Arrange
		var triviaService = MakeTriviaServiceWithTestData();

		// Act
		var session = await triviaService.GetTriviaSessionAsync(TestQuestions.Results!.Count);
		// Answer both questions incorrectly
		var (question1, answer1) = GetQuestionAndAnswerId(
			session,
			"Question Number 1",
			"Incorrect Answer 2"
		);
		var (question2, answer2) = GetQuestionAndAnswerId(
			session,
			"Question Number 2",
			"False"
		);
		var results = triviaService.CheckAnswers(new CheckAnswersRequest(
				session.SessionId,
				new Dictionary<Guid, Guid> {
					[question1] = answer1,
					[question2] = answer2,
				}
			)
		);

		// Assert
		Assert.Equal(0, results.CorrectAnswerCount);
		Assert.Equal(2, results.QuestionCount);
	}

	[Fact]
	public async Task CheckAnswers_WhenCheckingTwice_ReturnsError()
	{
		// Arrange
		var triviaService = MakeTriviaServiceWithTestData();

		// Act
		var session = await triviaService.GetTriviaSessionAsync(TestQuestions.Results!.Count);
		// Correct answer
		var (question1, answer1) = GetQuestionAndAnswerId(
			session,
			"Question Number 1",
			"The Correct Answer"
		);
		// Incorrect answer
		var (question2, answer2) = GetQuestionAndAnswerId(
			session,
			"Question Number 2",
			"False"
		);
		var request = new CheckAnswersRequest(
			session.SessionId,
			new Dictionary<Guid, Guid> {
				[question1] = answer1,
				[question2] = answer2,
			}
		);
		triviaService.CheckAnswers(request);

		// Assert (& Act)
		var exception = Assert.Throws<NullReferenceException>(() => triviaService.CheckAnswers(request));
	}
}
