import { Injectable, signal } from '@angular/core';

@Injectable({ providedIn: 'root' })
export class CheatSelection {
  readonly selectedGameId = signal(1);

  select(gameId: number): void {
    this.selectedGameId.set(gameId);
  }
}
