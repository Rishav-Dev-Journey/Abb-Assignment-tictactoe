using TicTacToe.Backend.Models;

namespace TicTacToe.Backend.Services;

public interface IGameService
{
  Game CreateGame(GameMode gameMode);

  bool ValidateMove(Game game, string player, int row, int col);

  Move ApplyMove(Game game, int row, int col);

  (bool IsWin, List<int> WinningCells) CheckWin(List<string?> board, int row, int col, string player);

  bool CheckDraw(List<string?> board);

  (int Row, int Column) GetComputerMove(Game game);

  bool UndoTwoPlayerMode(Game game);

  bool UndoComputerMode(Game game);

  void ResetGame(Game game);
}
