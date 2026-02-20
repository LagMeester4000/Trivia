using Microsoft.AspNetCore.Mvc;
using Trivia.Api.Data.Services;

namespace Trivia.Api.Controllers;

[Route("")]
[ApiController]
public class TriviaController(ITriviaService triviaService)
	: ControllerBase
{
	[HttpGet("questions")]
	public async Task<ActionResult<TriviaSessionResponse>> GetQuestions([FromQuery] int count = 10)
	{
		var response = await triviaService.GetTriviaSessionAsync(count);
		return Ok(response);
	}

	[HttpPost("checkanswers")]
	public async Task<ActionResult<CheckAnswersResponse>> CheckAnswers(CheckAnswersRequest request)
	{
		var response = triviaService.CheckAnswers(request);
		return response;
	}
}
