using Trivia.Api;
using Trivia.Api.Data.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpClient<ITriviaApiRepository, TriviaApiRepository>(c =>
{
	c.BaseAddress = new Uri(builder.Configuration["TriviaApi:BaseURL"]!);
});
builder.Services.AddScoped<ITriviaService, TriviaService>();

builder.Services.AddMemoryCache();
builder.Services.AddControllers();
builder.Services.AddLogging();

var app = builder.Build();

app.UseMiddleware<ExceptionHandler>();
app.MapControllers();

app.Run();
