namespace TicTacToe.Backend.Models;

public sealed class Move
{
  public Guid Id { get; set; } = Guid.NewGuid();

  public string Player { get; set; } = string.Empty;

  public int Row { get; set; }

  public int Column { get; set; }

  public int MoveNumber { get; set; }
}
