using TicTacToe.Backend.Models;

namespace TicTacToe.Backend.Services;

public interface IScoreboardStore
{
  Scoreboard Get();

  void RecordWin(string player);

  void RecordDraw();

  void Reset();
}
