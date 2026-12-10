# Last Night – Survival
## Game Design Document (GDD)

**Document version:** 1.0  
**Status:** Initial design baseline  
**Target platform:** Windows PC  
**Genre:** Zombie survival / action / exploration  
**Mode:** Single-player

---

## 1. Product vision

Last Night – Survival is a compact but complete single-player 2D survival game set in a city devastated by a zombie outbreak. The player explores interconnected urban districts, scavenges supplies, fights infected enemies, and returns to a safehouse to recover and prepare for the next expedition.

The intended experience combines tense exploration, readable real-time combat, limited resources, gradual progression, and an atmospheric post-apocalyptic setting.

The project prioritizes a polished, achievable first release over a large feature list. Features described as proposed below are targets for the initial release, not claims that they already exist.

## 2. Confirmed design decisions

| Area | Confirmed decision |
|---|---|
| Game mode | Single-player |
| Visual dimension | 2D |
| Visual direction | HD 2D |
| Camera | Top-down |
| Combat | Real-time with free aiming |
| World | Small open city divided into districts |
| Engine | Godot 4 .NET |
| Programming language | C# |
| IDE | Visual Studio Code with C# tooling |
| Reference resolution | 1920 × 1080 |
| Primary controls | WASD + mouse |
| Initial target platform | Windows PC |

The 1920 × 1080 value is the reference presentation resolution, not a requirement that the game only run at that resolution. UI and camera presentation should be designed to scale to other common desktop resolutions.

## 3. Design pillars

### 3.1 Survival with meaningful choices
Health, stamina, ammunition, healing items, and carrying capacity should make expeditions require preparation. Resource scarcity should create decisions without making progress feel arbitrary.

### 3.2 Exploration with risk and reward
Each district should have a distinct identity, useful loot locations, environmental storytelling, and areas with different levels of danger.

### 3.3 Responsive combat
Free aiming with the mouse should feel accurate and immediate. Enemies must communicate their intent clearly and attacks must be fair and readable.

### 3.4 Tangible progression
New equipment, improved supplies, safehouse upgrades, and mission progress should make the survivor feel increasingly capable while preserving tension.

### 3.5 Strong atmosphere
Lighting, environmental audio, restrained music, weather where feasible, and careful visual composition should make the city feel abandoned and dangerous.

## 4. Core gameplay loop

1. Prepare at the safehouse.
2. Choose an available district or mission objective.
3. Explore buildings and streets.
4. Search containers and locations for supplies.
5. Avoid or fight infected enemies.
6. Decide when to leave based on health, inventory, and ammunition.
7. Return to the safehouse.
8. Store resources, craft supplies, and prepare for the next expedition.

The loop should be understandable early and gain depth through new locations, enemy types, recipes, and mission objectives.

## 5. World and districts

The game takes place in a small open city divided into connected districts. The intended scope is a compact map with recognizable landmarks rather than a sprawling open world.

### Proposed initial districts

1. **Residential District** – Homes and apartment buildings; introductory scavenging and lower-threat encounters.
2. **Commercial District** – Shops and a supermarket; general supplies and more frequent infected.
3. **Industrial District** – Warehouses and workshops; crafting materials and tougher encounters.
4. **Hospital District** – Medical supplies and high-risk interiors.
5. **Military Checkpoint** – Rare equipment, story clues, and a late-game challenge.

These district names and contents are proposals and may be adjusted during level design. Access restrictions, keys, and mission gates should be used sparingly and clearly communicated.

## 6. Player

### Movement
- Eight-directional movement using WASD.
- Responsive acceleration and deceleration.
- Collision against world geometry.
- Mouse-directed facing/aiming.
- Optional sprint, subject to stamina.

### Survival attributes
- Health: reduced by enemy attacks and environmental hazards if such hazards are added.
- Stamina: consumed by sprinting and potentially other strenuous actions.
- Healing: restored through usable medical items.
- Death: triggers a clear game-over and restart/load flow.

Exact numeric values, regeneration rates, and difficulty tuning are implementation decisions to be tested in a playable prototype.

## 7. Camera and controls

### Camera
- Top-down 2D camera.
- Camera follows the player smoothly.
- Camera bounds prevent viewing outside the playable world.
- Zoom behavior and screen shake should be configurable or restrained.

### Initial keyboard and mouse mapping

| Input | Action |
|---|---|
| W / A / S / D | Move |
| Mouse movement | Aim |
| Left mouse button | Primary attack / fire |
| R | Reload (for applicable firearms) |
| E | Interact / loot |
| Tab or I | Inventory |
| Shift | Sprint (if enabled) |
| Esc | Pause |

