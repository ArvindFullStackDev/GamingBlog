import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

import {
  ActivityItem,
  CheatGame,
  CheatGameSummary,
  DashboardSummary,
  Game,
  LeaderboardEntry,
  Stat,
  Tournament,
  WeeklyActivity
} from '../models/gaming.models';

@Injectable({ providedIn: 'root' })
export class GamingApiService {
  private readonly http = inject(HttpClient);
  private readonly base = '/api';

  getDashboard(): Observable<DashboardSummary> {
    return this.http.get<DashboardSummary>(`${this.base}/dashboard/summary`);
  }

  getStats(): Observable<Stat[]> {
    return this.http.get<Stat[]>(`${this.base}/dashboard/stats`);
  }

  getActivities(): Observable<ActivityItem[]> {
    return this.http.get<ActivityItem[]>(`${this.base}/dashboard/activity`);
  }

  getLeaderboard(): Observable<LeaderboardEntry[]> {
    return this.http.get<LeaderboardEntry[]>(`${this.base}/dashboard/leaderboard`);
  }

  getWeeklyActivity(): Observable<WeeklyActivity[]> {
    return this.http.get<WeeklyActivity[]>(`${this.base}/dashboard/weekly-activity`);
  }

  getGames(genre = 'All', search = ''): Observable<Game[]> {
    let params = new HttpParams().set('genre', genre);
    if (search.trim()) {
      params = params.set('search', search.trim());
    }
    return this.http.get<Game[]>(`${this.base}/games`, { params });
  }

  getGenres(): Observable<string[]> {
    return this.http.get<string[]>(`${this.base}/games/genres`);
  }

  getGame(id: number): Observable<Game> {
    return this.http.get<Game>(`${this.base}/games/${id}`);
  }

  getTournaments(): Observable<Tournament[]> {
    return this.http.get<Tournament[]>(`${this.base}/tournaments`);
  }

  getCheatGames(): Observable<CheatGame[]> {
    return this.http.get<CheatGame[]>(`${this.base}/cheats/games`);
  }

  getCheatGame(id: number): Observable<CheatGame> {
    return this.http.get<CheatGame>(`${this.base}/cheats/games/${id}`);
  }

  searchCheatGames(query: string, limit = 6): Observable<CheatGameSummary[]> {
    const params = new HttpParams().set('q', query).set('limit', limit);
    return this.http.get<CheatGameSummary[]>(`${this.base}/cheats/search`, { params });
  }

  getPopularCheats(): Observable<CheatGame> {
    return this.http.get<CheatGame>(`${this.base}/cheats/popular`);
  }
}
