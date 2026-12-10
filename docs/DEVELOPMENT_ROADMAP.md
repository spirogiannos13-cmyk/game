# Development Roadmap

This roadmap describes the intended sequence for Last Night – Survival. Each stage should be delivered as a focused Pull Request and reviewed before merging.

## Stage 0 – Project foundation
- [x] Confirm core game direction and technical choices.
- [ ] Add project README, GDD, roadmap, and ignore rules.
- [x] Confirm Godot 4.7.2 .NET and the .NET 8 (net8.0) target framework.
- [x] Add the minimal Godot .NET project scaffold.
- [ ] Verify the project opens and builds in the agreed Visual Studio setup.

## Stage 1 – Player prototype
- [x] Add WASD movement and mouse-directed facing.
- [x] Add a smoothed camera follow.
- [x] Add player collision and a bounded test arena.
- [ ] Add animation placeholders.
- [ ] Validate the prototype locally after PR merge.

The implementation is submitted in PR #2; the checked items describe what the PR adds and remain subject to local smoke testing.

## Stage 2 – World prototype
- Tile/world rendering approach.
- First playable city block.
- Interactable objects.
- District transition and map boundaries.

## Stage 3 – Combat prototype
- Melee and firearm interfaces.
- Pistol shooting and reload.
- Damage and hit feedback.
- Initial weapon switching.

## Stage 4 – Enemies
- Walker AI.
- Detection, chase, attack, damage, and death.
- Runner and Brute variants.
- Boss encounter prototype.

## Stage 5 – Survival and inventory
- Health and stamina.
- Item definitions and pickup.
- Inventory UI and capacity rules.
- Loot containers.

## Stage 6 – Safehouse and crafting
- Safehouse scene.
- Storage.
- Basic recipes.
- Recovery and preparation loop.

## Stage 7 – City and missions
- Districts and points of interest.
- Mission objectives and progression.
- Five main mission path.
- Narrative and environmental storytelling.

## Stage 8 – Day/night and balancing
- Time-of-day presentation.
- Visibility and enemy danger tuning.
- Resource and combat balancing.

## Stage 9 – Save/load and UI completion
- Main menu, pause, and settings.
- Save/load with versioned data.
- Error handling and recovery.

## Stage 10 – Release polish
- Audio.
- Visual effects and lighting.
- Performance and usability pass.
- Windows build and smoke testing.
- Final bug fixes and release checklist.

## Pull Request rules
- Every implementation stage uses a feature branch.
- PRs target main.
- Keep PRs small, focused, and reviewable.
- Include changed files, behavior, test steps, and known limitations.
- Clearly identify any manual setup or migration steps.
- Never merge a PR or push directly to main; the repository owner handles review, merge, and local pull.
