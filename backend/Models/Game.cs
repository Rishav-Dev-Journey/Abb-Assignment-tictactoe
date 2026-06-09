namespace TicTacToe.Backend.Models;

public sealed class Game
{
  public Guid Id { get; set; } = Guid.NewGuid();

  public List<string?> BoardState { get; set; } = Enumerable.Repeat<string?>(null, 9).ToList();

  public string CurrentPlayer { get; set; } = "X";

  public GameMode GameMode { get; set; } = GameMode.TwoPlayer;

  public GameStatus Status { get; set; } = GameStatus.InProgress;

  public string? Winner { get; set; }

  public List<int> WinningCells { get; set; } = [];

  public List<Move> MoveHistory { get; set; } = [];
}
