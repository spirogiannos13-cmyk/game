# Last Night – Survival

A single-player 2D HD top-down zombie survival game for Windows PC.

## Confirmed technical setup

- **Engine:** Godot 4.7.2 .NET
- **C# target framework:** .NET 8 (net8.0)
- **IDE:** Visual Studio Code with C# tooling
- **Reference resolution:** 1920 × 1080 (with scalable UI)
- **Controls:** WASD movement + mouse aiming
- **Camera:** 2D top-down
- **Target platform:** Windows PC

## Project documentation

- [Game Design Document](docs/GAME_DESIGN_DOCUMENT.md)
- [Development Roadmap](docs/DEVELOPMENT_ROADMAP.md)

## Project status

**First city-block prototype with a cyberpunk-inspired visual pass.** The current build includes the tested top-down player controller, mouse-directed facing, smoothed camera, collision, a bounded urban street block, building collision, sidewalks, road markings, a restrained neon-noir street palette, detailed rooftop silhouettes, skylights, HVAC equipment, signage, road wear, crosswalks, and explicit building blocker polygons.

## Development workflow

All proposed code and documentation changes are delivered through feature branches and Pull Requests targeting main. The repository owner reviews and merges PRs, then pulls the merged changes into the local development environment.

Do not commit directly to main.

## Getting started

1. Install the **Godot 4.7.2 .NET** build.
2. Install the .NET 8 SDK or newer. This project targets net8.0.
3. Open this repository's project.godot file with Godot.
4. Allow Godot to import the project and generate its C# solution files.
5. Build the project in Godot or run `dotnet build` from the repository root.

The main playable scene is `Scenes/Main.tscn`. The first city-block layout is defined in `Scenes/CityBlock.tscn`.
