import { Component, inject, input } from '@angular/core';

import { Game } from '../../models/gaming.models';
import { GameLauncher } from '../../services/game-launcher.service';

@Component({
  selector: 'app-game-card',
  imports: [],
  templateUrl: './game-card.html',
  styleUrl: './game-card.css'
})
export class GameCard {
  readonly game = input.required<Game>();
  readonly launcher = inject(GameLauncher);

  play(): void {
    this.launcher.open(this.game());
  }
}