Bindings should be remappable in a later settings pass. The final attack/interact mapping may be adjusted after playtesting.

## 8. Combat and weapons

Combat is real-time with free mouse aiming.

### Proposed initial weapon set
- **Knife:** reusable close-range melee option.
- **Pistol:** basic ranged weapon with limited ammunition.
- **Shotgun:** powerful short-range firearm with a slower reload.

### Combat requirements
- Mouse aiming and clear facing direction.
- Attack cooldowns and hit detection.
- Ammunition and reload handling for firearms.
- Weapon switching.
- Enemy damage feedback and death states.
- Appropriate visual and audio feedback.
- Clear feedback when an attack misses, hits, or cannot be performed.

### First playable prototype (implementation status)
The current combat branch adds a mouse-fired pistol using a raycast, a temporary tracer, a 12-round magazine, 48 reserve rounds, an R-key reload, and a damageable test target with health feedback. The current prototype values (25 damage per shot, 0.28-second shot interval, and 1.25-second reload) are test defaults only, not approved final balance. The target is a temporary stand-in for future infected enemies.

Melee, weapon switching, enemy AI, final combat effects, and audio are not implemented yet. Local Godot build and runtime testing are still required before this prototype can be considered validated.

Weapon statistics and balance remain open until the combat prototype has been playtested.

## 9. Infected enemies

### Proposed initial enemy archetypes

**Walker**
- Slow pursuit.
- Basic close-range attack.
- Baseline enemy for learning combat.

**Runner**
- Faster pursuit.
- Applies pressure and punishes poor positioning.
- Lower durability than a heavy enemy is a possible balancing direction.

**Brute**
- Slow, durable, high-damage enemy.
- Requires positioning and resource management.

**Boss infected**
- One special encounter planned for the initial release.
- Distinct attack patterns and readable warning cues.
- Rewards completion of a major progression objective.

### AI states
A first implementation may use a small state machine:
- Idle / patrol
- Detect player
- Chase
- Attack
- Recover / return
- Take damage
- Die

Detection ranges, line-of-sight rules, navigation, and group behavior will be tuned during implementation.

### First Walker enemy prototype (implementation status)
The current enemy prototype adds one Walker to the main test scene. It detects the player within a configurable radius, pursues using direct movement, attacks when close enough, receives pistol damage, displays remaining health, and is removed after defeat. The player now has a temporary 100 HP health display and can be downed by attacks. Walker speed, detection/attack ranges, damage, health, and cooldown are test defaults only. This is a first greybox AI pass; navigation around complex obstacles, animation, audio, spawning, and final balancing are not implemented.

## 10. Loot and inventory

### Proposed loot categories
- Food and water.
- Medical supplies.
- Ammunition.
- Weapon-related items.
- Crafting materials.
- Keys and mission items.

### Inventory goals
- Clear item grid or slot-based presentation.
- Visible carrying capacity.
- Item pickup, use, and storage.
- Stackable items where appropriate.
- Equipment slots for currently equipped weapon(s).

The exact inventory layout and item weight/slot rules remain open pending UI prototyping.

## 11. Safehouse

The safehouse is the player's central preparation and recovery point.

### Proposed initial features
- Store and retrieve items.
- Recover through an appropriate rest/healing mechanic.
- Craft basic supplies.
- Review mission progress.
- Prepare equipment before expeditions.
- Unlock a small number of useful upgrades.

Safehouse upgrades should have clear costs and benefits. A large base-building system is out of scope for the first release.

## 12. Crafting

Crafting is intentionally limited in the initial release.

Proposed recipes:
- Bandages or basic healing supplies.
- A simple melee/utility item.
- One or more basic ammunition-related recipes, if ammunition crafting fits the balance.

Each recipe requires defined materials and communicates the missing ingredients. Crafting should complement scavenging rather than make exploration unnecessary.

## 13. Day and night

A day/night presentation system is planned.

- Day: improved visibility and a comparatively safer exploration window.
- Night: reduced visibility and increased danger or enemy pressure.

The exact relationship between time, enemy spawn rates, and mission progression is an open balancing decision. The system should not force the player into an unfair timer unless that becomes an explicit design choice.

## 14. Missions and narrative

Five main missions are proposed for the first complete release:

