# Weapon System – Data Definitions

This document describes the first data-driven weapon catalogue for Last Night – Survival.

## Design rules
- Rarity describes the weapon's loot tier; it is not a recolor system.
- Every weapon definition has its own identity, model silhouette, handling profile, and combat statistics.
- A weapon's archetype determines its broad role. Its individual definition determines its actual behavior.
- Legendary is reserved for named, exceptional weapons. No Legendary item is included in this initial catalogue.
- These resources define weapons only. Player weapon switching, firing behavior for each archetype, ammunition pools, loot drops, and weapon UI are separate integration work.

## Rarity tiers
| Tier | Intended role |
|---|---|
| Common | Standard issue, dependable baseline equipment. |
| Uncommon | Modified equipment with a clear practical advantage. |
| Rare | Specialized equipment with a distinct handling profile. |
| Epic | Scarce equipment with a strong identity and notable trade-offs. |
| Legendary | Named, unique weapons with exceptional traits. |

## Initial catalogue
| Weapon | Archetype | Rarity | Identity |
|---|---|---|---|
| M9 Service Pistol | Pistol | Common | Balanced sidearm and baseline reference. |
| Breacher 12G | Shotgun | Uncommon | Heavy close-range pump-action weapon with high stagger. |
| Viper SMG | Submachine gun | Rare | Compact receiver, folding-stock silhouette, controllable rapid fire. |
| Iron Rat SMG | Submachine gun | Epic | Reinforced heavy receiver, stronger hits and slower handling. |

## Definition fields
Each WeaponDefinition stores its stable ID, display and model names, archetype, rarity, description, damage, fire interval, magazine size, reload duration, starting reserve ammunition, spread, stagger power, close-range multiplier, model silhouette, model color, and scale.

The silhouette is stored as polygon points so each weapon can have a distinct physical outline rather than relying on rarity color alone. Model colors are authored per weapon identity and are not automatically assigned by rarity.

## Current limitations
- The existing player combat loop still uses the original pistol fields.
- The new .tres resources are catalogue data and are not yet equipped or fired by the player.
- Shotgun pellet simulation, SMG burst/automatic input, weapon switching, pickup/drop behavior, rarity loot weights, and unique legendary effects are not implemented in this PR.
