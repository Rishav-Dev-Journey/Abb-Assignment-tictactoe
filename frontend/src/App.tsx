import { useEffect, useState } from 'react';

type GameState = {
  board: string[];
  currentPlayer: string;
  winner: string | null;
  isDraw: boolean;
  status: string;
};

const emptyState: GameState = {
  board: Array(9).fill(''),
  currentPlayer: 'X',
  winner: null,
  isDraw: false,
  status: 'Turn: X'
};

const apiBase = import.meta.env.VITE_API_BASE_URL ?? '/api';

export default function App() {
  const [game, setGame] = useState<GameState>(emptyState);
  const [error, setError] = useState('');

  useEffect(() => {
    void loadState();
  }, []);

  async function loadState() {
    const response = await fetch(`${apiBase}/game/state`);
    const state = (await response.json()) as GameState;
    setGame(state);
  }

  async function play(index: number) {
    setError('');

    const response = await fetch(`${apiBase}/game/move`, {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json'
      },
      body: JSON.stringify({ index })
    });

    if (!response.ok) {
      const payload = (await response.json()) as { error?: string };
      setError(payload.error ?? 'Unable to make that move.');
      return;
    }

    const state = (await response.json()) as GameState;
    setGame(state);
  }

  async function resetGame() {
    setError('');

    const response = await fetch(`${apiBase}/game/reset`, {
      method: 'POST'
    });

    const state = (await response.json()) as GameState;
    setGame(state);
  }

  const finished = Boolean(game.winner) || game.isDraw;

  return (
    <main className="shell">
      <section className="hero">
        <p className="eyebrow">React + TypeScript frontend</p>
        <h1>Tic-Tac-Toe monorepo</h1>
        <p className="lede">
          The frontend talks to the .NET backend over <span>/api</span>, so both parts can live in the same repo.
        </p>
      </section>

      <section className="game-card">
        <div className="status-row">
          <div>
            <p className="label">Game status</p>
            <h2>{game.status}</h2>
          </div>
          <button type="button" className="secondary" onClick={resetGame}>
            Reset
          </button>
        </div>

        <div className="board" role="grid" aria-label="Tic-tac-toe board">
          {game.board.map((cell, index) => (
            <button
              key={index}
              type="button"
              className="square"
              onClick={() => void play(index)}
              disabled={Boolean(cell) || finished}
              aria-label={`Square ${index + 1}`}
            >
              {cell}
            </button>
          ))}
        </div>

        <div className="footer-row">
          <p className="caption">
            Backend: ASP.NET Core on <strong>http://localhost:5080</strong>
          </p>
          {error ? <p className="error">{error}</p> : null}
        </div>
      </section>
    </main>
  );
}
