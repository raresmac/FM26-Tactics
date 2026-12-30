![FM26 Tactics Hub interactive 3-4-3 Jacket tactical board showing In Possession player roles, team instructions grid, and Manchester City league testing records](./screenshots/fm26-tactics.webp)

# FM26 Tactics Hub

> **Master the Pitch.** A tactical database and analysis web application for Football Manager 2026, built with .NET 10 and Blazor WebAssembly.

![.NET 10](https://img.shields.io/badge/.NET-10.0-512bd4?style=for-the-badge)
![Blazor WASM](https://img.shields.io/badge/Built%20with-Blazor%20WASM-512bd4?style=for-the-badge)
![UI Glassmorphism](https://img.shields.io/badge/UI-Glassmorphism-00d2ff?style=for-the-badge)
![License MIT](https://img.shields.io/badge/License-MIT-green?style=for-the-badge)

**Live Demo:** [https://raresmac.github.io/FM26-Tactics/](https://raresmac.github.io/FM26-Tactics/)

FM26 Tactics Hub is a data-driven client-side web application designed for managers to browse, analyze, and download tactical setups. Moving beyond static forum posts, it provides an interactive tactical board that visualizes how team instructions and player roles transition between attacking and defensive phases, paired with structured league simulation results.

---

## Key Features

### Interactive Tactical Board
* **Dual-Phase Visualization:** Toggle between **In Possession** (cyan), **Out of Possession** (red), and **Both Phases** side-by-side to inspect shape changes across phases of play.
* **Dynamic Transitions:** Player markers smoothly animate via CSS transitions to their defensive or attacking coordinates when switching phases.
* **Coordinate-Aware Overlays:** Hover over any player marker to inspect their full role name and individual instructions. Overlays flip vertically and shift horizontally based on pitch coordinates to stay within the viewport.
* **Phase Filtering & Zone Highlighting:** Filter team instructions by **Overview**, **Buildup**, **Progression**, and **Final Third** in possession—or **Overview**, **Low Block**, **Mid Block**, and **High Press** out of possession—with synchronized pitch-zone highlighting.

### Testing Records & Analytics
* **League Table Metrics:** Displays full simulation records including Played (`Pld`), Won (`Won`), Drawn (`Drn`), Lost (`Lst`), Goals For (`For`), Expected Goals (`xG`), Goals Against (`Ag`), Expected Goals Against (`xGA`), Points (`Pts`), and Expected Points (`XPTS`).
* **Computed Benchmarking:** Automatically computes Goal Difference (`GD`) and Expected Goal Difference (`xGD`) directly on the `LeagueTableEntry` model.
* **Multi-Team Tabs & Highlighting:** Supports tabbed results across multiple test teams and highlights the tested team row in burnt orange for immediate visual context.

### Architecture & Engineering
* **Service-Oriented Design:** Centralized `TacticService` and `RoleService` supply typed models (`Tactic`, `PlayerRole`, `LeagueTableEntry`, `Formation`) to reusable Razor page templates.
* **Pure C#/Blazor Interactivity:** State management, phase switching, instruction filtering, and the sticky anchor timeline sidebar are built in C# and Razor with no custom JavaScript files.
* **Consistent Layout & Downloads:** Uses unified 660px tactical and instruction panels, a 3-column instruction grid, and direct `.fmf` tactic file downloads.
* **Automated Deployment:** Includes a GitHub Actions workflow that compiles and publishes the app to GitHub Pages on every push to `main`.

---

## Tech Stack

* **Framework:** [.NET 10 / Blazor WebAssembly](https://dotnet.microsoft.com/apps/aspnet/web-apps/blazor) (`net10.0`)
* **Language:** C# (nullable reference types and implicit usings enabled)
* **UI & Styling:** CSS3 Custom Properties, Glassmorphism, Bootstrap 5, Google Fonts (`Inter`)
* **Data Layer:** In-memory C# service layer (`TacticService`, `RoleService`) designed for easy migration to JSON or a database backend
* **CI/CD & Hosting:** GitHub Actions and GitHub Pages

---

## Project Structure

```text
FM26-Tactics/
├── .github/
│   └── workflows/
│       └── deploy.yml              # .NET 10 publish & GitHub Pages deployment pipeline
├── Layout/
│   ├── MainLayout.razor            # Top navbar, footer, and page shell
│   └── NavMenu.razor               # Sidebar navigation component
├── Models/
│   ├── Formation.cs                # Formation metadata and routing slug model
│   └── Tactic.cs                   # Tactic, PlayerRole, and LeagueTableEntry schemas
├── Pages/
│   ├── Home.razor                  # Landing page grouped by formation category
│   ├── FormationDetail.razor       # Tactic listing cards for a selected formation
│   ├── TacticView.razor            # Interactive tactical board, instructions, results, and download view
│   └── NotFound.razor              # Fallback route for unknown URLs
├── Services/
│   ├── RoleService.cs              # In/out-of-possession role abbreviation lookup
│   └── TacticService.cs            # Centralized in-memory tactic repository
├── screenshots/
│   └── fm26-tactics.webp           # README application preview image
├── wwwroot/
│   ├── css/
│   │   └── app.css                 # Global styles, custom properties, and loading indicator
│   ├── images/                     # Tactic card previews (images/{formation}/{slug}.webp)
│   ├── tactics/                    # Downloadable .fmf files (tactics/{formation}/{slug}.fmf)
│   └── index.html                  # Blazor WASM host page
├── App.razor                       # Client-side router configuration
├── Program.cs                      # DI registration and WASM host startup
├── FM26-Tactics.csproj             # Project configuration (net10.0)
└── FM26-Tactics.slnx               # Visual Studio solution file
```

---

## Local Development

### Prerequisites
* [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) (`net10.0`)

### Getting Started

```bash
git clone https://github.com/raresmac/FM26-Tactics.git
cd FM26-Tactics
dotnet restore
dotnet run
```

By default, the local development server runs on `http://localhost:5275` (and `https://localhost:7296` with the `https` profile configured in `Properties/launchSettings.json`).

### Build

```bash
dotnet build
```

---

## License

This project is licensed under the MIT License. See the [LICENSE](./LICENSE) file for details.

---

## Disclaimer

FM26 Tactics Hub is an unofficial, fan-made companion tool for Football Manager. It is not affiliated with, endorsed by, or associated with Sports Interactive or SEGA.
