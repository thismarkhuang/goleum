# Current Goleum art sources

`Working_hulk_parts.png`, `Soldier_hulk_body_parts.png`, and `Soldier_hulk_heads.png` are original redesign sheets based on the first Goleum concept. They keep the wood and stone style while using broad, limb-free Hulk-shaped torsos and separate, prominent heads. No third-party game or mod sprites are embedded.

Run `export_hulk_parts.swift` from the repository root to crop and align each body and head into separate 128 × 128 directional PNGs in `Textures/Goleum/`. It also makes combined previews in `Art/Previews/`. The head and body images have matching canvas positions, and the game's render tree draws the head above the body.

`export_altar.swift` crops the selected altar directly from `../Concepts/Goleum_style_direction_v1.png` and prepares its four game textures without redrawing it. The altar retains a 3 × 1 footprint and a 3.5 × 2.25 draw area to preserve the original art's proportions.

The PNGs in `Textures/` are the game files. Check scale, head alignment, missing-head behavior, and all four facings in RimWorld before treating the art as final.
