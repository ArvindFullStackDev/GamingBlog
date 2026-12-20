import { Routes } from '@angular/router';

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'dashboard' },
  {
    path: 'dashboard',
    title: 'Dashboard · GAMEHUB',
    loadComponent: () => import('./pages/dashboard/dashboard').then((m) => m.Dashboard)
  },
  {
    path: 'library',
    title: 'Game Library · GameHub',
    loadComponent: () => import('./pages/library/library').then((m) => m.Library)
  },
  {
    path: 'tournaments',
    title: 'Tournaments · GameHub',
    loadComponent: () => import('./pages/tournaments/tournaments').then((m) => m.Tournaments)
  },
  {
    path: 'cheats',
    title: 'Popular Cheat Codes · GameHub',
    loadComponent: () => import('./pages/cheats/cheats').then((m) => m.Cheats)
  },
  {
    path: 'cheats/:gameId',
    title: 'Game Cheat Codes · GAMEHUB',
    loadComponent: () => import('./pages/cheats/cheat-detail').then((m) => m.CheatDetail)
  },
  {
    path: 'settings',
    title: 'Settings · GameHub',
    loadComponent: () => import('./pages/settings/settings').then((m) => m.Settings)
  },
  { path: '**', redirectTo: 'dashboard' }
];
