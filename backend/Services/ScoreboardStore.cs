using TicTacToe.Backend.Models;

namespace TicTacToe.Backend.Services;

public sealed class ScoreboardStore : IScoreboardStore
{
  private readonly Scoreboard _scoreboard = new();
  private readonly object _gate = new();

  public Scoreboard Get()
  {
    lock (_gate)
    {
      return new Scoreboard
      {
        XWins = _scoreboard.XWins,
        OWins = _scoreboard.OWins,
        Draws = _scoreboard.Draws
      };
    }
  }

  public void RecordWin(string player)
  {
    lock (_gate)
    {
      if (player == "X")
      {
        _scoreboard.XWins++;
      }
      else if (player == "O")
      {
        _scoreboard.OWins++;
      }
    }
  }

  public void RecordDraw()
  {
    lock (_gate)
    {
      _scoreboard.Draws++;
    }
  }

  public void Reset()
  {
    lock (_gate)
    {
      _scoreboard.XWins = 0;
      _scoreboard.OWins = 0;
      _scoreboard.Draws = 0;
    }
  }
}
