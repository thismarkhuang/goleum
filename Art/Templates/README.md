# Goleum art templates

Open `Goleum_sprite_guide.svg` to see canvas scale and rough placement. Its simple vector shapes are sizing guides only, **not a RimWorld style reference or finished game sprites**. See `../Concepts/Goleum_style_direction_v1.png` for a first original art direction draft. That concept is also not game-ready: its figures need separate, consistent facing sprites and an in-game readability pass. Paint each direction on the transparent PNGs in `Blank/`, then export finished RGBA PNGs into `Textures/Goleum/` when they are ready for an in-game pass. Do not put the blank canvases in `Textures/`.

| Asset | Blank canvas | Current game draw size | Art direction |
| --- | --- | --- | --- |
| Working golem, south/north/east | 128 × 128 px | 1.3 × 1.3 tiles | Timber, bark, knots, branch joints; small tool-like hands |
| Soldier golem, south/north/east | 128 × 128 px | 1.5 × 1.5 tiles | Steel core, rough stone-like armor, integrated blunt launcher |
| Golem altar, south concept | 448 × 192 px | 3.5 × 1.5 tiles over a 3 × 1 footprint | Carved stone and wood, shaping basin, room for a worker at the south interaction cell |

Draw the south view first, then north and east. A west view can usually be mirrored from east, but draw one separately if the silhouette or launcher needs it. Keep the figure centered and leave transparent padding so it is legible at normal game zoom. A dark outer outline and restrained internal detail fit RimWorld's visual scale. The altar canvas is a first-pass concept: check placement and rotation in-game before finalizing all four building facings.

Current game texture paths:

- `Textures/Goleum/Working/Body_south.png`, `Body_north.png`, `Body_east.png`
- `Textures/Goleum/Soldier/Body_south.png`, `Body_north.png`, `Body_east.png`
- `Textures/Goleum/Altar/Altar_south.png`, `Altar_north.png`, `Altar_east.png`, `Altar_west.png`

The first in-game art pass now lives in `../../Textures/Goleum/`; its editable SVG sources are in `../Source/`. This template directory remains a sizing reference only.
