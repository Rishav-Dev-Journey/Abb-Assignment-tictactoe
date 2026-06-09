# Tic-Tac-Toe Monorepo

A full-stack Tic-Tac-Toe application with a React + TypeScript frontend and an ASP.NET Core Web API backend.

---

## Project Overview

The app lets two people play Tic-Tac-Toe in the browser, or one person play against a simple computer opponent. All game rules, state, move history, and scoreboard data live in the backend. The frontend renders whatever the backend returns.

---

## Tech Stack

| Layer     | Technology                        |
|-----------|-----------------------------------|
| Frontend  | React 19, TypeScript, Vite        |
| Backend   | ASP.NET Core (.NET 8), C#         |
| Tests     | xUnit (.NET)                      |
| State     | In-memory (singleton services)    |

---

## Features Implemented

- 3×3 Tic-Tac-Toe board with click-to-play cells
- Two game modes: Two Player and Play vs Computer
- Turn indicator showing the current player
- Win detection for all rows, columns, and diagonals
- Winning cells highlighted on the board
- Draw detection when all 9 cells are filled
- Move history table (move number, player, row/column position)
- Undo last move (one move in Two Player mode; two moves in Computer mode)
- Undo disabled after game completion and when no moves remain
- Reset Game — clears board and history, keeps scoreboard
- Session-level scoreboard tracking X wins, O wins, and draws
- Reset Scoreboard — separate button, does not affect current game
- Computer AI: win → block → center → corner → any available cell
- Backend validates all moves (out of bounds, occupied cell, wrong player, game over)

---

## How to Run the Backend

```bash
cd backend
dotnet restore
dotnet run
```

API listens on `http://localhost:5080`.

---

## How to Run the Frontend

```bash
cd frontend
npm install
npm run dev
```

Frontend runs on `http://localhost:5173`. Vite proxies all `/api` requests to the backend automatically.

---

## API Endpoint Summary

| Method | Endpoint                    | Purpose                        |
|--------|-----------------------------|--------------------------------|
| POST   | /api/games                  | Create a new game session      |
| GET    | /api/games/{id}             | Get current game state         |
| POST   | /api/games/{id}/moves       | Submit a player move           |
| POST   | /api/games/{id}/undo        | Undo last move                 |
| POST   | /api/games/{id}/reset       | Reset the current game         |
| GET    | /api/scoreboard             | Get scoreboard                 |
| POST   | /api/scoreboard/reset       | Reset scoreboard               |

### Create game request

```json
{ "gameMode": "TwoPlayer" }
```

`gameMode` can be `"TwoPlayer"` or `"Computer"`.

### Move request

```json
{ "row": 0, "column": 2 }
```

Row and column are zero-indexed (0–2).

### Game state response

```json
{
  "id": "uuid",
  "boardState": ["X", null, null, null, "O", null, null, null, null],
  "currentPlayer": "X",
  "gameMode": "TwoPlayer",
  "status": "InProgress",
  "winner": null,
  "winningCells": [],
  "moveHistory": [
    { "moveNumber": 1, "player": "X", "row": 0, "column": 0 },
    { "moveNumber": 2, "player": "O", "row": 1, "column": 1 }
  ]
}
```

Game statuses: `InProgress`, `Won`, `Draw`.

---

## How to Run Tests

```bash
dotnet test backend.Tests/TicTacToe.Backend.Tests.csproj
```

### Test coverage

- Game initialisation
- Valid and invalid move validation
- Turn switching
- Row win, column win, diagonal win
- Draw detection (full board, no winner)
- Move rejected after game completion
- Computer move: prefers win, blocks opponent, takes center, takes corner, falls back
- Undo in Two Player mode (removes one move)
- Undo in Computer mode (removes two moves)
- Undo disabled after game completion
- Reset game clears board and history
- Scoreboard records wins and draws
- Scoreboard reset clears all counts

---

## Design Decisions

### Scoreboard and Undo — Option A chosen

Undo is disabled once a game reaches `Won` or `Draw` status. This keeps scoreboard consistency simple: once a result is recorded it is final. The backend returns `409 Conflict` if undo is attempted on a completed game.

### In-memory state

All game sessions are held in a `ConcurrentDictionary`-backed singleton. No database is needed for this exercise. Sessions are lost on server restart.

### `IScoreboardStore` abstraction

The raw `Scoreboard` model is not injected directly into controllers. `ScoreboardStore` wraps it with locking and exposes `RecordWin`, `RecordDraw`, and `Reset` methods, keeping mutation logic in one place.

### Flat board array

`BoardState` is a `List<string?>` with 9 elements. Index = `row * 3 + col`. This is simpler to serialise and consume on the frontend than a 2D array.

### Computer AI

Priority order: win > block > center > corner > random available cell. No minimax; the requirements only ask for these five priority levels.

---

## Clarifications and Assumptions

- Row and column values in move requests are zero-indexed.
- The frontend creates a new game session on page load and when the mode is switched. Each session gets a new UUID from the backend.
- "Reset Game" keeps the same game ID but clears the board and history; it does not affect the scoreboard.
- In Computer mode the human is always X and the computer is always O.
- The scoreboard is session-level (in-memory); it resets when the server restarts.

---

## Known Limitations

- No persistence — game state and scoreboard are lost on server restart.
- Only one active game session per browser tab (game ID is held in React state).
- Computer AI is heuristic, not minimax — it can be beaten with careful play.
- No authentication or multi-user support.

---

## Future Improvements

- Add a database (e.g. SQLite via EF Core) for persistence across restarts.
- Minimax with alpha-beta pruning for a stronger computer opponent.
- WebSocket support for real-time two-player across devices.
- Frontend unit tests with Vitest + React Testing Library.
- Docker Compose setup for one-command startup.

---

## AI Tools and Prompt Summary

Amazon Q Developer (IDE plugin) was used throughout this exercise.

Key prompts included:
- "Understand what is happening in the current repo" — used to map existing code before making changes.
- Providing the full functional requirements document and asking for a gap analysis and implementation plan.
- Iterative prompts to rewrite `App.tsx`, `styles.css`, fix backend wiring (`IScoreboardStore`, CORS), expand test coverage, and write this README.

Manual review and changes:
- Verified all backend endpoints matched the requirement table.
- Checked `IScoreboardStore` was properly registered in `Program.cs` and consumed in both controllers.
- Reviewed computer AI logic in `GameService.GetComputerMove` against the priority spec.
- Adjusted CSS layout for two-column desktop / single-column mobile.
- Confirmed undo behaviour matches Option A (disabled after completion).
