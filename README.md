# Goleum

An original RimWorld 1.7 gameplay prototype. It requires only Core; no DLC or other mod is required.

## Current scope

- Research: Smithing unlocks Golems (700 research), which unlocks the altar and Working golems. Golems plus Machining unlock Warrior Golems (1,200 research), which unlocks Soldiers.
- Golem Altar: Production building unlocked by Golems research, using the original angled carved-basin and timber altar concept as its sprite.
- Altar bills use their own Crafting work giver, so colonists with Crafting enabled and Working golems can perform them. The Add Bill menu lists both Shape recipes before both Revive recipes.
- Shape Working golem: altar bill, 250 Wood, 6,000 work. A colonist or Working golem can do the bill. The bill can run until a chosen number of living Working golems are on the map.
- Revive Working golem: altar bill, an existing Working golem body, 125 Wood, 4,500 work. The original pawn returns, with missing parts left missing.
- Shape Soldier golem: altar bill unlocked by Warrior Golems, 250 Steel, 6,000 work. Its bill can also run until a chosen living Soldier count on the map.
- Revive Soldier golem: altar bill unlocked by Warrior Golems, an existing Soldier body, 125 Steel, 4,500 work.
- Working golem: normal 4.6 movement speed, 10 in work skills, 5 in Shooting and Melee. It can work at the altar.
- Soldier golem: normal 4.6 movement speed, Shooting 15, Melee 10, all work priorities disabled. Its built-in armor is 40% sharp and 20% blunt. It starts unarmed and can equip ordinary weapons. The old bound stone scepter definition remains only for save compatibility; an equipped legacy scepter is removed when its Soldier spawns.
- Working golems start without a weapon, can equip ordinary weapons, and can still fight with their natural melee attacks. Their body and head render meshes are 5% larger than before, while remaining slightly smaller than the Soldier meshes.
- Both classes receive short class names such as Worker 1 or Soldier 1, Perfect Memory so learned skills do not decay, an inert-mind condition that removes Core mood and survival needs and blocks ordinary mental breaks, and original directional sprites when spawned. Goleum provides the Perfect Memory definition and protects skill progress during pawn ticks in Core-only games; Anomaly supplies the trait and its built-in effect when active. Their body type is set to Hulk, with limb-free custom body art and a separate head render layer. Their inspector shows Health, Bio/skills, Gear, and Log, without the human Needs or Social tabs.

This is a code and art prototype. Mark confirmed in game that research and the altar bill work and that the new Working golem appears as Worker 1. The separate head/body sprites and Hulk body setting have passed build and file checks but are not yet verified in game. Soldier combat, revival, and the living-pawn target bill still need separate gameplay checks. The class setup runs on spawn as well as from altar bills, so debug spawning should apply it. An existing pawn named with a large internal ID is renamed on spawn after loading. Close Combat, hospital repair, and a full guard against every possible externally triggered mental state are not implemented yet.

## Original art direction

- Working: a natural timber body with bark, knots, and branch joints; no human face or clothing. Keep the shape readable at RimWorld pawn scale.
- Soldier: a steel core under rough stone-like armor plates, with no glowing eye or weapon painted on the body. The current recipe remains 250 Steel.
- Close Combat: a later, broader and heavier silhouette with more armor and health. No sprite or class is implemented yet.
- The altar shares the same carved-natural language. The current original sprites are a first in-game art pass and may need scale or detail adjustments after playtesting.

## Build

Use the .NET 10 SDK and point `RimWorldManagedDir` at the installed game's managed assembly folder (the directory containing `Assembly-CSharp.dll` and `UnityStubs.dll`). Build `Source/Goleum.csproj` in Release mode. The build copies the original `Goleum.dll` into `Assemblies/`. No packages or third-party assemblies are downloaded or bundled.

## Isolated gameplay check

Use a separate RimWorld 1.7 test profile with only Core and Goleum active, and a fresh disposable colony. Research Smithing, place the Altar, and add the shape bill. Verify a Working golem appears and has the intended skills and needs. Give it Crafting priority, then verify it can complete another shape bill. Kill a Working golem in the test colony, leave its body accessible, add the revive bill, and verify the same pawn returns. Check the game log after each step. Do not use an existing save for these checks.
