# Goleum

An original RimWorld 1.7 gameplay prototype. It requires only Core; no DLC or other mod is required.

## Current scope

- Golem Altar: Production building unlocked by Smithing, using a vanilla art-bench visual as a stand-in.
- Shape Working golem: altar bill, 250 Wood, 6,000 work. A colonist or Working golem can do the bill.
- Revive Working golem: altar bill, an existing Working golem body, 125 Wood, 4,500 work. The original pawn returns, with missing parts left missing.
- Working golem: humanlike pawn, normal 4.6 movement speed, 10 in work skills, 5 in Shooting and Melee. The permanent inert-mind condition removes mood and survival needs and blocks ordinary mental breaks.

This is a code prototype. RimWorld 1.7.5037 loaded Core + Goleum into a fresh `-quicktest` colony from a temporary save profile without Goleum XML or assembly errors. Altar placement, bill completion, creation, revival, and save persistence have not yet been verified. The test log did include an unrelated missing Steam Workshop item error. The pawn still uses vanilla humanlike visuals and some humanlike presentation; original art and final balance are later work. Soldier and Close Combat classes, hospital repair, and any special built-in weapons are not implemented yet.

## Build

Use the .NET 10 SDK and point `RimWorldManagedDir` at the installed game's managed assembly folder (the directory containing `Assembly-CSharp.dll` and `UnityStubs.dll`). Build `Source/Goleum.csproj` in Release mode. The build copies the original `Goleum.dll` into `Assemblies/`. No packages or third-party assemblies are downloaded or bundled.

## Isolated gameplay check

Use a separate RimWorld 1.7 test profile with only Core and Goleum active, and a fresh disposable colony. Research Smithing, place the Altar, and add the shape bill. Verify a Working golem appears and has the intended skills and needs. Give it Crafting priority, then verify it can complete another shape bill. Kill a Working golem in the test colony, leave its body accessible, add the revive bill, and verify the same pawn returns. Check the game log after each step. Do not use an existing save for these checks.
