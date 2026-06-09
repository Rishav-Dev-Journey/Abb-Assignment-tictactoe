import { useCallback, useEffect, useRef, useState } from 'react';

const API = '/api';

type GameMode = 'TwoPlayer' | 'Computer';
type GameStatus = 'InProgress' | 'Won' | 'Draw';

interface Move {
  moveNumber: number;
  player: string;
  row: number;
  column: number;
}

interface Game {
  id: string;
  boardState: (string | null)[];
  currentPlayer: string;
  gameMode: GameMode;
  status: GameStatus;
  winner: string | null;
  winningCells: number[];
  moveHistory: Move[];
}

interface Scoreboard {
  xWins: number;
  oWins: number;
  draws: number;
}

export default function App() {
  const [game, setGame] = useState<Game | null>(null);
  const [scoreboard, setScoreboard] = useState<Scoreboard>({ xWins: 0, oWins: 0, draws: 0 });
  const [mode, setMode] = useState<GameMode>('TwoPlayer');
  const [error, setError] = useState('');
  const [busy, setBusy] = useState(false);
  const prevStatus = useRef<GameStatus>('InProgress');

  const fetchScoreboard = useCallback(async () => {
    const res = await fetch(`${API}/scoreboard`);
    if (res.ok) setScoreboard(await res.json() as Scoreboard);
  }, []);

  const startGame = useCallback(async (selectedMode: GameMode) => {
    setError('');
    setBusy(true);
    try {
      const res = await fetch(`${API}/games`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ gameMode: selectedMode }),
      });
      const g = await res.json() as Game;
      prevStatus.current = 'InProgress';
      setGame(g);
    } finally {
      setBusy(false);
    }
  }, []);

  useEffect(() => {
    void fetchScoreboard();
    void startGame(mode);
  }, []); // eslint-disable-line react-hooks/exhaustive-deps

  // refresh scoreboard whenever a game completes
  useEffect(() => {
    if (!game) return;
    if (prevStatus.current === 'InProgress' && game.status !== 'InProgress') {
      void fetchScoreboard();
    }
    prevStatus.current = game.status;
  }, [game, fetchScoreboard]);

  async function handleModeChange(newMode: GameMode) {
    setMode(newMode);
    await startGame(newMode);
  }

  async function handleCellClick(idx: number) {
    if (!game || busy || game.status !== 'InProgress') return;
    setError('');
    setBusy(true);
    try {
      const row = Math.floor(idx / 3);
      const col = idx % 3;
      const res = await fetch(`${API}/games/${game.id}/moves`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ row, column: col }),
      });
      if (!res.ok) {
        const payload = await res.json() as { error?: string };
        setError(payload.error ?? 'Invalid move.');
        return;
      }
      setGame(await res.json() as Game);
    } finally {
      setBusy(false);
    }
  }

  async function handleUndo() {
    if (!game || busy) return;
    setError('');
    setBusy(true);
    try {
      const res = await fetch(`${API}/games/${game.id}/undo`, { method: 'POST' });
      if (!res.ok) {
        const payload = await res.json() as { error?: string };
        setError(payload.error ?? 'Cannot undo.');
        return;
      }
      setGame(await res.json() as Game);
    } finally {
      setBusy(false);
    }
  }

  async function handleReset() {
    if (!game || busy) return;
    setError('');
    setBusy(true);
    try {
      const res = await fetch(`${API}/games/${game.id}/reset`, { method: 'POST' });
      const g = await res.json() as Game;
      prevStatus.current = 'InProgress';
      setGame(g);
    } finally {
      setBusy(false);
    }
  }

  async function handleResetScoreboard() {
    setBusy(true);
    try {
      const res = await fetch(`${API}/scoreboard/reset`, { method: 'POST' });
      if (res.ok) setScoreboard(await res.json() as Scoreboard);
    } finally {
      setBusy(false);
    }
  }

  const finished = game ? game.status !== 'InProgress' : false;
  const canUndo = !!game && !busy && game.status === 'InProgress' && game.moveHistory.length > 0;

  function statusText() {
    if (!game) return '…';
    if (game.status === 'Won') return `🎉 Player ${game.winner} wins!`;
    if (game.status === 'Draw') return "It's a draw!";
    return `Turn: Player ${game.currentPlayer}`;
  }

  return (
    <main className="shell">
      <h1 className="title">Tic-Tac-Toe</h1>

      {/* Mode selector */}
      <div className="mode-bar">
        <button
          className={`mode-btn${mode === 'TwoPlayer' ? ' active' : ''}`}
          onClick={() => void handleModeChange('TwoPlayer')}
          disabled={busy}
        >
          Two Player
        </button>
        <button
          className={`mode-btn${mode === 'Computer' ? ' active' : ''}`}
          onClick={() => void handleModeChange('Computer')}
          disabled={busy}
        >
          vs Computer
        </button>
      </div>

      <div className="layout">
        {/* Left: board + controls */}
        <div className="left-panel">
          <p className="status-text">{statusText()}</p>

          <div className="board" role="grid" aria-label="Tic-tac-toe board">
            {(game?.boardState ?? Array(9).fill(null)).map((cell, idx) => {
              const isWinning = game?.winningCells.includes(idx) ?? false;
              return (
                <button
                  key={idx}
                  type="button"
                  className={`square${isWinning ? ' winning' : ''}`}
                  onClick={() => void handleCellClick(idx)}
                  disabled={!!cell || finished || busy}
                  aria-label={`Row ${Math.floor(idx / 3) + 1}, Column ${(idx % 3) + 1}`}
                >
                  <span className={cell === 'X' ? 'x' : cell === 'O' ? 'o' : ''}>{cell ?? ''}</span>
                </button>
              );
            })}
          </div>

          {error && <p className="error">{error}</p>}

          <div className="btn-row">
            <button className="btn" onClick={() => void handleUndo()} disabled={!canUndo}>
              ↩ Undo
            </button>
            <button className="btn" onClick={() => void handleReset()} disabled={!game || busy}>
              ↺ Reset Game
            </button>
          </div>
        </div>

        {/* Right: scoreboard + move history */}
        <div className="right-panel">
          <section className="card">
            <div className="card-header">
              <span className="card-title">Scoreboard</span>
              <button className="btn-sm" onClick={() => void handleResetScoreboard()} disabled={busy}>
                Reset
              </button>
            </div>
            <div className="score-grid">
              <div className="score-item">
                <span className="score-label x">X Wins</span>
                <span className="score-value">{scoreboard.xWins}</span>
              </div>
              <div className="score-item">
                <span className="score-label o">O Wins</span>
                <span className="score-value">{scoreboard.oWins}</span>
              </div>
              <div className="score-item">
                <span className="score-label">Draws</span>
                <span className="score-value">{scoreboard.draws}</span>
              </div>
            </div>
          </section>

          <section className="card">
            <div className="card-header">
              <span className="card-title">Move History</span>
            </div>
            {!game || game.moveHistory.length === 0 ? (
              <p className="empty-history">No moves yet.</p>
            ) : (
              <table className="history-table">
                <thead>
                  <tr>
                    <th>#</th>
                    <th>Player</th>
                    <th>Position</th>
                  </tr>
                </thead>
                <tbody>
                  {game.moveHistory.map((m) => (
                    <tr key={m.moveNumber}>
                      <td>{m.moveNumber}</td>
                      <td className={m.player === 'X' ? 'x' : 'o'}>{m.player}</td>
                      <td>Row {m.row + 1}, Col {m.column + 1}</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            )}
          </section>
        </div>
      </div>
    </main>
  );
}
