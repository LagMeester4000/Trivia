using System.Net;
using Microsoft.Extensions.Caching.Memory;
using Trivia.Api.Models;

namespace Trivia.Api.Data.Services;

public record TriviaSession(Guid SessionId, List<TriviaQuestion> Questions);
public record TriviaQuestion(Guid QuestionId, string QuestionText, IReadOnlyList<TriviaAnswer> Answers, Guid CorrectAnswerId);
public record TriviaAnswer(Guid AnswerId, string AnswerText);

public class TriviaService(
	ITriviaApiRepository repository,
	IMemoryCache cache)
	: ITriviaService
{
	public async Task<TriviaSessionResponse> GetTriviaSessionAsync(int numQuestions)
	{
		var response = await repository.GetTriviaAsync(numQuestions);
		if (response?.Results == null)
		{
			throw new NullReferenceException("Failed to retrieve trivia questions");
		}

		var session = new TriviaSession(
			SessionId: Guid.NewGuid(),
			Questions: response.Results.Select(CreateQuestion).ToList()
		);

		cache.Set(session.SessionId, session, TimeSpan.FromMinutes(30));

		return CreateResponse(session);
	}

	private TriviaQuestion CreateQuestion(OpenTdbResponseQuestion result)
	{
		var allAnswers = new List<TriviaAnswer>();
		foreach (var incorrect in result.IncorrectAnswers)
		{
			allAnswers.Add(new TriviaAnswer(
				AnswerId: Guid.NewGuid(),
				AnswerText: WebUtility.HtmlDecode(incorrect))
			);
		}
		var correctAnswerId = Guid.NewGuid();
		allAnswers.Add(new TriviaAnswer(
			AnswerId: correctAnswerId,
			AnswerText: WebUtility.HtmlDecode(result.CorrectAnswer)
		));

		return new TriviaQuestion(
			QuestionId: Guid.NewGuid(),
			QuestionText: WebUtility.HtmlDecode(result.Question),
			Answers: allAnswers.Shuffle().ToList(),
			CorrectAnswerId: correctAnswerId
		);
	}

	private TriviaSessionResponse CreateResponse(TriviaSession session)
	{
		return new TriviaSessionResponse(
			SessionId: session.SessionId,
			Questions: session.Questions.Select(q => new TriviaQuestionResponse(
				QuestionId: q.QuestionId,
				QuestionText: q.QuestionText,
				Answers: q.Answers.Select(a => new TriviaAnswerResponse(
					AnswerId: a.AnswerId,
					AnswerText: a.AnswerText)).ToList()
			)).ToList()
		);
	}

	public CheckAnswersResponse CheckAnswers(CheckAnswersRequest request)
	{
		var session = cache.Get<TriviaSession>(request.SessionId);
		if (session == null)
		{
			throw new NullReferenceException("Session with provided ID doesn't exist");
		}

		if (request.Answers.Count != session.Questions.Count)
		{
			throw new Exception("Not all question answers were provided");
		}

		int correctCount = 0;
		foreach (var question in session.Questions)
		{
			Guid userAnswerId;
			if (!request.Answers.TryGetValue(question.QuestionId, out userAnswerId))
			{
				throw new Exception("Not all question answers were provided");
			}

			if (userAnswerId == question.CorrectAnswerId)
			{
				correctCount++;
			}
		}

		// Remove the current session so answers can't be checked twice (prevents cheating)
		RemoveSession(request.SessionId);

		return new CheckAnswersResponse(correctCount, session.Questions.Count);
	}

	public void RemoveSession(Guid sessionId)
	{
		cache.Remove(sessionId);
	}
}
