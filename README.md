# Goleum

An original RimWorld 1.7 mod in early development. It has no DLC or third-party mod requirement.

## Current milestone

The **Golem Altar** is defined for the Production build menu after Smithing research. It uses a reference to RimWorld's art-bench graphic as a temporary visual stand-in. The mod currently bundles no art, DLLs, recipes, pawns, or third-party code. The altar has no create or revive action yet.

The altar's 3 × 1 footprint and 75 Wood + 50 Steel build cost are prototype values. Final dimensions, cost, and original art still need review.

Static checks passed against the installed RimWorld 1.7 Core definitions. The altar has **not** been loaded or placed in-game yet.

## Isolated manual check

In a separate RimWorld 1.7 test profile with only Core and Goleum active:

1. Open a fresh test colony. Do not load an existing save.
2. Research Smithing (or enable it in a disposable development test).
3. Check Production for **Golem Altar**. Place and build one.
4. Check the game log for XML or missing-texture errors.

The first gameplay proof after this is a non-animal Working golem using the Altar to create a new golem and revive an existing one. Golems will have no mood or mental states. That behavior is not part of this milestone.
