import { Component, inject, output, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Router } from '@angular/router';
import {
  Subject,
  catchError,
  debounceTime,
  distinctUntilChanged,
  map,
  of,
  switchMap
} from 'rxjs';

import { CheatGameSummary } from '../../models/gaming.models';
import { CheatSelection } from '../../services/cheat-selection.service';
import { GamingApiService } from '../../services/gaming-api.service';
import { coverBackground, hasCoverImage } from '../../utils/game-cover';

interface Notification {
  id: number;
  icon: string;
  title: string;
  detail: string;
  time: string;
  tone: string;
}

@Component({
  selector: 'app-topbar',
  imports: [],
  templateUrl: './topbar.html',
  styleUrl: './topbar.css'
})
export class Topbar {
  readonly toggleSidebar = output<void>();

  private readonly router = inject(Router);
  private readonly api = inject(GamingApiService);
  private readonly selection = inject(CheatSelection);
  private readonly searchTerms = new Subject<string>();

  readonly search = signal('');
  readonly coverBackground = coverBackground;
  readonly hasCoverImage = hasCoverImage;
  readonly suggestions = signal<CheatGameSummary[]>([]);
  readonly suggestionsOpen = signal(false);
  readonly searchLoading = signal(false);
  readonly activeSuggestionIndex = signal(-1);

  readonly notificationsOpen = signal(false);
  readonly profileOpen = signal(false);

  readonly notifications: Notification[] = [
    { id: 1, icon: 'bi-trophy-fill', title: 'Tournament starting soon', detail: 'Neon Cup Qualifier · 6:00 PM', time: '12m', tone: 'violet' },
    { id: 2, icon: 'bi-people-fill', title: 'Maya sent a request', detail: 'Wants to join your squad', time: '1h', tone: 'blue' },
    { id: 3, icon: 'bi-gift-fill', title: 'Daily reward ready', detail: 'Claim 250 coins', time: '3h', tone: 'peach' }
  ];

  constructor() {
    this.searchTerms
      .pipe(
        map((term) => term.trim()),
        debounceTime(250),
        distinctUntilChanged(),
        switchMap((term) => {
          if (!term) {
            this.suggestions.set([]);
            this.activeSuggestionIndex.set(-1);
            this.searchLoading.set(false);
            return of([] as CheatGameSummary[]);
          }

          this.searchLoading.set(true);
          this.suggestionsOpen.set(true);
          return this.api.searchCheatGames(term).pipe(
            catchError(() => of([] as CheatGameSummary[]))
          );
        }),
        takeUntilDestroyed()
      )
      .subscribe((results) => {
        this.suggestions.set(results);
        this.activeSuggestionIndex.set(results.length ? 0 : -1);
        this.searchLoading.set(false);
        this.suggestionsOpen.set(true);
      });
  }

  onInput(event: Event): void {
    const value = (event.target as HTMLInputElement).value;
    this.search.set(value);
    this.suggestionsOpen.set(true);
    this.activeSuggestionIndex.set(-1);
    this.searchTerms.next(value);
  }

  onFocus(): void {
    if (this.search().trim()) {
      this.suggestionsOpen.set(true);
      this.activeSuggestionIndex.set(this.suggestions().length ? 0 : -1);
    }
  }

  onBlur(): void {
    window.setTimeout(() => this.suggestionsOpen.set(false), 150);
  }

  onKeydown(event: KeyboardEvent): void {
    const suggestions = this.suggestions();

    if (event.key === 'Escape') {
      this.suggestionsOpen.set(false);
      return;
    }

    if (event.key === 'ArrowDown' && suggestions.length) {
      event.preventDefault();
      this.suggestionsOpen.set(true);
      this.activeSuggestionIndex.update((index) => (index + 1) % suggestions.length);
      return;
    }

    if (event.key === 'ArrowUp' && suggestions.length) {
      event.preventDefault();
      this.suggestionsOpen.set(true);
      this.activeSuggestionIndex.update((index) =>
        index <= 0 ? suggestions.length - 1 : index - 1
      );
      return;
    }

    if (event.key !== 'Enter') {
      return;
    }

    const activeIndex = this.activeSuggestionIndex();
    if (this.suggestionsOpen() && activeIndex >= 0 && suggestions[activeIndex]) {
      event.preventDefault();
      this.selectSuggestion(suggestions[activeIndex]);
      return;
    }

    const value = this.search().trim();
    if (value) {
      this.suggestionsOpen.set(false);
      this.router.navigate(['/library'], { queryParams: { q: value } });
    }
  }

  highlightSuggestion(index: number): void {
    this.activeSuggestionIndex.set(index);
  }

  clearSearch(): void {
    this.search.set('');
    this.suggestions.set([]);
    this.activeSuggestionIndex.set(-1);
    this.suggestionsOpen.set(false);
    this.searchTerms.next('');
  }

  selectSuggestion(game: CheatGameSummary): void {
    this.search.set('');
    this.suggestions.set([]);
    this.activeSuggestionIndex.set(-1);
    this.suggestionsOpen.set(false);
    this.selection.select(game.id);
    this.router.navigate(['/cheats', game.id]);
  }

  toggleNotifications(): void {
    this.notificationsOpen.update((value) => !value);
    this.profileOpen.set(false);
  }

  toggleProfile(): void {
    this.profileOpen.update((value) => !value);
    this.notificationsOpen.set(false);
  }
}
