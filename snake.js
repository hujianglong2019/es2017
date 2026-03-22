/**
 * Snake Game — 贪吃蛇
 * Uses ES2017 features: class fields
 */

export class SnakeGame {
  #canvas;
  #ctx;
  #cellSize = 20;
  #cols;
  #rows;
  #snake;
  #direction;
  #nextDirection;
  #food;
  #score = 0;
  #highScore = 0;
  #running = false;
  #paused = false;
  #loopId = null;
  #speed = 150; // ms per tick

  #onScore;
  #onGameOver;

  constructor(canvas, { onScore, onGameOver } = {}) {
    this.#canvas = canvas;
    this.#ctx = canvas.getContext('2d');
    this.#cols = Math.floor(canvas.width / this.#cellSize);
    this.#rows = Math.floor(canvas.height / this.#cellSize);
    this.#onScore = onScore ?? (() => {});
    this.#onGameOver = onGameOver ?? (() => {});

    this.#bindKeys();
  }

  start() {
    this.#score = 0;
    this.#speed = 150;
    this.#snake = [
      { x: 10, y: 10 },
      { x: 9, y: 10 },
      { x: 8, y: 10 },
    ];
    this.#direction = { x: 1, y: 0 };
    this.#nextDirection = { x: 1, y: 0 };
    this.#placeFood();
    this.#running = true;
    this.#paused = false;
    this.#onScore(0);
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
  }

  get isPaused() { return this.#paused; }

  // ── Private ──────────────────────────────────────────────
  #scheduleNext() {
    if (!this.#running || this.#paused) return;
    this.#loopId = setTimeout(() => this.#tick(), this.#speed);
  }

  #tick() {
    this.#direction = this.#nextDirection;
    const head = {
      x: (this.#snake[0].x + this.#direction.x + this.#cols) % this.#cols,
      y: (this.#snake[0].y + this.#direction.y + this.#rows) % this.#rows,
    };

    // Self-collision
    if (this.#snake.some(seg => seg.x === head.x && seg.y === head.y)) {
      this.#running = false;
      if (this.#score > this.#highScore) this.#highScore = this.#score;
      this.#draw();
      this.#onGameOver(this.#score);
      return;
    }

    this.#snake.unshift(head);

    if (head.x === this.#food.x && head.y === this.#food.y) {
      this.#score += 10;
      this.#speed = Math.max(60, this.#speed - 2);
      this.#onScore(this.#score);
      this.#placeFood();
    } else {
      this.#snake.pop();
    }

    this.#draw();
    this.#scheduleNext();
  }

  #placeFood() {
    let pos;
    do {
      pos = {
        x: Math.floor(Math.random() * this.#cols),
        y: Math.floor(Math.random() * this.#rows),
      };
    } while (this.#snake.some(s => s.x === pos.x && s.y === pos.y));
    this.#food = pos;
  }

  #draw() {
    const ctx = this.#ctx;
    const cs = this.#cellSize;
    const { width, height } = this.#canvas;

    // Background
    ctx.fillStyle = '#0d0d1a';
    ctx.fillRect(0, 0, width, height);

    // Grid (subtle)
    ctx.strokeStyle = 'rgba(15, 52, 96, 0.3)';
    ctx.lineWidth = 0.5;
    for (let x = 0; x < this.#cols; x++) {
      ctx.beginPath();
      ctx.moveTo(x * cs, 0);
      ctx.lineTo(x * cs, height);
      ctx.stroke();
    }
    for (let y = 0; y < this.#rows; y++) {
      ctx.beginPath();
      ctx.moveTo(0, y * cs);
      ctx.lineTo(width, y * cs);
      ctx.stroke();
    }

    // Food (pulsing red dot)
    ctx.fillStyle = '#e94560';
    ctx.shadowColor = '#e94560';
    ctx.shadowBlur = 10;
    ctx.fillRect(
      this.#food.x * cs + 2,
      this.#food.y * cs + 2,
      cs - 4,
      cs - 4
    );
    ctx.shadowBlur = 0;

    // Snake
    this.#snake.forEach((seg, i) => {
      const ratio = 1 - i / this.#snake.length;
      ctx.fillStyle = `rgba(78, 205, 196, ${0.4 + ratio * 0.6})`;
      ctx.fillRect(seg.x * cs + 1, seg.y * cs + 1, cs - 2, cs - 2);
    });

    // Head highlight
    const head = this.#snake[0];
    ctx.fillStyle = '#4ecdc4';
    ctx.shadowColor = '#4ecdc4';
    ctx.shadowBlur = 8;
    ctx.fillRect(head.x * cs + 1, head.y * cs + 1, cs - 2, cs - 2);
    ctx.shadowBlur = 0;

    // Paused overlay
    if (this.#paused) {
      ctx.fillStyle = 'rgba(0,0,0,0.55)';
      ctx.fillRect(0, 0, width, height);
      ctx.fillStyle = '#e94560';
      ctx.font = 'bold 28px Courier New';
      ctx.textAlign = 'center';
      ctx.fillText('PAUSED', width / 2, height / 2);
    }
  }

  #bindKeys() {
    const dirMap = {
      ArrowUp:    { x:  0, y: -1 },
      ArrowDown:  { x:  0, y:  1 },
      ArrowLeft:  { x: -1, y:  0 },
      ArrowRight: { x:  1, y:  0 },
      w: { x:  0, y: -1 },
      s: { x:  0, y:  1 },
      a: { x: -1, y:  0 },
      d: { x:  1, y:  0 },
    };

    document.addEventListener('keydown', e => {
      if (!this.#running) return;
      const dir = dirMap[e.key];
      if (dir) {
        e.preventDefault();
        // Prevent reversing
        if (dir.x !== -this.#direction.x || dir.y !== -this.#direction.y) {
          this.#nextDirection = dir;
        }
      }
      if (e.key === 'p' || e.key === 'P') this.togglePause();
    });

    // Touch / swipe support
    let touchStart = null;
    this.#canvas.addEventListener('touchstart', e => {
      touchStart = { x: e.touches[0].clientX, y: e.touches[0].clientY };
    }, { passive: true });
    this.#canvas.addEventListener('touchend', e => {
      if (!touchStart || !this.#running) return;
      const dx = e.changedTouches[0].clientX - touchStart.x;
      const dy = e.changedTouches[0].clientY - touchStart.y;
      if (Math.abs(dx) > Math.abs(dy)) {
        const dir = dx > 0 ? { x: 1, y: 0 } : { x: -1, y: 0 };
        if (dir.x !== -this.#direction.x) this.#nextDirection = dir;
      } else {
        const dir = dy > 0 ? { x: 0, y: 1 } : { x: 0, y: -1 };
        if (dir.y !== -this.#direction.y) this.#nextDirection = dir;
      }
      touchStart = null;
    }, { passive: true });
  }

  get score() { return this.#score; }
  get highScore() { return this.#highScore; }
}
