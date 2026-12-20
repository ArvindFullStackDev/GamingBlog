import { Injectable, signal } from '@angular/core';

import { Game } from '../models/gaming.models';

@Injectable({ providedIn: 'root' })
export class GameLauncher {
  readonly activeGame = signal<Game | null>(null);

  open(game: Game): void {
    this.activeGame.set(game);
  }

  close(): void {
    this.activeGame.set(null);
  }
}
