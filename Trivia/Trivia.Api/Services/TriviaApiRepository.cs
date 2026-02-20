using System.Runtime.Serialization;
using Trivia.Api.Models;

namespace Trivia.Api.Data.Services;

public class TriviaApiRepository(HttpClient httpClient)
	: ITriviaApiRepository
{
	// OpenTDB has a hard limit of 50 questions per request
	const int maxQuestions = 50;

	public async Task<OpenTdbResponse?> GetTriviaAsync(int numQuestions)
	{
		if (numQuestions < 1 || numQuestions > maxQuestions)
		{
			throw new ArgumentOutOfRangeException(nameof(numQuestions), $"Should be at least 1 and at most {maxQuestions}");
		}

		var response = await httpClient.GetAsync($"api.php?amount={numQuestions}");
		if (!response.IsSuccessStatusCode)
		{
			throw new Exception($"Failed to fetch trivia questions. Status code: {response.StatusCode}");
		}

		var json = await response.Content.ReadFromJsonAsync<OpenTdbResponse>();
		if (json == null)
		{
			throw new SerializationException("Failed to parse trivia json");
		}

		if (json.ResponseCode != 0)
		{
			throw new Exception($"OpenTDB request failed with code {json.ResponseCode}");
		}

		return json;
	}
}