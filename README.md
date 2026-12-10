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

**Player controller prototype submitted for review.** The current implementation includes a minimal Godot .NET project, a top-down player controller, mouse-directed facing, a smoothed camera, collision, and a simple test arena. Local validation in the repository clone is pending PR review and merge.

## Development workflow

All proposed code and documentation changes are delivered through feature branches and Pull Requests targeting main. The repository owner reviews and merges PRs, then pulls the merged changes into the local development environment.

Do not commit directly to main.

## Getting started

1. Install the **Godot 4.7.2 .NET** build.
2. Install the .NET 8 SDK or newer. This project targets net8.0.
3. Open this repository's project.godot file with Godot.
4. Allow Godot to import the project and generate its C# solution files.
5. Run dotnet build from the repository root to verify the C# project.

The first playable test scene is Scenes/Main.tscn.
