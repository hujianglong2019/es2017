/**
 * Tetris Game — 俄罗斯方块
 * Uses ES2017 features: class fields, Object.values
 */

const TETROMINOES = {
  I: { cells: [[1,1,1,1]], color: '#45b7d1' },
  O: { cells: [[1,1],[1,1]], color: '#f9ca24' },
  T: { cells: [[0,1,0],[1,1,1]], color: '#a29bfe' },
  S: { cells: [[0,1,1],[1,1,0]], color: '#6ab04c' },
  Z: { cells: [[1,1,0],[0,1,1]], color: '#eb4d4b' },
  J: { cells: [[1,0,0],[1,1,1]], color: '#0652DD' },
  L: { cells: [[0,0,1],[1,1,1]], color: '#fd9644' },
};

const SHAPES = Object.values(TETROMINOES);

const COLS = 10;
const ROWS = 20;

function randomShape() {
  return SHAPES[Math.floor(Math.random() * SHAPES.length)];
}

function rotateCW(matrix) {
  const rows = matrix.length;
  const cols = matrix[0].length;
  const result = Array.from({ length: cols }, () => new Array(rows).fill(0));
  for (let r = 0; r < rows; r++) {
    for (let c = 0; c < cols; c++) {
      result[c][rows - 1 - r] = matrix[r][c];
    }
  }
  return result;
}

export class TetrisGame {
  #canvas;
  #ctx;
  #previewCanvas;
  #previewCtx;
  #cellSize;
  #board;
  #current;
  #next;
  #score = 0;
  #lines = 0;
  #level = 1;
  #highScore = 0;
  #running = false;
  #paused = false;
  #loopId = null;

  #onScore;
  #onGameOver;

  constructor(canvas, previewCanvas, { onScore, onGameOver } = {}) {
    this.#canvas = canvas;
    this.#ctx = canvas.getContext('2d');
    this.#previewCanvas = previewCanvas;
    this.#previewCtx = previewCanvas.getContext('2d');
    this.#cellSize = Math.floor(canvas.height / ROWS);
    this.#onScore = onScore ?? (() => {});
    this.#onGameOver = onGameOver ?? (() => {});
    this.#bindKeys();
  }

  start() {
    this.#board = Array.from({ length: ROWS }, () => new Array(COLS).fill(null));
    this.#score = 0;
    this.#lines = 0;
    this.#level = 1;
    this.#running = true;
    this.#paused = false;
    this.#next = randomShape();
    this.#spawnPiece();
    this.#onScore(0, 0, 1);
    this.#scheduleNext();
  }

