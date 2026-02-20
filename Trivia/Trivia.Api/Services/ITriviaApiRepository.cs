using Trivia.Api.Models;

namespace Trivia.Api.Data.Services;

public interface ITriviaApiRepository
{
	Task<OpenTdbResponse?> GetTriviaAsync(int numQuestions);
}
