using Microsoft.AspNetCore.Mvc;
using TicTacToe.Backend.Models;
using TicTacToe.Backend.Services;

namespace TicTacToe.Backend.Controllers;

[ApiController]
[Route("api/scoreboard")]
public sealed class ScoreboardController : ControllerBase
{
  private readonly IScoreboardStore _scoreboard;

  public ScoreboardController(IScoreboardStore scoreboard)
  {
    _scoreboard = scoreboard;
  }

  [HttpGet]
  public ActionResult<Scoreboard> GetScoreboard()
  {
    return Ok(_scoreboard.Get());
  }

  [HttpPost("reset")]
  public ActionResult<Scoreboard> Reset()
  {
    _scoreboard.Reset();
    return Ok(_scoreboard.Get());
  }
}
