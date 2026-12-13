# Goleum

An original RimWorld 1.7 gameplay prototype. It requires only Core; no DLC or other mod is required.

## Current scope

- Golem Altar: Production building unlocked by Smithing, using a vanilla art-bench visual as a stand-in.
- Shape Working golem: altar bill, 250 Wood, 6,000 work. A colonist or Working golem can do the bill.
- Revive Working golem: altar bill, an existing Working golem body, 125 Wood, 4,500 work. The original pawn returns, with missing parts left missing.
- Shape Soldier golem: altar bill unlocked by Machining, 250 Steel, 6,000 work.
- Revive Soldier golem: altar bill unlocked by Machining, an existing Soldier body, 125 Steel, 4,500 work.
- Working golem: normal 4.6 movement speed, 10 in work skills, 5 in Shooting and Melee. It can work at the altar.
- Soldier golem: normal 4.6 movement speed, Shooting 15, Melee 10, all work priorities disabled.
- Both classes receive class names, no traits, an inert-mind condition that removes mood and survival needs and blocks ordinary mental breaks, and distinct Core game placeholder visuals when spawned. The placeholders use vanilla mechanoid silhouettes; no texture assets are bundled.

This is a code prototype. The earlier build loaded Core + Goleum into a fresh `-quicktest` colony. The current two-class build compiles and its XML parses, but it has not yet been verified in-game. Creation, revival, and save persistence also remain unverified. The class setup now runs on spawn as well as from altar bills, so debug spawning should also apply it. Existing pawns spawned by the earlier build may retain their old human presentation; make a new golem for this check. Original art and final balance are later work. Close Combat, hospital repair, special built-in weapons, and a full guard against every possible externally triggered mental state are not implemented yet.

## Build

Use the .NET 10 SDK and point `RimWorldManagedDir` at the installed game's managed assembly folder (the directory containing `Assembly-CSharp.dll` and `UnityStubs.dll`). Build `Source/Goleum.csproj` in Release mode. The build copies the original `Goleum.dll` into `Assemblies/`. No packages or third-party assemblies are downloaded or bundled.

## Isolated gameplay check

Use a separate RimWorld 1.7 test profile with only Core and Goleum active, and a fresh disposable colony. Research Smithing, place the Altar, and add the shape bill. Verify a Working golem appears and has the intended skills and needs. Give it Crafting priority, then verify it can complete another shape bill. Kill a Working golem in the test colony, leave its body accessible, add the revive bill, and verify the same pawn returns. Check the game log after each step. Do not use an existing save for these checks.