  stop() {
    this.#running = false;
    if (this.#loopId) {
      clearTimeout(this.#loopId);
      this.#loopId = null;
    }
  }

  togglePause() {
    if (!this.#running) return;
    this.#paused = !this.#paused;
    if (!this.#paused) this.#scheduleNext();
    else this.#draw();
  }

  get isPaused() { return this.#paused; }
  get score() { return this.#score; }
  get lines() { return this.#lines; }
  get level() { return this.#level; }
  get highScore() { return this.#highScore; }

  // ── Private ──────────────────────────────────────────────
  #speed() {
    return Math.max(80, 800 - (this.#level - 1) * 70);
  }

  #scheduleNext() {
    if (!this.#running || this.#paused) return;
    this.#loopId = setTimeout(() => this.#tick(), this.#speed());
  }

  #spawnPiece() {
    const shape = this.#next;
    this.#next = randomShape();
    this.#current = {
      cells: shape.cells,
      color: shape.color,
      x: Math.floor((COLS - shape.cells[0].length) / 2),
      y: 0,
    };
    this.#drawPreview();
  }

  #tick() {
    if (!this.#tryMove(0, 1)) {
      this.#lockPiece();
      const cleared = this.#clearLines();
      this.#updateScore(cleared);
      this.#spawnPiece();
      if (!this.#isValid(this.#current.cells, this.#current.x, this.#current.y)) {
        this.#running = false;
        if (this.#score > this.#highScore) this.#highScore = this.#score;
        this.#draw();
        this.#onGameOver(this.#score);
        return;
      }
    }
    this.#draw();
    this.#scheduleNext();
  }

  #tryMove(dx, dy) {
    const { cells, x, y } = this.#current;
    if (this.#isValid(cells, x + dx, y + dy)) {
      this.#current.x += dx;
      this.#current.y += dy;
      return true;
    }
    return false;
  }

  #tryRotate() {
    const rotated = rotateCW(this.#current.cells);
    const { x, y } = this.#current;
    // Wall kicks: try offsets 0, -1, +1, -2, +2
    for (const offset of [0, -1, 1, -2, 2]) {
      if (this.#isValid(rotated, x + offset, y)) {
        this.#current.cells = rotated;
        this.#current.x = x + offset;
        return;
      }
    }
  }

  #hardDrop() {
    while (this.#tryMove(0, 1)) { /* drop */ }
    this.#lockPiece();
    const cleared = this.#clearLines();
    this.#updateScore(cleared);
    this.#spawnPiece();
    if (!this.#isValid(this.#current.cells, this.#current.x, this.#current.y)) {
      this.#running = false;
      if (this.#score > this.#highScore) this.#highScore = this.#score;
      this.#draw();
      this.#onGameOver(this.#score);
      return;
    }
    this.#draw();
  }

  #isValid(cells, ox, oy) {
    for (let r = 0; r < cells.length; r++) {
      for (let c = 0; c < cells[r].length; c++) {
        if (!cells[r][c]) continue;
        const nx = ox + c;
        const ny = oy + r;
        if (nx < 0 || nx >= COLS || ny >= ROWS) return false;
        if (ny >= 0 && this.#board[ny][nx]) return false;
      }
    }
    return true;
  }

  #lockPiece() {
    const { cells, x, y, color } = this.#current;
    for (let r = 0; r < cells.length; r++) {
      for (let c = 0; c < cells[r].length; c++) {
        if (!cells[r][c]) continue;
        if (y + r >= 0) this.#board[y + r][x + c] = color;
      }
    }
  }

  #clearLines() {
    let cleared = 0;
    for (let r = ROWS - 1; r >= 0; r--) {
      if (this.#board[r].every(cell => cell !== null)) {
        this.#board.splice(r, 1);
        this.#board.unshift(new Array(COLS).fill(null));
        cleared++;
        r++; // recheck same index
      }
    }
    return cleared;
  }

  #updateScore(cleared) {
    const points = [0, 100, 300, 500, 800];
    this.#score += (points[cleared] ?? 800) * this.#level;
    this.#lines += cleared;
    this.#level = Math.floor(this.#lines / 10) + 1;
    this.#onScore(this.#score, this.#lines, this.#level);
  }

  #ghostY() {
    let gy = this.#current.y;
    while (this.#isValid(this.#current.cells, this.#current.x, gy + 1)) gy++;
    return gy;
  }

  #draw() {
    const ctx = this.#ctx;
    const cs = this.#cellSize;
    const W = COLS * cs;
    const H = ROWS * cs;

    ctx.fillStyle = '#0d0d1a';
    ctx.fillRect(0, 0, W, H);

    // Grid
    ctx.strokeStyle = 'rgba(15,52,96,0.3)';
    ctx.lineWidth = 0.5;
    for (let c = 0; c <= COLS; c++) {
      ctx.beginPath(); ctx.moveTo(c * cs, 0); ctx.lineTo(c * cs, H); ctx.stroke();
    }
    for (let r = 0; r <= ROWS; r++) {
      ctx.beginPath(); ctx.moveTo(0, r * cs); ctx.lineTo(W, r * cs); ctx.stroke();
    }

    // Board cells
    for (let r = 0; r < ROWS; r++) {
      for (let c = 0; c < COLS; c++) {
        if (this.#board[r][c]) {
          this.#drawCell(ctx, c, r, this.#board[r][c], cs);
        }
      }
    }

    // Ghost piece
    const gy = this.#ghostY();
    for (let r = 0; r < this.#current.cells.length; r++) {
      for (let c = 0; c < this.#current.cells[r].length; c++) {
        if (!this.#current.cells[r][c]) continue;
        this.#drawCell(ctx, this.#current.x + c, gy + r, this.#current.color, cs, 0.25);
      }
    }

    // Active piece
    for (let r = 0; r < this.#current.cells.length; r++) {
      for (let c = 0; c < this.#current.cells[r].length; c++) {
        if (!this.#current.cells[r][c]) continue;
        this.#drawCell(ctx, this.#current.x + c, this.#current.y + r, this.#current.color, cs);
      }
    }

    // Pause overlay
    if (this.#paused) {
      ctx.fillStyle = 'rgba(0,0,0,0.55)';
      ctx.fillRect(0, 0, W, H);
      ctx.fillStyle = '#e94560';
      ctx.font = `bold ${Math.floor(cs * 1.4)}px Courier New`;
      ctx.textAlign = 'center';
      ctx.fillText('PAUSED', W / 2, H / 2);
    }
  }

  #drawCell(ctx, col, row, color, cs, alpha = 1) {
    ctx.globalAlpha = alpha;
    ctx.fillStyle = color;
    ctx.fillRect(col * cs + 1, row * cs + 1, cs - 2, cs - 2);
    // Highlight
    ctx.fillStyle = 'rgba(255,255,255,0.2)';
    ctx.fillRect(col * cs + 1, row * cs + 1, cs - 2, 3);
    ctx.fillRect(col * cs + 1, row * cs + 1, 3, cs - 2);
    ctx.globalAlpha = 1;
  }

  #drawPreview() {
    const ctx = this.#previewCtx;
    const W = this.#previewCanvas.width;
    const H = this.#previewCanvas.height;
    ctx.fillStyle = '#0d0d1a';
    ctx.fillRect(0, 0, W, H);

    const cs = 22;
    const cells = this.#next.cells;
    const ox = Math.floor((W - cells[0].length * cs) / 2);
    const oy = Math.floor((H - cells.length * cs) / 2);

    for (let r = 0; r < cells.length; r++) {
      for (let c = 0; c < cells[r].length; c++) {
        if (!cells[r][c]) continue;
        ctx.fillStyle = this.#next.color;
        ctx.fillRect(ox + c * cs + 1, oy + r * cs + 1, cs - 2, cs - 2);
        ctx.fillStyle = 'rgba(255,255,255,0.2)';
        ctx.fillRect(ox + c * cs + 1, oy + r * cs + 1, cs - 2, 3);
        ctx.fillRect(ox + c * cs + 1, oy + r * cs + 1, 3, cs - 2);
      }
    }
  }

  #bindKeys() {
    document.addEventListener('keydown', e => {
      if (!this.#running || this.#paused) {
        if ((e.key === 'p' || e.key === 'P') && this.#running) this.togglePause();
        return;
      }
      switch (e.key) {
        case 'ArrowLeft':  case 'a': e.preventDefault(); this.#tryMove(-1, 0); this.#draw(); break;
        case 'ArrowRight': case 'd': e.preventDefault(); this.#tryMove(1, 0);  this.#draw(); break;
        case 'ArrowDown':  case 's': e.preventDefault(); this.#tryMove(0, 1);  this.#draw(); break;
        case 'ArrowUp':    case 'w': e.preventDefault(); this.#tryRotate();    this.#draw(); break;
        case ' ':                    e.preventDefault(); this.#hardDrop();              break;
        case 'p': case 'P':          this.togglePause();                                break;
      }
    });
  }
}
