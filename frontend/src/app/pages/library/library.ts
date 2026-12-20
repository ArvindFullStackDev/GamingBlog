import { Component, computed, inject, signal } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { ActivatedRoute } from '@angular/router';

import { GameCard } from '../../shared/game-card/game-card';
import { GamingApiService } from '../../services/gaming-api.service';

@Component({
  selector: 'app-library',
  imports: [GameCard],
  templateUrl: './library.html',
  styleUrl: './library.css'
})
export class Library {
  private readonly api = inject(GamingApiService);
  private readonly route = inject(ActivatedRoute);

  readonly games = toSignal(this.api.getGames(), { initialValue: [] });
  readonly genres = toSignal(this.api.getGenres(), { initialValue: [] });

  readonly selectedGenre = signal('All');
  readonly search = signal(this.route.snapshot.queryParamMap.get('q') ?? '');

  readonly visibleGames = computed(() => {
    const term = this.search().trim().toLowerCase();
    const genre = this.selectedGenre();
    return this.games().filter((game) => {
      const matchesGenre = genre === 'All' || game.genre === genre;
      const matchesTerm =
        !term ||
        game.title.toLowerCase().includes(term) ||
        game.developer.toLowerCase().includes(term) ||
        game.genre.toLowerCase().includes(term);
      return matchesGenre && matchesTerm;
    });
  });

  selectGenre(genre: string): void {
    this.selectedGenre.set(genre);
  }

  onSearch(event: Event): void {
    this.search.set((event.target as HTMLInputElement).value);
  }
}
