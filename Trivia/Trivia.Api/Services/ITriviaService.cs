namespace Trivia.Api.Data.Services;

public record TriviaSessionResponse(Guid SessionId, IReadOnlyList<TriviaQuestionResponse> Questions);
public record TriviaQuestionResponse(Guid QuestionId, string QuestionText, IReadOnlyList<TriviaAnswerResponse> Answers);
public record TriviaAnswerResponse(Guid AnswerId, string AnswerText);

public record CheckAnswersRequest(Guid SessionId, Dictionary<Guid, Guid> Answers);
public record CheckAnswersResponse(int CorrectAnswerCount, int QuestionCount);

public interface ITriviaService
{
	Task<TriviaSessionResponse> GetTriviaSessionAsync(int amount);
	CheckAnswersResponse CheckAnswers(CheckAnswersRequest request);
	void RemoveSession(Guid sessionId);
}
