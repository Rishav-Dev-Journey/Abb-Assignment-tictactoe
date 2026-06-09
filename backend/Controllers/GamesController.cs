using Microsoft.AspNetCore.Mvc;
using TicTacToe.Backend.Data;
using TicTacToe.Backend.Models;
using TicTacToe.Backend.Services;

namespace TicTacToe.Backend.Controllers;

[ApiController]
[Route("api/games")]
public sealed class GamesController : ControllerBase
{
  private readonly IGameRepository _gameRepository;
  private readonly IGameService _gameService;
  private readonly Scoreboard _scoreboard;

  public GamesController(IGameRepository gameRepository, IGameService gameService, Scoreboard scoreboard)
  {
    _gameRepository = gameRepository;
    _gameService = gameService;
    _scoreboard = scoreboard;
  }

  [HttpPost]
  public ActionResult<Game> CreateGame([FromBody] CreateGameRequest request)
  {
    var game = _gameService.CreateGame(request.GameMode);
    _gameRepository.Add(game);

    return CreatedAtAction(nameof(GetGame), new { id = game.Id }, game);
  }

  [HttpGet("{id:guid}")]
  public ActionResult<Game> GetGame(Guid id)
  {
    return _gameRepository.TryGet(id, out var game)
      ? Ok(game)
      : NotFound();
  }

  [HttpPost("{id:guid}/moves")]
  public ActionResult<Game> MakeMove(Guid id, [FromBody] MoveRequest request)
  {
    if (!_gameRepository.TryGet(id, out var game))
    {
      return NotFound();
    }

    if (!_gameService.ValidateMove(game, game.CurrentPlayer, request.Row, request.Column))
    {
      return BadRequest(new { error = "Invalid move." });
    }

    var previousStatus = game.Status;
    _gameService.ApplyMove(game, request.Row, request.Column);

    if (game.GameMode == GameMode.Computer && game.Status == GameStatus.InProgress)
    {
      var computerMove = _gameService.GetComputerMove(game);
      _gameService.ApplyMove(game, computerMove.Row, computerMove.Column);
    }

    UpdateScoreboardIfNeeded(previousStatus, game);
    return Ok(game);
  }

  [HttpPost("{id:guid}/undo")]
  public ActionResult<Game> Undo(Guid id)
  {
    if (!_gameRepository.TryGet(id, out var game))
    {
      return NotFound();
    }

    if (game.Status != GameStatus.InProgress)
    {
      return Conflict(new { error = "Undo is disabled after the game is completed." });
    }

    var undone = game.GameMode == GameMode.Computer
      ? _gameService.UndoComputerMode(game)
      : _gameService.UndoTwoPlayerMode(game);

    if (!undone)
    {
      return BadRequest(new { error = "Nothing to undo." });
    }

    return Ok(game);
  }

  [HttpPost("{id:guid}/reset")]
  public ActionResult<Game> Reset(Guid id)
  {
    if (!_gameRepository.TryGet(id, out var game))
    {
      return NotFound();
    }

    _gameService.ResetGame(game);
    return Ok(game);
  }

  private void UpdateScoreboardIfNeeded(GameStatus previousStatus, Game game)
  {
    if (previousStatus != GameStatus.InProgress || game.Status == GameStatus.InProgress)
    {
      return;
    }

    lock (_scoreboard)
    {
      switch (game.Status)
      {
        case GameStatus.Won when game.Winner == "X":
          _scoreboard.XWins++;
          break;
        case GameStatus.Won when game.Winner == "O":
          _scoreboard.OWins++;
          break;
        case GameStatus.Draw:
          _scoreboard.Draws++;
          break;
      }
    }
  }
}
