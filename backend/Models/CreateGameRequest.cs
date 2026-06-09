namespace TicTacToe.Backend.Models;

public sealed class CreateGameRequest
{
  public GameMode GameMode { get; set; } = GameMode.TwoPlayer;
}
