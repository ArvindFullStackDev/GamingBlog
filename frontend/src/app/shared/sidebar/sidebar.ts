import { Component, input, output } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';

interface NavItem {
  label: string;
  route: string;
  icon: string;
  badge?: string;
}

@Component({
  selector: 'app-sidebar',
  imports: [RouterLink, RouterLinkActive],
  templateUrl: './sidebar.html',
  styleUrl: './sidebar.css'
})
export class Sidebar {
  readonly open = input(false);
  readonly close = output<void>();

  readonly navItems: NavItem[] = [
    { label: 'Dashboard', route: '/dashboard', icon: 'bi-grid-1x2-fill' },
    { label: 'Game Library', route: '/library', icon: 'bi-collection-play-fill' },
    { label: 'Tournaments', route: '/tournaments', icon: 'bi-trophy-fill', badge: '3' },
    { label: 'Popular Cheat Code', route: '/cheats', icon: 'bi-lightning-charge-fill', badge: '8' },
    { label: 'Settings', route: '/settings', icon: 'bi-gear-fill' }
  ];
}
