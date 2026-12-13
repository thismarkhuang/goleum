# Goleum

An original RimWorld 1.7 gameplay prototype. It requires only Core; no DLC or other mod is required.

## Current scope

- Research: Smithing unlocks Golems (700 research), which unlocks the altar and Working golems. Golems plus Machining unlock Warrior Golems (1,200 research), which unlocks Soldiers.
- Golem Altar: Production building unlocked by Golems research, using a vanilla art-bench visual as a stand-in.
- Altar bills use their own Crafting work giver, so colonists with Crafting enabled and Working golems can perform them. The Add Bill menu lists both Shape recipes before both Revive recipes.
- Shape Working golem: altar bill, 250 Wood, 6,000 work. A colonist or Working golem can do the bill.
- Revive Working golem: altar bill, an existing Working golem body, 125 Wood, 4,500 work. The original pawn returns, with missing parts left missing.
- Shape Soldier golem: altar bill unlocked by Warrior Golems, 250 Steel, 6,000 work.
- Revive Soldier golem: altar bill unlocked by Warrior Golems, an existing Soldier body, 125 Steel, 4,500 work.
- Working golem: normal 4.6 movement speed, 10 in work skills, 5 in Shooting and Melee. It can work at the altar.
- Soldier golem: normal 4.6 movement speed, Shooting 15, Melee 10, all work priorities disabled. It receives an integrated stonecaster: a 14-damage blunt projectile with 24 range and an 11-power blunt melee strike. The weapon is not craftable or tradeable, is destroyed if dropped, and destroys itself if another pawn tries to equip it. Soldiers replace a lost stonecaster automatically if their equipment slot is empty.
- Working golems start without a weapon and can still fight with their natural melee attacks.
- Both classes receive class names, no traits, an inert-mind condition that removes mood and survival needs and blocks ordinary mental breaks, and distinct Core game placeholder visuals when spawned. The placeholders use vanilla mechanoid silhouettes; no texture assets are bundled.

This is a code prototype. The current build compiles, its XML parses, and a fresh temporary Core + Goleum `-quicktest` colony initialized without Goleum load errors. The log still contained an unrelated missing Steam Workshop item error. Altar placement, pawn creation, revival, combat, research UI placement, and save persistence remain unverified. The class setup runs on spawn as well as from altar bills, so debug spawning should apply it. Existing pawns spawned by the earlier build may retain their old human presentation; make a new golem for this check. Original art and final balance are later work. Close Combat, hospital repair, and a full guard against every possible externally triggered mental state are not implemented yet.

## Build

Use the .NET 10 SDK and point `RimWorldManagedDir` at the installed game's managed assembly folder (the directory containing `Assembly-CSharp.dll` and `UnityStubs.dll`). Build `Source/Goleum.csproj` in Release mode. The build copies the original `Goleum.dll` into `Assemblies/`. No packages or third-party assemblies are downloaded or bundled.

## Isolated gameplay check

Use a separate RimWorld 1.7 test profile with only Core and Goleum active, and a fresh disposable colony. Research Smithing, place the Altar, and add the shape bill. Verify a Working golem appears and has the intended skills and needs. Give it Crafting priority, then verify it can complete another shape bill. Kill a Working golem in the test colony, leave its body accessible, add the revive bill, and verify the same pawn returns. Check the game log after each step. Do not use an existing save for these checks.
