import { Component, computed, effect, inject, signal } from '@angular/core';
import { Title } from '@angular/platform-browser';
import { toSignal } from '@angular/core/rxjs-interop';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { map } from 'rxjs';

import { CheatCode, CheatGame } from '../../models/gaming.models';
import { CheatSelection } from '../../services/cheat-selection.service';
import { GamingApiService } from '../../services/gaming-api.service';
import { coverBackground, hasCoverImage } from '../../utils/game-cover';

const CATEGORIES = [
  'All Cheat Codes',
  'Player Cheats',
  'Weapons Cheats',
  'Vehicle Cheats',
  'Health & Armor',
  'Wanted Level',
  'World & Environment',
  'Miscellaneous'
];

@Component({
  selector: 'app-cheat-detail',
  imports: [RouterLink],
  templateUrl: './cheat-detail.html',
  styleUrl: './cheat-detail.css'
})
export class CheatDetail {
  private readonly api = inject(GamingApiService);
  private readonly route = inject(ActivatedRoute);
  private readonly title = inject(Title);
  private readonly selection = inject(CheatSelection);

  readonly games = toSignal(this.api.getCheatGames(), { initialValue: [] as CheatGame[] });
  readonly coverBackground = coverBackground;
  readonly hasCoverImage = hasCoverImage;

  readonly selectedId = toSignal(
    this.route.paramMap.pipe(map((params) => Number(params.get('gameId')) || 0)),
    { initialValue: 0 }
  );

  readonly game = computed(() => this.games().find((item) => item.id === this.selectedId()) ?? null);

  readonly categories = CATEGORIES;
  readonly platforms = ['PC', 'Xbox', 'PlayStation', 'Switch'];
  readonly activeCategory = signal('All Cheat Codes');
  readonly activePlatform = signal('PC');
  readonly search = signal('');
  readonly copiedCode = signal('');
  readonly copiedAll = signal(false);

  readonly availablePlatforms = computed(() => {
    const game = this.game();
    const found = new Set(game ? game.cheats.map((cheat) => cheat.platform) : []);
    return this.platforms.filter((platform) => found.has(platform));
  });

  readonly selectedPlatform = computed(() => {
    const available = this.availablePlatforms();
    return available.includes(this.activePlatform()) ? this.activePlatform() : (available[0] ?? 'PC');
  });

  readonly platformCheats = computed<CheatCode[]>(() =>
    (this.game()?.cheats ?? []).filter((cheat) => cheat.platform === this.selectedPlatform())
  );

  readonly visibleCheats = computed<CheatCode[]>(() => {
    const category = this.activeCategory();
    const term = this.search().trim().toLowerCase();

    return this.platformCheats().filter((cheat) =>
      (category === 'All Cheat Codes' || this.groupFor(cheat) === category) &&
      (!term ||
        cheat.code.toLowerCase().includes(term) ||
        cheat.description.toLowerCase().includes(term) ||
        cheat.category.toLowerCase().includes(term))
    );
  });

  constructor() {
    effect(() => {
      const id = this.selectedId();
      if (id) {
        this.selection.select(id);
      }
    });

    effect(() => {
      const game = this.game();
      if (game) {
        this.title.setTitle(`${game.shortTitle} - Cheat Codes | GAMEHUB`);
      }
    });
  }

  selectCategory(category: string): void {
    this.activeCategory.set(category);
  }

  selectPlatform(platform: string): void {
    this.activePlatform.set(platform);
  }

  platformCount(game: CheatGame, platform: string): number {
    return game.cheats.filter((cheat) => cheat.platform === platform).length;
  }

  platformIcon(platform: string): string {
    switch (platform) {
      case 'Xbox': return 'bi-xbox';
      case 'PlayStation': return 'bi-playstation';
      case 'Switch': return 'bi-nintendo-switch';
      default: return 'bi-pc-display';
    }
  }

  onSearch(event: Event): void {
    this.search.set((event.target as HTMLInputElement).value);
  }

  async copy(code: string): Promise<void> {
    if (!(await this.writeToClipboard(code))) {
      return;
    }

    this.copiedAll.set(false);
    this.copiedCode.set(code);
    window.setTimeout(() => {
      if (this.copiedCode() === code) {
        this.copiedCode.set('');
      }
    }, 1600);
  }

  async copyAll(): Promise<void> {
    const cheats = this.visibleCheats();
    if (!cheats.length) {
      return;
    }

    const text = cheats.map((cheat) => `${cheat.description} - ${cheat.code}`).join('\n');
    if (!(await this.writeToClipboard(text))) {
      return;
    }

    this.copiedCode.set('');
    this.copiedAll.set(true);
    window.setTimeout(() => this.copiedAll.set(false), 1600);
  }

  private async writeToClipboard(text: string): Promise<boolean> {
    try {
      if (navigator.clipboard?.writeText) {
        await navigator.clipboard.writeText(text);
        return true;
      }
    } catch {
      // Some browsers block the async clipboard API; fall back to execCommand.
    }

    const textArea = document.createElement('textarea');
    textArea.value = text;
    textArea.setAttribute('readonly', '');
    textArea.style.position = 'fixed';
    textArea.style.top = '-1000px';
    textArea.style.opacity = '0';
    document.body.appendChild(textArea);

    try {
      textArea.select();
      textArea.setSelectionRange(0, text.length);
      return document.execCommand('copy');
    } catch {
      return false;
    } finally {
      document.body.removeChild(textArea);
    }
  }

  private groupFor(cheat: CheatCode): string {
    const text = `${cheat.category} ${cheat.description} ${cheat.code}`.toLowerCase();

    if (/wanted|police|busted/.test(text)) {
      return 'Wanted Level';
    }
    if (/health|armou?r/.test(text)) {
      return 'Health & Armor';
    }
    if (/weapon|ammo|gun|tool/.test(text)) {
      return 'Weapons Cheats';
    }
    if (/vehicle|car|tank|helicopter|jet|plane|boat|bike|fly|drive|taxi|spawn/.test(text)) {
      return 'Vehicle Cheats';
    }
    if (/world|weather|time|gravity|movement|speed|teleport|collision/.test(text)) {
      return 'World & Environment';
    }
    if (cheat.category === 'Player') {
      return 'Player Cheats';
    }
    return 'Miscellaneous';
  }
}
