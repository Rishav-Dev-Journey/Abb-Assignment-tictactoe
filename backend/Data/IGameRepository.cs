using TicTacToe.Backend.Models;

namespace TicTacToe.Backend.Data;

public interface IGameRepository
{
  void Add(Game game);

  bool TryGet(Guid id, out Game game);
}
