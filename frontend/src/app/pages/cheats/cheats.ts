import { Component, computed, inject } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { RouterLink } from '@angular/router';

import { CheatGame } from '../../models/gaming.models';
import { CheatSelection } from '../../services/cheat-selection.service';
import { GamingApiService } from '../../services/gaming-api.service';
import { coverBackground, hasCoverImage } from '../../utils/game-cover';

@Component({
  selector: 'app-cheats',
  imports: [RouterLink],
  templateUrl: './cheats.html',
  styleUrl: './cheats.css'
})
export class Cheats {
  private readonly api = inject(GamingApiService);

  readonly selection = inject(CheatSelection);

  readonly games = toSignal(this.api.getCheatGames(), { initialValue: [] as CheatGame[] });
  readonly coverBackground = coverBackground;
  readonly hasCoverImage = hasCoverImage;

  readonly featured = computed<CheatGame | null>(
    () =>
      this.games().find((game) => game.id === this.selection.selectedGameId()) ??
      this.games()[0] ??
      null
  );

  selectFeatured(gameId: number): void {
    this.selection.select(gameId);
  }
}
