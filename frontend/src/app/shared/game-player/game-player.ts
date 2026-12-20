import { Component, OnDestroy, computed, effect, inject, signal } from '@angular/core';

import { GameLauncher } from '../../services/game-launcher.service';

interface Target {
  x: number;
  y: number;
}

interface GameTheme {
  key: string;
  label: string;
  objective: string;
  targetIcon: string;
  arenaLabel: string;
}

const THEMES: Record<string, GameTheme> = {
  Racing: {
    key: 'racing', label: 'Neon Sprint', targetIcon: '🏁', arenaLabel: 'RACE TRACK',
    objective: 'Tap the checkpoints as you speed down the track.'
  },
  Adventure: {
    key: 'adventure', label: 'Star Hunt', targetIcon: '⭐', arenaLabel: 'STAR MAP',
    objective: 'Collect stars to keep your adventure moving.'
  },
  RPG: {
    key: 'rpg', label: 'Blade Practice', targetIcon: '🗡️', arenaLabel: 'TRAINING ARENA',
    objective: 'Strike the glowing runes before they fade.'
  },
  Indie: {
    key: 'indie', label: 'Pixel Pop', targetIcon: '👾', arenaLabel: 'PIXEL WORLD',
    objective: 'Pop the pixel sprites and chase a high score.'
  },
  Action: {
    key: 'action', label: 'Impact Rush', targetIcon: '💥', arenaLabel: 'IMPACT ZONE',
    objective: 'Hit the energy bursts as fast as you can.'
  },
  Puzzle: {
    key: 'puzzle', label: 'Grove Match', targetIcon: '🧩', arenaLabel: 'PUZZLE BOARD',
    objective: 'Pick the highlighted rune tile on the board.'
  },
  Shooter: {
    key: 'shooter', label: 'Target Practice', targetIcon: '🎯', arenaLabel: 'SHOOTING RANGE',
    objective: 'Lock on and hit the moving targets.'
  },
  Sports: {
    key: 'sports', label: 'Slam Challenge', targetIcon: '🏀', arenaLabel: 'THE COURT',
    objective: 'Tap the hoop to rack up points.'
  }
};

const DEFAULT_THEME: GameTheme = {
  key: 'default', label: 'Quick Play', targetIcon: '✦', arenaLabel: 'PLAY ARENA',
  objective: 'Tap the glowing targets before time runs out.'
};

@Component({
  selector: 'app-game-player',
  imports: [],
  templateUrl: './game-player.html',
  styleUrl: './game-player.css'
})
export class GamePlayer implements OnDestroy {
  readonly launcher = inject(GameLauncher);

  readonly theme = computed<GameTheme>(() => {
    const game = this.launcher.activeGame();
    return (game && THEMES[game.genre]) || DEFAULT_THEME;
  });

  readonly score = signal(0);
  readonly timeLeft = signal(30);
  readonly phase = signal<'ready' | 'playing' | 'finished'>('ready');
  readonly target = signal<Target>({ x: 50, y: 50 });

  private timer?: number;

  constructor() {
    effect(() => {
      if (this.launcher.activeGame()) {
        this.reset();
      }
    });
  }

  start(): void {
    this.reset();
    this.phase.set('playing');
    this.spawnTarget();
    this.timer = window.setInterval(() => this.tick(), 1000);
  }

  hit(): void {
    if (this.phase() !== 'playing') {
      return;
    }

    this.score.update((value) => value + 1);
    this.spawnTarget();
  }

  close(): void {
    this.stopTimer();
    this.launcher.close();
  }

  ngOnDestroy(): void {
    this.stopTimer();
  }

  private tick(): void {
    const remaining = this.timeLeft() - 1;
    this.timeLeft.set(remaining);

    if (remaining <= 0) {
      this.finish();
      return;
    }

    this.spawnTarget();
  }

  private finish(): void {
    this.stopTimer();
    this.phase.set('finished');
  }

  private reset(): void {
    this.stopTimer();
    this.score.set(0);
    this.timeLeft.set(30);
    this.phase.set('ready');
    this.target.set({ x: 50, y: 50 });
  }

  private spawnTarget(): void {
    const mode = this.theme().key;
    let x = 10 + Math.random() * 78;
    let y = 12 + Math.random() * 72;

    if (mode === 'racing') {
      y = 38 + Math.random() * 24;
      x = 12 + Math.random() * 74;
    } else if (mode === 'sports') {
      y = 18 + Math.random() * 26;
    } else if (mode === 'puzzle') {
      x = 18 + Math.round(Math.random() * 6) * 11;
      y = 18 + Math.round(Math.random() * 5) * 14;
    } else if (mode === 'shooter') {
      y = 16 + Math.random() * 64;
    }

    this.target.set({ x, y });
  }

  private stopTimer(): void {
    if (this.timer !== undefined) {
      window.clearInterval(this.timer);
      this.timer = undefined;
    }
  }
}
