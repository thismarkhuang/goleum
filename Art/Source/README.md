# First in-game art pass

The SVGs in this folder are original Goleum art. They use the concept's wood and stone materials in compact pawn silhouettes. The current altar comes directly from the original angled concept illustration. No third-party game or mod images are embedded.

`make_game_art.py` regenerates the pawn SVGs and the unused flat altar study. `export_png.swift` rasterizes the pawn SVGs into `../../Textures/Goleum/` at 128 × 128 px. `export_altar.swift` crops the altar directly from `../Concepts/Goleum_style_direction_v1.png` and prepares four game textures without redrawing it. Run these tools from the repository root. The PNGs in `Textures/` are the files loaded by RimWorld.

The altar keeps the building's 3 × 1 footprint but uses a taller 3.5 × 2.25 draw area to preserve the original concept's proportions. This is an initial scale pass. Check all four facings and the altar's placement in game before treating the artwork as final. No gameplay values change with these textures.
