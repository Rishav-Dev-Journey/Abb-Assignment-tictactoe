using Microsoft.AspNetCore.Mvc;
using TicTacToe.Backend.Models;

namespace TicTacToe.Backend.Controllers;

[ApiController]
[Route("api/scoreboard")]
public sealed class ScoreboardController : ControllerBase
{
  private readonly Scoreboard _scoreboard;

  public ScoreboardController(Scoreboard scoreboard)
  {
    _scoreboard = scoreboard;
  }

  [HttpGet]
  public ActionResult<Scoreboard> GetScoreboard()
  {
    return Ok(_scoreboard);
  }

  [HttpPost("reset")]
  public ActionResult<Scoreboard> Reset()
  {
    lock (_scoreboard)
    {
      _scoreboard.XWins = 0;
      _scoreboard.OWins = 0;
      _scoreboard.Draws = 0;
    }

    return Ok(_scoreboard);
  }
}
