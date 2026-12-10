# Development Roadmap

This roadmap describes the intended sequence for Last Night – Survival. Each stage should be delivered as a focused Pull Request and reviewed before merging.

## Stage 0 – Project foundation
- [x] Confirm core game direction and technical choices.
- [x] Add project README, GDD, roadmap, and ignore rules.
- [x] Confirm Godot 4.7.2 .NET and the .NET 8 (net8.0) target framework.
- [x] Add the minimal Godot .NET project scaffold.
- [x] Verify the project opens and builds in the local Godot 4.7.2 .NET setup.

## Stage 1 – Player prototype
- [x] Add WASD movement and mouse-directed facing.
- [x] Add a smoothed camera follow.
- [x] Add player collision and a bounded test arena.
- [x] Validate movement, aiming, and camera follow locally.
- [x] Improve the placeholder survivor silhouette for top-down readability.

## Stage 2 – World prototype
- [x] Add a first bounded urban street-block scene.
- [x] Add road, sidewalks, curbs, and basic road markings.
- [x] Add simple building footprints and collision.
- [x] Add a small number of abandoned-city props with collision.
- [x] Set explicit top-down collision layers and floating movement mode.
- [x] Add cyberpunk-inspired street barricades and industrial props.
- [x] Configure dedicated convex building collision polygons and matching player/world collision layers.
- [x] Add differentiated rooftop silhouettes, skylights, HVAC equipment, signage, worn road markings, and street surface detail.
- [ ] Add interactable objects.
- [ ] Add district transition and map boundaries.

The first city-block implementation was merged in PR #3. This follow-up adds explicit collision configuration, more detailed original neon-noir/cyberpunk-inspired street obstacles, and visual accents. The art pass remains native Godot geometry; it is a more detailed greybox and not final painted art or dynamic lighting.

## Stage 3 – Combat prototype
- [x] Add a first pistol firing prototype using mouse aim and raycast hit detection.
- [x] Add magazine ammunition, reserve ammunition, and R-key reload.
- [x] Add a temporary shot tracer and a damageable test target with health feedback.
- [ ] Validate pistol firing, collision blocking, reload, and target damage in Godot.
- [x] Define a data-driven weapon definition resource with archetypes, rarity tiers, combat stats, and model silhouettes.
- [x] Add an initial catalogue of distinct pistol, SMG, and shotgun weapon identities.
- [x] Integrate weapon definitions with player firing, weapon switching, per-weapon ammunition, and combat HUD.
- [ ] Add archetype-specific projectile behavior, including shotgun pellets and advanced automatic-fire tuning.
- [ ] Add weapon pickups, loot rarity weights, and permanent inventory ownership.

The first combat implementation is a greybox prototype. Current damage, fire-rate, magazine, reserve-ammo, and reload values are temporary tuning defaults, not final balance. The test target is not an implemented zombie enemy.

## Stage 4 – Enemies
- [x] Add a first Walker enemy scene and C# controller.
- [x] Add player detection, direct pursuit, close-range attacks, and attack cooldown.
- [x] Add Walker health, pistol damage handling, hit flash, and defeat state.
- [x] Add a temporary player health HUD and damage/downed state.
- [ ] Validate pursuit, attack range/cooldown, player health, and Walker defeat in Godot.
- [x] Add grid-based pathfinding around static world obstacles for the Walker.
- [x] Add a controlled Walker spawner with initial enemies, timed reinforcements, spawn-distance checks, and an alive-enemy cap.
- [ ] Improve navigation around other moving enemies.
- [ ] Add animation and audio feedback.
- [x] Add a distinct Runner enemy variant with faster movement, lower health, and a separate visual silhouette.\n- [ ] Integrate Runner spawning into the dynamic spawner and tune enemy composition.\n- [ ] Add Brute variant.
- [ ] Add boss encounter prototype.

The first Walker is a greybox enemy. Its stats and the player's 100 HP are temporary test values. It now builds a coarse A* navigation grid from static world collision and refreshes its route as the player moves. Moving-enemy avoidance, dynamic obstacle updates, and final navigation tuning remain future work.

## Stage 5 – Survival and inventory
- [x] Add a first stamina prototype with sprinting and recovery.
- [x] Add an exhaustion state with reduced movement speed and a recovery threshold before sprinting is available again.
- [x] Add XP rewards for defeating Walkers, level progression, and an XP HUD readout.
- [x] Add a paused level-up screen with three random upgrade choices and immediate player-stat effects.
- [x] Add shield as a player stat that absorbs incoming damage before health and can be increased through level-up upgrades.
- Health and stamina (full survival balancing and integration).
- [x] Add data-driven item definitions and interactable pickups for medical supplies and scrap.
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
