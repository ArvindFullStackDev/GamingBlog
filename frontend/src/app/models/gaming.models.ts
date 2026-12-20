export interface Game {
  id: number;
  title: string;
  genre: string;
  developer: string;
  coverGradient: string;
  icon: string;
  rating: number;
  hoursPlayed: number;
  progress: number;
  status: string;
  accent: string;
  isFeatured: boolean;
}

export interface Stat {
  id: string;
  label: string;
  value: string;
  change: string;
  icon: string;
  tone: string;
  hint: string;
}

export interface ActivityItem {
  id: number;
  user: string;
  initials: string;
  action: string;
  game: string;
  time: string;
  tone: string;
}

export interface LeaderboardEntry {
  rank: number;
  player: string;
  initials: string;
  points: number;
  tone: string;
  trend: string;
}

export interface Tournament {
  id: number;
  name: string;
  game: string;
  date: string;
  prize: string;
  participants: number;
  tone: string;
}

export interface WeeklyActivity {
  day: string;
  hours: number;
}

export interface DashboardSummary {
  stats: Stat[];
  continuePlaying: Game[];
  featuredGames: Game[];
  activities: ActivityItem[];
  leaderboard: LeaderboardEntry[];
  tournaments: Tournament[];
  weeklyActivity: WeeklyActivity[];
}

export interface CheatCode {
  id: number;
  category: string;
  code: string;
  description: string;
  platform: string;
}

export interface CheatGameSummary {
  id: number;
  title: string;
  shortTitle: string;
  genre: string;
  icon: string;
  coverGradient: string;
  accent: string;
  platform: string;
  cheatCount: number;
}

export interface CheatGame extends CheatGameSummary {
  cheats: CheatCode[];
}
