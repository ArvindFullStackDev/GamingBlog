import { Component, inject, signal } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';

import { GamingApiService } from '../../services/gaming-api.service';

@Component({
  selector: 'app-tournaments',
  imports: [],
  templateUrl: './tournaments.html',
  styleUrl: './tournaments.css'
})
export class Tournaments {
  private readonly api = inject(GamingApiService);

  readonly tournaments = toSignal(this.api.getTournaments(), { initialValue: [] });
  readonly registered = signal<ReadonlySet<number>>(new Set<number>());

  toggle(id: number): void {
    this.registered.update((current) => {
      const next = new Set(current);
      if (next.has(id)) {
        next.delete(id);
      } else {
        next.add(id);
      }
      return next;
    });
  }
}
