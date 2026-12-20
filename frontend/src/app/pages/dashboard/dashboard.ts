import { Component, computed, inject } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { RouterLink } from '@angular/router';

import { Game } from '../../models/gaming.models';
import { GameCard } from '../../shared/game-card/game-card';
import { GameLauncher } from '../../services/game-launcher.service';
import { GamingApiService } from '../../services/gaming-api.service';

@Component({
  selector: 'app-dashboard',
  imports: [RouterLink, GameCard],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.css'
})
export class Dashboard {
  private readonly api = inject(GamingApiService);
  readonly launcher = inject(GameLauncher);

  readonly data = toSignal(this.api.getDashboard());

  readonly chartMax = computed(() => {
    const hours = this.data()?.weeklyActivity.map((day) => day.hours) ?? [];
    return Math.max(...hours, 1);
  });

  resume(game: Game): void {
    this.launcher.open(game);
  }
}
