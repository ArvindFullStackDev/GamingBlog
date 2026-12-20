import { Component, signal } from '@angular/core';

type Preference = 'notifications' | 'sounds' | 'status' | 'ranked';

@Component({
  selector: 'app-settings',
  imports: [],
  templateUrl: './settings.html',
  styleUrl: './settings.css'
})
export class Settings {
  readonly notifications = signal(true);
  readonly sounds = signal(true);
  readonly status = signal(true);
  readonly ranked = signal(false);

  readonly preferences: { key: Preference; title: string; detail: string; value: () => boolean }[] = [
    { key: 'notifications', title: 'Push notifications', detail: 'Tournament alerts and friend requests', value: this.notifications },
    { key: 'sounds', title: 'Game sounds', detail: 'Play interface sounds and effects', value: this.sounds },
    { key: 'status', title: 'Show online status', detail: 'Let friends see when you are playing', value: this.status },
    { key: 'ranked', title: 'Ranked matchmaking', detail: 'Auto-join competitive lobbies', value: this.ranked }
  ];

  toggle(key: Preference): void {
    switch (key) {
      case 'notifications': this.notifications.update((v) => !v); break;
      case 'sounds': this.sounds.update((v) => !v); break;
      case 'status': this.status.update((v) => !v); break;
      case 'ranked': this.ranked.update((v) => !v); break;
    }
  }
}
