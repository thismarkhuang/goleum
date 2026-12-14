# Current Goleum art sources

`Working_hulk_parts.png`, `Soldier_hulk_body_parts.png`, and `Soldier_hulk_heads.png` are original redesign sheets based on the first Goleum concept. They keep the wood and stone style while using broad, limb-free Hulk-shaped torsos and separate, prominent heads. No third-party game or mod sprites are embedded.

Run `export_hulk_parts.swift` from the repository root to crop and align each body and head into separate 128 × 128 directional PNGs in `Textures/Goleum/`. It also makes combined previews in `Art/Previews/`. The head and body images have matching canvas positions, and the game's render tree draws the head above the body.

`export_altar.swift` crops the selected altar directly from `../Concepts/Goleum_style_direction_v1.png` and prepares its four game textures without redrawing it. The altar retains a 3 × 1 footprint and a 3.5 × 2.25 draw area to preserve the original art's proportions.

`StoneScepter_source.png` is the original equipped-weapon art. Run `export_scepter.swift` to pack it into the 128 × 128 game texture. The Soldier's body art has no weapon painted on it; RimWorld draws the equipped scepter separately.

The PNGs in `Textures/` are the game files. Check scale, head alignment, missing-head behavior, and all four facings in RimWorld before treating the art as final.

Current south-view scale check on the 128 px canvas: Working head/body widths are 50/76 px, with a 94 px tall combined figure. Soldier head/body widths are 48/79 px, with a 95 px tall combined figure. With render meshes of 1.5 and 1.6 tiles, these combined figures are about 1.10 and 1.19 tiles tall. The Soldier's torso tapers from roughly 73 px across at the upper chest to 43 px near the base. These are file measurements; the in-game render remains the final check.
