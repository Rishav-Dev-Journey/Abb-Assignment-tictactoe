using TicTacToe.Backend.Models;

namespace TicTacToe.Backend.Services;

public sealed class GameService : IGameService
{
  private static readonly int[][] WinningLines =
  [
    [0, 1, 2],
    [3, 4, 5],
    [6, 7, 8],
    [0, 3, 6],
    [1, 4, 7],
    [2, 5, 8],
    [0, 4, 8],
    [2, 4, 6]
  ];

  private static readonly int[] Corners = [0, 2, 6, 8];

  public Game CreateGame(GameMode gameMode)
  {
    return new Game
    {
      GameMode = gameMode,
      BoardState = Enumerable.Repeat<string?>(null, 9).ToList(),
      CurrentPlayer = "X",
      Status = GameStatus.InProgress,
      Winner = null,
      WinningCells = [],
      MoveHistory = []
    };
  }

  public bool ValidateMove(Game game, string player, int row, int col)
  {
    if (game.Status != GameStatus.InProgress)
    {
      return false;
    }

    if (!IsInBounds(row, col))
    {
      return false;
    }

    if (!string.Equals(game.CurrentPlayer, player, StringComparison.OrdinalIgnoreCase))
    {
      return false;
    }

    return string.IsNullOrWhiteSpace(game.BoardState[GetIndex(row, col)]);
  }

  public Move ApplyMove(Game game, int row, int col)
  {
    if (!ValidateMove(game, game.CurrentPlayer, row, col))
    {
      throw new InvalidOperationException("The requested move is invalid.");
    }

    var player = game.CurrentPlayer;
    var move = new Move
    {
      Player = player,
      Row = row,
      Column = col,
      MoveNumber = game.MoveHistory.Count + 1
    };

    game.BoardState[GetIndex(row, col)] = player;
    game.MoveHistory.Add(move);

    var winResult = CheckWin(game.BoardState, row, col, player);
    if (winResult.IsWin)
    {
      game.Status = GameStatus.Won;
      game.Winner = player;
      game.WinningCells = winResult.WinningCells;
      return move;
    }

    if (CheckDraw(game.BoardState))
    {
      game.Status = GameStatus.Draw;
      game.Winner = null;
      game.WinningCells = [];
      return move;
    }

    game.CurrentPlayer = player == "X" ? "O" : "X";
    game.Status = GameStatus.InProgress;
    game.Winner = null;
    game.WinningCells = [];

    return move;
  }

  public (bool IsWin, List<int> WinningCells) CheckWin(List<string?> board, int row, int col, string player)
  {
    var index = GetIndex(row, col);

    foreach (var line in WinningLines.Where(line => line.Contains(index)))
    {
      if (line.All(position => string.Equals(board[position], player, StringComparison.OrdinalIgnoreCase)))
      {
        return (true, line.ToList());
      }
    }

    return (false, []);
  }

  public bool CheckDraw(List<string?> board)
  {
    return board.All(cell => !string.IsNullOrWhiteSpace(cell));
  }

  public (int Row, int Column) GetComputerMove(Game game)
  {
    const string computerPlayer = "O";
    const string humanPlayer = "X";

    var availableMoves = GetAvailableMoves(game.BoardState).ToList();

    var winningMove = FindBestMove(game.BoardState, computerPlayer, availableMoves);
    if (winningMove is not null)
    {
      return winningMove.Value;
    }

    var blockMove = FindBestMove(game.BoardState, humanPlayer, availableMoves);
    if (blockMove is not null)
    {
      return blockMove.Value;
    }

    if (availableMoves.Contains((1, 1)))
    {
      return (1, 1);
    }

    var corner = availableMoves.FirstOrDefault(move => Corners.Contains(GetIndex(move.Row, move.Column)));
    if (availableMoves.Any(move => Corners.Contains(GetIndex(move.Row, move.Column))))
    {
      return corner;
    }

    return availableMoves[Random.Shared.Next(availableMoves.Count)];
  }

  public bool UndoTwoPlayerMode(Game game)
  {
    return UndoLastMoves(game, 1, expectedPlayer: null);
  }

  public bool UndoComputerMode(Game game)
  {
    return UndoLastMoves(game, 2, expectedPlayer: "X");
  }

  public void ResetGame(Game game)
  {
    game.BoardState = Enumerable.Repeat<string?>(null, 9).ToList();
    game.CurrentPlayer = "X";
    game.Status = GameStatus.InProgress;
    game.Winner = null;
    game.WinningCells = [];
    game.MoveHistory = [];
  }

  private static (int Row, int Column)? FindBestMove(List<string?> board, string player, IReadOnlyCollection<(int Row, int Column)> availableMoves)
  {
    foreach (var move in availableMoves)
    {
      var index = GetIndex(move.Row, move.Column);
      board[index] = player;

      var isWinningMove = WinningLines.Any(line =>
        line.Contains(index) && line.All(position => string.Equals(board[position], player, StringComparison.OrdinalIgnoreCase)));

      board[index] = null;

      if (isWinningMove)
      {
        return move;
      }
    }

    return null;
  }

  private static IEnumerable<(int Row, int Column)> GetAvailableMoves(List<string?> board)
  {
    for (var row = 0; row < 3; row++)
    {
      for (var col = 0; col < 3; col++)
      {
        if (string.IsNullOrWhiteSpace(board[GetIndex(row, col)]))
        {
          yield return (row, col);
        }
      }
    }
  }

  private bool UndoLastMoves(Game game, int movesToRemove, string? expectedPlayer)
  {
    if (game.Status != GameStatus.InProgress || game.MoveHistory.Count < movesToRemove)
    {
      return false;
    }

    for (var i = 0; i < movesToRemove; i++)
    {
      var move = game.MoveHistory[^1];
      game.MoveHistory.RemoveAt(game.MoveHistory.Count - 1);
      game.BoardState[GetIndex(move.Row, move.Column)] = null;
    }

    game.Status = GameStatus.InProgress;
    game.Winner = null;
    game.WinningCells = [];
    game.CurrentPlayer = expectedPlayer ?? (game.MoveHistory.Count % 2 == 0 ? "X" : "O");

    return true;
  }

  private static bool IsInBounds(int row, int col)
  {
    return row is >= 0 and < 3 && col is >= 0 and < 3;
  }

  private static int GetIndex(int row, int col)
  {
    return row * 3 + col;
  }
}
