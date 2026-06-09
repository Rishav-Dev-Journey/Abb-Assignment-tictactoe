using System.Text.Json.Serialization;
using TicTacToe.Backend.Data;
using TicTacToe.Backend.Models;
using TicTacToe.Backend.Services;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseUrls("http://localhost:5080");

builder.Services.AddControllers().AddJsonOptions(options =>
{
  options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

builder.Services.AddCors(options =>
{
  options.AddPolicy("frontend", policy =>
  {
    policy.WithOrigins("http://localhost:5173")
          .AllowAnyHeader()
          .AllowAnyMethod();
  });
});

builder.Services.AddSingleton<IGameRepository, InMemoryGameRepository>();
builder.Services.AddSingleton<Scoreboard>();
builder.Services.AddSingleton<IGameService, GameService>();

var app = builder.Build();

app.UseCors("frontend");
app.MapControllers();

app.Run();
