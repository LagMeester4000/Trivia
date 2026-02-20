using System.Net;
using System.Runtime.Serialization;

namespace Trivia.Api;

public class ExceptionHandler(RequestDelegate next, ILogger<ExceptionHandler> logger)
{
	public async Task InvokeAsync(HttpContext httpContext)
	{
		try
		{
			await next(httpContext);
		}
		catch (Exception ex)
		{
			await HandleExceptionAsync(httpContext, ex);
		}
	}

	private async Task HandleExceptionAsync(HttpContext httpContext, Exception ex)
	{
		logger.LogError($"Error: {ex.Message}, StackTrace: {ex.StackTrace}");

		httpContext.Response.ContentType = "application/json";
		httpContext.Response.StatusCode = ex switch
		{
			SerializationException => (int)HttpStatusCode.BadRequest,
			ArgumentOutOfRangeException => (int)HttpStatusCode.BadRequest,
			_ => (int)HttpStatusCode.InternalServerError,
		};

		await httpContext.Response.WriteAsJsonAsync(new {
			httpContext.Response.StatusCode,
			ex.Message,
		});
	}
}
