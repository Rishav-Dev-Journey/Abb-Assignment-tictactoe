namespace TicTacToe.Backend.Models;

public sealed class MoveRequest
{
  public int Row { get; set; }

  public int Column { get; set; }
}
