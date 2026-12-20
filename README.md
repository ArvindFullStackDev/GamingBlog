# PlayVerse — Gaming Website

A pastel-toned modern gaming dashboard built with **Angular 21** (standalone, zoneless, Bootstrap 5 + custom CSS) on the frontend and **ASP.NET Core 10** Web API on the backend.

> **About the reference image:** this model could not read/view `Common Image/Modern gaming dashboard in pastel tones.png`, so the UI is a high-quality interpretation based on the filename and common pastel gaming-dashboard patterns (sidebar, welcome hero, stat cards, continue-playing list, weekly activity chart, featured games, leaderboard, activity feed, tournaments). If you describe the image or make the image visible to a vision-capable model, the layout can be tuned to match it exactly.

## Project structure

```
.
├── Common Image/                  # your reference image
├── backend/
│   └── GamingBlog.Api/
│       ├── Controllers/           # Dashboard, Games, Tournaments, Cheats
│       ├── Data/                  # GamingCatalog + CheatCatalog seed data
│       ├── Models/                # API DTOs (including cheat models)
│       ├── Services/              # catalog service abstraction
│       ├── Program.cs             # CORS, OpenAPI, DI, endpoints
│       └── GamingBlog.Api.csproj
├── frontend/
│   ├── src/app/
│   │   ├── pages/                 # dashboard, library, cheats, tournaments, settings
│   │   ├── shared/                # sidebar, topbar, game card
│   │   ├── models/                # TypeScript interfaces
│   │   ├── services/              # HttpClient API service
│   │   ├── app.ts / app.html / app.css
│   │   ├── app.config.ts
│   │   └── app.routes.ts
│   ├── src/styles.css             # global pastel theme
│   ├── proxy.conf.json            # /api -> localhost:5142 in development
│   └── angular.json
└── README.md
```

## Run it

### 1. Backend (terminal 1)

```powershell
cd backend
dotnet run
```

API: `http://localhost:5142` · OpenAPI JSON: `http://localhost:5142/openapi/v1.json`

### 2. Frontend (terminal 2)

```powershell
cd frontend
npm install
npm start
```

App: `http://localhost:4200` (redirects to `/dashboard`). The Angular dev server proxies `/api` calls to the backend.

## Production build

```powershell
cd frontend
npm run build          # output: frontend/dist/GamingBlog.Client
cd ..\backend
dotnet publish -c Release
```

Serve the Angular `dist` folder with any static host/nginx, or copy it into the API's `wwwroot` and add `app.UseDefaultFiles(); app.UseStaticFiles();` in `Program.cs`.

## API endpoints

| Method | Endpoint | Description |
| --- | --- | --- |
| GET | `/api/dashboard/summary` | All dashboard data in one payload |
| GET | `/api/dashboard/stats` | Stat cards |
| GET | `/api/dashboard/activity` | Activity feed |
| GET | `/api/dashboard/leaderboard` | Leaderboard |
| GET | `/api/dashboard/weekly-activity` | Weekly chart data |
| GET | `/api/games?genre=&search=` | Filtered game list |
| GET | `/api/games/genres` | Available genres |
| GET | `/api/games/{id}` | Single game |
| GET | `/api/tournaments` | Tournament list |
| GET | `/api/cheats/games` | 8 cheat-code game tiles with their codes |
| GET | `/api/cheats/games/{id}` | Full cheat list for one game (`1` = GTA San Andreas) |
| GET | `/api/cheats/popular` | Shortcut to the GTA San Andreas cheat list |

## Features

- Responsive sidebar (collapses on mobile) and sticky topbar with search, notifications and profile menus
- Welcome hero, four stat cards, continue-playing progress list, CSS weekly activity chart
- Featured game cards, leaderboard, live activity timeline and upcoming tournaments
- **Popular Cheat Code** menu item (`/cheats`) with 8 pastel game thumbnails; clicking a thumbnail opens `/cheats/{id}` with the full cheat list
- GTA San Andreas ships with 20 codes (HESOYAM, BAGUVIX, weapon sets, vehicle spawns, Definitive Edition extras) plus cheat sets for GTA V, GTA Vice City, Minecraft, The Sims 4, Skyrim, Counter-Strike 2 and Portal 2
- Cheat list supports category chips, text search and one-click copy (plus "Copy all")
- Library page with genre chips and live filtering; top-bar search deep-links to `/library?q=...`
- Tournaments page with registration toggles; settings page with preference switches
- Signals + `toSignal` for all state, so change detection works with Angular's zoneless mode

## Tech versions

- Angular 21.2, TypeScript 5.9, Bootstrap 5.3, Bootstrap Icons, Node 24
- .NET 10, ASP.NET Core Web API (controllers), Microsoft.OpenApi 2.7.5 pin
