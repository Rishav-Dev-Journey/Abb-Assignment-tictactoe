# Tic-Tac-Toe Monorepo

A two-part Tic-Tac-Toe app with a React + TypeScript frontend and a .NET Web API backend that keeps game state in memory.

## Structure

- `backend/` - ASP.NET Core Web API
- `backend.Tests/` - xUnit tests for the game service and undo rules
- `frontend/` - Vite + React + TypeScript client

## Backend model decisions

- Board state uses a flat `List<string?>` with 9 cells for simpler JSON serialization.
- Undo is disabled after a game completes to avoid scoreboard rollback complexity.

## Run the backend

```bash
cd backend
dotnet restore
dotnet run
```

The API listens on `http://localhost:5080` and exposes endpoints under `http://localhost:5080/api/games` and `http://localhost:5080/api/scoreboard`.

## Run the frontend

```bash
cd frontend
npm install
npm run dev
```

By default the frontend talks to the backend API under `http://localhost:5080/api`.

## Run the backend tests

```bash
dotnet test backend.Tests/TicTacToe.Backend.Tests.csproj
```
