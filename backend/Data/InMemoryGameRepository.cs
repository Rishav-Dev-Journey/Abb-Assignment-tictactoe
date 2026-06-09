using TicTacToe.Backend.Models;

namespace TicTacToe.Backend.Data;

public sealed class InMemoryGameRepository : IGameRepository
{
  private readonly Dictionary<Guid, Game> _games = new();
  private readonly object _gate = new();

  public void Add(Game game)
  {
    lock (_gate)
    {
      _games[game.Id] = game;
    }
  }

  public bool TryGet(Guid id, out Game game)
  {
    lock (_gate)
    {
      return _games.TryGetValue(id, out game!);
    }
  }
}
