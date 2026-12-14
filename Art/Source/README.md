# First in-game art pass

The SVGs in this folder are original Goleum art. They use the concept's wood, stone, and carved-basin materials in the compact pawn silhouettes and top-down bench layout used by RimWorld. No third-party game or mod images are embedded.

`make_game_art.py` regenerates the SVGs. `export_png.swift` rasterizes them into `../../Textures/Goleum/` at 128 × 128 px for pawns, 448 × 192 px for the altar's north/south views, and 192 × 448 px for its east/west views. Run both from the repository root. The PNGs are the files loaded by RimWorld; the SVGs are editable source.

This is an initial scale pass. Check all four facings and the altar's placement in game before treating the artwork as final. No gameplay values change with these textures.