1. **First Night** – Learn movement, interaction, and basic survival.
2. **Searching for Supplies** – Find essential resources and establish the scavenging loop.
3. **The Hospital** – Retrieve medical equipment from a dangerous location.
4. **The Military Checkpoint** – Discover clues about the outbreak and obtain important supplies.
5. **Last Night** – Reach and defeat the boss infected; conclude the initial story.

Mission objectives should be concise and visible in the UI. Narrative delivery may use environmental storytelling, notes, radio messages, and short interactions. The protagonist's identity and the outbreak's full backstory remain open.

## 15. User interface and menus

Proposed screens:
- Main menu: New Game, Continue, Settings, Quit.
- Pause menu.
- HUD: health, stamina, equipped weapon, ammunition, and contextual prompts.
- Inventory.
- Loot / interaction panel.
- Mission objectives.
- Safehouse and crafting panels.
- Game over / completion screen.

The UI should be readable at 1920 × 1080 and adapt to other common aspect ratios. Important information must not rely on color alone.

## 16. Audio and atmosphere

Required audio categories:
- Ambient city sound.
- Zombie vocalizations and movement.
- Player footsteps.
- Weapon firing and reloading.
- Melee impacts and damage feedback.
- Interaction and loot sounds.
- UI feedback.
- Menu and gameplay music.

Directional or spatial audio should be considered for nearby threats. Audio must remain configurable through settings.

## 17. Art direction

The visual target is detailed HD 2D top-down art, not necessarily pixel art.

Art guidelines:
- Consistent top-down perspective.
- Clear silhouettes for player, enemies, loot, and interactable objects.
- Readable attack and damage feedback.
- Abandoned urban environments with controlled visual clutter.
- Lighting and shadows that support navigation.
- Consistent scale between characters, props, and buildings.
- UI style consistent with the world and genre.

Final art pipeline, asset sourcing, animation frame rates, and tile/world scale remain to be decided before production assets are commissioned or created.

## 18. Save and load

Local save/load is required for the planned complete release.

Save data should cover, as applicable:
- Player location and survival attributes.
- Inventory and equipped items.
- Mission progression.
- Safehouse storage and upgrades.
- World changes that must persist.
- Relevant settings.

Save format, number of save slots, autosave checkpoints, and corruption recovery behavior are technical decisions to settle during implementation. Saving should be versioned to support future changes to the data model.

## 19. Technical direction

### Confirmed
- Godot 4 .NET.
- C#.
- Visual Studio Code with C# tooling.
- Windows PC as initial target.
- GitHub repository: spirogiannos13-cmyk/game.
- Feature branches and Pull Requests targeting main.

### Proposed engineering principles
- Separate gameplay systems into focused scenes and C# classes.
- Keep UI independent from core gameplay logic.
- Use data-driven definitions for items, weapons, recipes, and enemy tuning where practical.
- Avoid unnecessary dependencies.
- Keep configuration and generated files out of version control.
- Include reproducible setup and test instructions in relevant PRs.

The project baseline is Godot 4.7.2 .NET with a .NET 8 (net8.0) target. The current development editor is Visual Studio Code with C# tooling. Keep the engine and target framework aligned when upgrading.

## 20. Scope and release criteria

### Planned initial-release features
- Player movement and camera.
- Combat and the initial weapon set.
- Initial zombie archetypes and one boss.
- Small open city with multiple districts.
- Loot and inventory.
- Health and stamina.
- Safehouse.
- Basic crafting.
- Day/night presentation and danger tuning.
- Five main missions.
- Main menu, pause, and settings.
- Save/load.
- Audio and visual polish.

### Explicitly out of scope for the first release
- Multiplayer or co-op.
- Huge open world.
- Complex vehicle systems.
- Procedural city generation.
- Extensive base construction.
- Large skill-tree or RPG-stat systems.
- Mod support.

### Definition of done
The initial release is complete when the player can start a new game, explore the city, scavenge, fight, manage resources, use the safehouse, complete all planned missions, defeat the boss, save and load progress, and reach a clear ending on Windows.

## 21. Open design decisions

The following must be decided during the relevant development phase rather than silently assumed:
- Protagonist identity, motivation, and narrative tone.
- Exact city map size and district connectivity.
- Whether buildings have interiors and how entry/exit works.
- Inventory capacity model and item stacking.
- Weapon statistics and reload behavior.
- Enemy spawn and difficulty progression.
- Day/night duration and its gameplay consequences.
- Death penalties and checkpoint behavior.
- Save slots and autosave rules.
- Final art and audio sourcing pipeline.


---

**Document status:** Baseline approved for project foundation. Proposed features and open decisions remain subject to review and playtesting.
