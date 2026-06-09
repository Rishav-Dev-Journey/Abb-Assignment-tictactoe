using TicTacToe.Backend.Models;
using TicTacToe.Backend.Services;
using Xunit;

namespace TicTacToe.Backend.Tests;

public sealed class GameServiceTests
{
  private readonly GameService _service = new();

  [Fact]
  public void CreateGame_InitializesExpectedState()
  {
    var game = _service.CreateGame(GameMode.Computer);

    Assert.NotEqual(Guid.Empty, game.Id);
    Assert.Equal(GameMode.Computer, game.GameMode);
    Assert.Equal(GameStatus.InProgress, game.Status);
    Assert.Equal("X", game.CurrentPlayer);
    Assert.Equal(9, game.BoardState.Count);
    Assert.All(game.BoardState, cell => Assert.Null(cell));
    Assert.Empty(game.MoveHistory);
    Assert.Empty(game.WinningCells);
  }

  [Fact]
  public void ValidateMove_RejectsInvalidInputs()
  {
    var game = _service.CreateGame(GameMode.TwoPlayer);
    game.BoardState[0] = "X";

    Assert.False(_service.ValidateMove(game, "X", 0, 0));
    Assert.False(_service.ValidateMove(game, "O", 0, 1));
    Assert.False(_service.ValidateMove(game, "X", 3, 3));
    Assert.True(_service.ValidateMove(game, "X", 0, 1));
  }

  [Fact]
  public void ApplyMove_StoresMoveAndSwitchesPlayer()
  {
    var game = _service.CreateGame(GameMode.TwoPlayer);

    var move = _service.ApplyMove(game, 0, 0);

    Assert.Equal("X", move.Player);
    Assert.Equal("X", game.BoardState[0]);
    Assert.Equal("O", game.CurrentPlayer);
    Assert.Equal(GameStatus.InProgress, game.Status);
    Assert.Single(game.MoveHistory);
  }

  // Turn switching
  [Fact]
  public void TurnSwitching_AlternatesAfterEachValidMove()
  {
    var game = _service.CreateGame(GameMode.TwoPlayer);
    Assert.Equal("X", game.CurrentPlayer);

    _service.ApplyMove(game, 0, 0);
    Assert.Equal("O", game.CurrentPlayer);

    _service.ApplyMove(game, 1, 1);
    Assert.Equal("X", game.CurrentPlayer);
  }

  // Row win
  [Theory]
  [InlineData(0, 0, 0, 1, 0, 2)]
  [InlineData(1, 0, 1, 1, 1, 2)]
  [InlineData(2, 0, 2, 1, 2, 2)]
  public void CheckWin_DetectsRowWin(int r1, int c1, int r2, int c2, int r3, int c3)
  {
    var board = Enumerable.Repeat<string?>(null, 9).ToList();
    board[r1 * 3 + c1] = "X";
    board[r2 * 3 + c2] = "X";
    board[r3 * 3 + c3] = "X";

    var result = _service.CheckWin(board, r3, c3, "X");

    Assert.True(result.IsWin);
    Assert.NotEmpty(result.WinningCells);
  }

  // Column win
  [Theory]
  [InlineData(0, 0, 1, 0, 2, 0)]
  [InlineData(0, 1, 1, 1, 2, 1)]
  [InlineData(0, 2, 1, 2, 2, 2)]
  public void CheckWin_DetectsColumnWin(int r1, int c1, int r2, int c2, int r3, int c3)
  {
    var board = Enumerable.Repeat<string?>(null, 9).ToList();
    board[r1 * 3 + c1] = "X";
    board[r2 * 3 + c2] = "X";
    board[r3 * 3 + c3] = "X";

    var result = _service.CheckWin(board, r3, c3, "X");

    Assert.True(result.IsWin);
    Assert.NotEmpty(result.WinningCells);
  }

  // Diagonal win
  [Theory]
  [InlineData(0, 0, 1, 1, 2, 2)]
  [InlineData(0, 2, 1, 1, 2, 0)]
  public void CheckWin_DetectsDiagonalWin(int r1, int c1, int r2, int c2, int r3, int c3)
  {
    var board = Enumerable.Repeat<string?>(null, 9).ToList();
    board[r1 * 3 + c1] = "X";
    board[r2 * 3 + c2] = "X";
    board[r3 * 3 + c3] = "X";

    var result = _service.CheckWin(board, r3, c3, "X");

    Assert.True(result.IsWin);
    Assert.NotEmpty(result.WinningCells);
  }

  // Kept from original (covers all win lines together)
  [Theory]
  [InlineData(0, 0, 0, 1, 0, 2)]
  [InlineData(0, 0, 1, 0, 2, 0)]
  [InlineData(0, 0, 1, 1, 2, 2)]
  public void CheckWin_DetectsWinningLines(int r1, int c1, int r2, int c2, int r3, int c3)
  {
    var board = new List<string?>
    {
      null, null, null,
      null, null, null,
      null, null, null
    };

    board[r1 * 3 + c1] = "X";
    board[r2 * 3 + c2] = "X";
    board[r3 * 3 + c3] = "X";

    var result = _service.CheckWin(board, r3, c3, "X");

    Assert.True(result.IsWin);
    Assert.NotEmpty(result.WinningCells);
  }

  // Draw
  [Fact]
  public void CheckDraw_ReturnsTrueWhenBoardIsFull()
  {
    var board = new List<string?>
    {
      "X", "O", "X",
      "X", "O", "O",
      "O", "X", "X"
    };

    Assert.True(_service.CheckDraw(board));
  }

