# Tic-Tac-Toe Monorepo

A full-stack Tic-Tac-Toe application with a **React + TypeScript** frontend and an **ASP.NET Core (.NET 8)** backend. The backend owns all game state, rules, move history, and scoreboard. The frontend calls the backend REST API and renders whatever it returns.

---

## Table of Contents

1. [Project Overview](#project-overview)
2. [Tech Stack](#tech-stack)
3. [Project Structure](#project-structure)
4. [Prerequisites](#prerequisites)
5. [How to Run the Backend](#how-to-run-the-backend)
6. [How to Run the Frontend](#how-to-run-the-frontend)
7. [How to Run Tests](#how-to-run-tests)
8. [Features Implemented](#features-implemented)
9. [How to Play](#how-to-play)
10. [API Endpoint Summary](#api-endpoint-summary)
11. [Design Decisions](#design-decisions)
12. [Clarifications and Assumptions](#clarifications-and-assumptions)
13. [Known Limitations](#known-limitations)
14. [Future Improvements](#future-improvements)
15. [AI Tools and Prompt Summary](#ai-tools-and-prompt-summary)

---

## Project Overview

Two people can play Tic-Tac-Toe against each other (Two Player mode), or one person can play against a computer opponent (Computer mode). Every game action — creating a session, making a move, undoing, resetting, and reading the scoreboard — goes through the REST API. The React frontend holds only the current game ID in state; everything else comes from the backend response.

---

## Tech Stack

| Layer     | Technology                                          |
|-----------|-----------------------------------------------------|
| Frontend  | React 19, TypeScript 5, Vite 7                      |
| Backend   | ASP.NET Core Web API, .NET 8, C#                    |
| Tests     | xUnit 2.9, coverlet (backend unit tests)            |
| State     | In-memory singleton services (no database required) |

---

## Project Structure

```
tictactoe-monorepo/
├── backend/                        # ASP.NET Core Web API
│   ├── Controllers/
│   │   ├── GamesController.cs      # All game endpoints (/api/games/...)
│   │   └── ScoreboardController.cs # Scoreboard endpoints (/api/scoreboard/...)
│   ├── Data/
│   │   ├── IGameRepository.cs      # Repository interface
│   │   └── InMemoryGameRepository.cs # Thread-safe in-memory game store
│   ├── Models/
│   │   ├── Game.cs                 # Core game entity
│   │   ├── GameMode.cs             # Enum: TwoPlayer | Computer
│   │   ├── GameStatus.cs           # Enum: InProgress | Won | Draw
│   │   ├── Move.cs                 # Single move record
│   │   ├── MoveRequest.cs          # POST /moves request body
│   │   ├── CreateGameRequest.cs    # POST /games request body
│   │   └── Scoreboard.cs           # X wins / O wins / draws
│   ├── Services/
│   │   ├── IGameService.cs         # Game logic interface
│   │   ├── GameService.cs          # Win/draw detection, undo, computer AI
│   │   ├── IScoreboardStore.cs     # Scoreboard store interface
│   │   └── ScoreboardStore.cs      # Thread-safe scoreboard with locking
│   ├── Program.cs                  # App entry point, DI wiring, CORS
│   └── TicTacToe.Backend.csproj
│
├── backend.Tests/                  # xUnit test project
│   ├── GameServiceTests.cs         # 29 unit tests covering all logic
│   └── TicTacToe.Backend.Tests.csproj
│
├── frontend/                       # React + TypeScript (Vite)
│   ├── src/
│   │   ├── App.tsx                 # Entire UI — board, history, scoreboard
│   │   ├── main.tsx                # React root mount
│   │   ├── styles.css              # All styles (dark theme, responsive)
│   │   └── vite-env.d.ts
│   ├── index.html
│   ├── vite.config.ts              # Dev server port 5173, proxy /api → 5080
│   ├── tsconfig.json
│   └── package.json
│
└── README.md
```

---

## Prerequisites

Make sure the following are installed before running the project.

### Backend
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

Verify:
```bash
dotnet --version
# should print 8.x.x
```

### Frontend
- [Node.js](https://nodejs.org/) v18 or later
- npm v9 or later (bundled with Node.js)

Verify:
```bash
node --version   # v18+
npm --version    # 9+
```

---

## How to Run the Backend

Open a terminal and run:

```bash
cd tictactoe-monorepo/backend
dotnet restore
dotnet run
```

The API starts on **http://localhost:5080**.

You should see output like:
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5080
```

To stop the server press `Ctrl + C`.

> **Note:** The backend stores all data in memory. Restarting the server clears all game sessions and the scoreboard.

---

## How to Run the Frontend

Open a **second terminal** (keep the backend running) and run:

```bash
cd tictactoe-monorepo/frontend
npm install
npm run dev
```

The dev server starts on **http://localhost:5173**.

Open that URL in your browser. Vite automatically proxies every `/api/...` request to `http://localhost:5080`, so no manual CORS or URL configuration is needed in the browser.

To stop the dev server press `Ctrl + C`.

### Build for production

```bash
npm run build
```

Output goes to `frontend/dist/`. Serve it with any static file server and point it at the backend.

---

## How to Run Tests

From the repo root:

```bash
dotnet test backend.Tests/TicTacToe.Backend.Tests.csproj
```

Expected output:
```
Test Run Successful.
Total tests: 29
     Passed: 29
```

To run with verbose output:
```bash
dotnet test backend.Tests/TicTacToe.Backend.Tests.csproj --logger "console;verbosity=normal"
```

### What is tested (29 tests)

| Category | Tests |
|---|---|
| Game creation | Correct initial state (board empty, player X, InProgress) |
| Move validation | Occupied cell rejected, out-of-bounds rejected, wrong player rejected, valid move accepted |
| Turn switching | Player alternates X → O → X after each valid move |
| Row win | All 3 rows detected |
| Column win | All 3 columns detected |
| Diagonal win | Both diagonals detected |
| Draw | Full board with no winner sets Draw status |
| Move after completion | ValidateMove returns false when game is Won or Draw |
| Computer AI — win | Plays winning move when available |
| Computer AI — block | Blocks human winning move |
| Computer AI — center | Takes center when available |
| Computer AI — corner | Takes a corner when center is taken |
| Computer AI — fallback | Takes any available cell as last resort |
| Undo (Two Player) | Removes last 1 move, restores correct player |
| Undo (Computer) | Removes last 2 moves, restores X's turn |
| Undo after completion | Both undo methods return false on Won/Draw game |
| Reset game | Board cleared, history cleared, player reset to X |
| Scoreboard recording | X wins, O wins, and draws incremented correctly |
| Scoreboard reset | All counts return to zero |

---

## Features Implemented

- 3×3 clickable game board
- Two game modes: **Two Player** and **vs Computer**
- Turn indicator — clearly shows whose turn it is
- Win detection for all rows, columns, and diagonals
- Winning cells highlighted with a gold pulse animation
- Draw detection when all 9 cells are filled and no winner
- Winner / draw message displayed on game end
- All board cells locked after game ends
- Move history table showing move number, player, and position
- **Undo** — removes last move (Two Player) or last move pair (Computer mode)
- Undo button disabled when no moves exist or game is complete
- **Reset Game** — clears board and history, scoreboard unchanged
- **Scoreboard** — tracks X wins, O wins, draws across games
- Scoreboard updates automatically when a game completes
- **Reset Scoreboard** — separate button, does not affect current game
- Computer AI with priority: win → block → center → corner → random
- Backend validates every move (occupied, out-of-bounds, wrong player, completed game)
- Error messages displayed in the UI for invalid actions
- Responsive layout — works on laptop and mobile browsers

---

## How to Play

1. Start both the backend and frontend (see instructions above).
2. Open **http://localhost:5173** in your browser.
3. Choose a game mode at the top:
   - **Two Player** — both X and O are controlled by people taking turns.
   - **vs Computer** — you play as X, the computer plays as O automatically.
4. Click any empty cell on the board to place your mark.
5. The status line above the board shows whose turn it is.
6. When someone wins, the three winning cells are highlighted in gold and the result is shown.
7. If all 9 cells are filled with no winner, the game ends as a draw.
8. Use the buttons below the board:
   - **↩ Undo** — take back the last move. In Computer mode it takes back both your move and the computer's response. Disabled after game ends.
   - **↺ Reset Game** — start a fresh game. The scoreboard is not affected.
9. The **Scoreboard** panel on the right tracks wins and draws across all games in the current session.
10. Click **Reset** inside the Scoreboard panel to zero all counts.

---

## API Endpoint Summary

All endpoints are prefixed with `/api`. The backend runs on `http://localhost:5080`.

| Method | Endpoint | Description |
|--------|----------|-------------|
| `POST` | `/api/games` | Create a new game session |
| `GET` | `/api/games/{id}` | Get current state of a game |
| `POST` | `/api/games/{id}/moves` | Submit a player move |
| `POST` | `/api/games/{id}/undo` | Undo last move(s) |
| `POST` | `/api/games/{id}/reset` | Reset board and history (keep scoreboard) |
| `GET` | `/api/scoreboard` | Get current scoreboard |
| `POST` | `/api/scoreboard/reset` | Reset scoreboard to zero |

---

### POST `/api/games` — Create game

**Request body:**
```json
{
  "gameMode": "TwoPlayer"
}
```

`gameMode` values: `"TwoPlayer"` or `"Computer"`.

**Response:** `201 Created` — full game state (see Game State Response below).

---

### GET `/api/games/{id}` — Get game state

**Response:** `200 OK` — full game state.  
**Response:** `404 Not Found` if the game ID does not exist.

---

### POST `/api/games/{id}/moves` — Make a move

**Request body:**
```json
{
  "row": 0,
  "column": 2
}
```

Row and column are **zero-indexed** (0, 1, or 2).  
In Computer mode, the computer's response move is applied automatically in the same request.

**Response:** `200 OK` — updated game state.  
**Response:** `400 Bad Request` — if the move is invalid:
```json
{ "error": "Invalid move." }
```

**Response:** `404 Not Found` — if the game ID does not exist.

---

### POST `/api/games/{id}/undo` — Undo

- In **Two Player** mode: removes the most recent move.
- In **Computer** mode: removes the computer's last move and the human's previous move together.
- Undo is disabled after a game is completed (Option A — see Design Decisions).

**Response:** `200 OK` — updated game state.  
**Response:** `400 Bad Request` — nothing to undo:
```json
{ "error": "Nothing to undo." }
```
**Response:** `409 Conflict` — game already completed:
```json
{ "error": "Undo is disabled after the game is completed." }
```

---

### POST `/api/games/{id}/reset` — Reset game

Clears the board, move history, winner, and status. Sets current player back to X. The scoreboard is **not** changed.

**Response:** `200 OK` — fresh game state (same game ID).

---

### GET `/api/scoreboard` — Get scoreboard

**Response:** `200 OK`:
```json
{
  "xWins": 3,
  "oWins": 1,
  "draws": 2
}
```

---

### POST `/api/scoreboard/reset` — Reset scoreboard

**Response:** `200 OK`:
```json
{
  "xWins": 0,
  "oWins": 0,
  "draws": 0
}
```

---

### Game State Response

All game endpoints return this shape:

```json
{
  "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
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

**Field reference:**

| Field | Type | Description |
|-------|------|-------------|
| `id` | string (UUID) | Unique game session identifier |
| `boardState` | array[9] of string\|null | Flat board — index = `row * 3 + col`. `null` = empty, `"X"` or `"O"` = filled |
| `currentPlayer` | string | `"X"` or `"O"` — whose turn it is |
| `gameMode` | string | `"TwoPlayer"` or `"Computer"` |
| `status` | string | `"InProgress"`, `"Won"`, or `"Draw"` |
| `winner` | string\|null | `"X"`, `"O"`, or `null` |
| `winningCells` | array of int | Board indexes of the three winning cells (empty if no winner) |
| `moveHistory` | array of Move | All moves played in order |

**Board index layout:**
```
0 | 1 | 2
---------
3 | 4 | 5
---------
6 | 7 | 8
```

---

## Design Decisions

### Scoreboard and Undo — Option A

Undo is **disabled** once a game reaches `Won` or `Draw`. This was chosen for simplicity: once a result is recorded in the scoreboard it is final. The backend returns `409 Conflict` for undo attempts on a completed game. This is documented per the requirement's Option A / Option B choice.

### `IScoreboardStore` abstraction

The raw `Scoreboard` model is never injected directly into controllers. `ScoreboardStore` wraps it behind an interface with `RecordWin`, `RecordDraw`, and `Reset` methods. All mutation is locked internally so concurrent requests cannot corrupt counts.

### In-memory state

`InMemoryGameRepository` holds games in a `Dictionary<Guid, Game>` protected by a lock. No database is required. State is lost on server restart — this is acceptable for a local exercise.

### Flat board array

`BoardState` is a `List<string?>` with 9 elements (`index = row * 3 + col`). This is simpler to serialise as JSON and easier to index in the frontend than a 2D array.

### Computer AI (no minimax)

The AI uses a fixed priority heuristic: win → block → center → corner → any available cell. This matches exactly what the requirements specify. A minimax implementation would be unbeatable but was not asked for.

### Frontend holds only game ID

The React app does not maintain any local game logic. It stores the game UUID and re-renders from the backend response after every action. This keeps the frontend thin and the backend as the single source of truth.

---

## Clarifications and Assumptions

- Row and column in move requests are zero-indexed (0–2).
- Switching game mode creates a brand-new game session (new UUID).
- "Reset Game" reuses the same game ID — it clears board and history only.
- In Computer mode, human is always X and computer is always O.
- The scoreboard persists only for the current server session (no database).
- Only one active game per browser tab. Multiple tabs get independent game sessions.

---

## Known Limitations

- No persistence — all data is lost when the backend restarts.
- Computer AI can be beaten; it is not optimal (no minimax).
- In Computer mode, Undo requires at least 2 moves in history (a human move and a computer response). If you undo before the computer has moved, the button shows an error.
- No real-time multiplayer — two players must share the same browser tab.
- No authentication or session security.

---

## Future Improvements

- SQLite or PostgreSQL via EF Core for persistent game history.
- Minimax with alpha-beta pruning for an unbeatable computer opponent.
- WebSocket (SignalR) for real-time two-player across separate browsers.
- Frontend tests with Vitest + React Testing Library.
- Docker Compose for single-command startup of both services.
- Game history browser — list of past completed games.

---

## AI Tools and Prompt Summary

**Tool used:** Amazon Q Developer (IDE plugin, agentic coding mode).

### Key prompts

1. *"Understand what is happening in the current directory / repo"* — initial codebase exploration before making any changes.
2. Pasted the full functional requirements document — asked for a gap analysis between existing code and requirements, and a step-by-step implementation plan.
3. *"Will use React TypeScript not Angular"* — corrected the frontend tech stack assumption.
4. *"In README add all details how to run and what is there"* — this rewrite.

### What the AI generated

- Complete rewrite of `App.tsx` with all game features wired to correct API endpoints.
- Complete rewrite of `styles.css` with two-column layout, winning cell animation, responsive breakpoints.
- Backend wiring fix: replaced raw `Scoreboard` singleton with `IScoreboardStore` / `ScoreboardStore` in `Program.cs`, `GamesController`, and `ScoreboardController`.
- Expanded `GameServiceTests.cs` from 11 to 29 tests covering all required test cases.
- This README.

### What was manually reviewed

- Verified all 7 API endpoints matched the requirement table exactly.
- Confirmed `IScoreboardStore` was registered in DI and consumed in both controllers.
- Reviewed `GameService.GetComputerMove` priority logic against the spec (win → block → center → corner → random).
- Checked CORS origin matched the Vite dev server port (5173).
- Confirmed undo behaviour matches Option A (disabled after game completion).
- Ran `dotnet build` and `dotnet test` to verify 0 errors and 29/29 passing.
- Ran `npx tsc --noEmit` to verify 0 TypeScript errors in the frontend.
