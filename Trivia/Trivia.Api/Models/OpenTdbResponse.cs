using System.Text.Json.Serialization;

namespace Trivia.Api.Models;

public record OpenTdbResponse
{
	[JsonPropertyName("response_code")]
	public int ResponseCode { get; set; }
	[JsonPropertyName("results")]
	public required IReadOnlyList<OpenTdbResponseQuestion>? Results { get; set; }
}

public class OpenTdbResponseQuestion
{
	[JsonPropertyName("type")]
	public required string Type { get; set; }
	[JsonPropertyName("difficulty")]
	public required string Difficulty { get; set; }
	[JsonPropertyName("category")]
	public required string Category { get; set; }
	[JsonPropertyName("question")]
	public required string Question { get; set; }
	[JsonPropertyName("correct_answer")]
	public required string CorrectAnswer { get; set; }
	[JsonPropertyName("incorrect_answers")]
	public required IReadOnlyList<string> IncorrectAnswers { get; set; }
}