  [Fact]
  public void ApplyMove_SetsDrawStatusWhenBoardFull()
  {
    var game = _service.CreateGame(GameMode.TwoPlayer);
    // X O X / O O X / X X O — no winner, full board
    int[,] moves = { { 0, 0 }, { 0, 1 }, { 0, 2 }, { 1, 1 }, { 1, 0 }, { 2, 0 }, { 2, 1 }, { 2, 2 }, { 1, 2 } };
    for (var i = 0; i < 9; i++)
    {
      _service.ApplyMove(game, moves[i, 0], moves[i, 1]);
    }

    Assert.Equal(GameStatus.Draw, game.Status);
    Assert.Null(game.Winner);
  }

  // Reset game
  [Fact]
  public void ResetGame_ClearsBoardAndHistory()
  {
    var game = _service.CreateGame(GameMode.TwoPlayer);
    _service.ApplyMove(game, 0, 0);
    _service.ApplyMove(game, 1, 1);

    _service.ResetGame(game);

    Assert.All(game.BoardState, cell => Assert.Null(cell));
    Assert.Empty(game.MoveHistory);
    Assert.Equal("X", game.CurrentPlayer);
    Assert.Equal(GameStatus.InProgress, game.Status);
    Assert.Null(game.Winner);
    Assert.Empty(game.WinningCells);
  }

  // Move after game completion
  [Fact]
  public void ValidateMove_RejectedAfterGameCompletion()
  {
    var game = _service.CreateGame(GameMode.TwoPlayer);
    game.Status = GameStatus.Won;
    game.Winner = "X";

    Assert.False(_service.ValidateMove(game, "O", 1, 1));
  }

  // Computer move selection
  [Fact]
  public void GetComputerMove_PrefersWinningMove()
  {
    var game = _service.CreateGame(GameMode.Computer);
    game.CurrentPlayer = "O";
    game.BoardState[0] = "O";
    game.BoardState[1] = "O";
    game.BoardState[3] = "X";

    var move = _service.GetComputerMove(game);

    Assert.Equal((0, 2), move);
  }

  [Fact]
  public void GetComputerMove_BlocksImmediateLoss()
  {
    var game = _service.CreateGame(GameMode.Computer);
    game.CurrentPlayer = "O";
    game.BoardState[0] = "X";
    game.BoardState[1] = "X";
    game.BoardState[4] = "O";

    var move = _service.GetComputerMove(game);

    Assert.Equal((0, 2), move);
  }

  [Fact]
  public void GetComputerMove_TakesCenterWhenAvailable()
  {
    var game = _service.CreateGame(GameMode.Computer);
    game.CurrentPlayer = "O";
    game.BoardState[0] = "X";

    var move = _service.GetComputerMove(game);

    Assert.Equal((1, 1), move);
  }

  [Fact]
  public void GetComputerMove_TakesCornerWhenCenterUnavailable()
  {
    var game = _service.CreateGame(GameMode.Computer);
    game.CurrentPlayer = "O";
    game.BoardState[4] = "X";

    var move = _service.GetComputerMove(game);

    Assert.Contains(move, new[] { (0, 0), (0, 2), (2, 0), (2, 2) });
  }

  [Fact]
  public void GetComputerMove_FallsBackToAnyOpenCell()
  {
    var game = _service.CreateGame(GameMode.Computer);
    game.CurrentPlayer = "O";
    game.BoardState = new List<string?>
    {
      "X", "O", "X",
      "O", "X", "X",
      null, "O", null
    };

    var move = _service.GetComputerMove(game);

    Assert.Contains(move, new[] { (2, 0), (2, 2) });
  }

  // Undo two-player mode
  [Fact]
  public void UndoTwoPlayerMode_RemovesLastMoveOnly()
  {
    var game = _service.CreateGame(GameMode.TwoPlayer);
    _service.ApplyMove(game, 0, 0);
    _service.ApplyMove(game, 1, 1);

    var undone = _service.UndoTwoPlayerMode(game);

    Assert.True(undone);
    Assert.Equal("O", game.CurrentPlayer);
    Assert.Null(game.BoardState[4]);
    Assert.Equal("X", game.BoardState[0]);
    Assert.Single(game.MoveHistory);
    Assert.Equal(GameStatus.InProgress, game.Status);
  }

  // Undo computer mode
  [Fact]
  public void UndoComputerMode_RemovesLastTwoMoves()
  {
    var game = _service.CreateGame(GameMode.Computer);
    _service.ApplyMove(game, 0, 0);
    _service.ApplyMove(game, 1, 1);

    var undone = _service.UndoComputerMode(game);

    Assert.True(undone);
    Assert.Equal("X", game.CurrentPlayer);
    Assert.All(game.BoardState, cell => Assert.Null(cell));
    Assert.Empty(game.MoveHistory);
  }

  [Fact]
  public void UndoMethods_DisabledAfterGameCompletion()
  {
    var game = _service.CreateGame(GameMode.TwoPlayer);
    game.Status = GameStatus.Won;
    game.Winner = "X";

    Assert.False(_service.UndoTwoPlayerMode(game));
    Assert.False(_service.UndoComputerMode(game));
  }

  // Scoreboard update
  [Fact]
  public void ScoreboardStore_RecordsWinAndDraw()
  {
    var store = new ScoreboardStore();

    store.RecordWin("X");
    store.RecordWin("X");
    store.RecordWin("O");
    store.RecordDraw();

    var board = store.Get();
    Assert.Equal(2, board.XWins);
    Assert.Equal(1, board.OWins);
    Assert.Equal(1, board.Draws);
  }

  [Fact]
  public void ScoreboardStore_Reset_ClearsAllCounts()
  {
    var store = new ScoreboardStore();
    store.RecordWin("X");
    store.RecordDraw();

    store.Reset();
    var board = store.Get();

    Assert.Equal(0, board.XWins);
    Assert.Equal(0, board.OWins);
    Assert.Equal(0, board.Draws);
  }
}
