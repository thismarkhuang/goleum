# Goleum art templates

Open `Goleum_sprite_guide.svg` to see canvas scale and rough placement. Its simple vector shapes are sizing guides only, **not the current game art**. The current pawn SVGs are in `../Source/`, and the selected original angled altar illustration is in `../Concepts/`. Their game PNGs are in `../../Textures/Goleum/`. The flat altar drawing and `Blank/FlatAltar_south.png` remain only as older layout studies.

| Asset | Game canvas | Current game draw size | Art direction |
| --- | --- | --- | --- |
| Working golem, south/north/east | 128 × 128 px | 1.3 × 1.3 tiles | Timber, bark, knots, branch joints; small tool-like hands |
| Soldier golem, south/north/east | 128 × 128 px | 1.5 × 1.5 tiles | Steel core, rough stone-like armor, integrated blunt launcher |
| Golem altar, south/north | 448 × 288 px | 3.5 × 2.25 tiles over a 3 × 1 footprint | Original angled stone basin and timber posts |

Draw the south view first, then north and east. Keep the figure centered and leave transparent padding so it is legible at normal game zoom. A dark outer outline and restrained internal detail fit RimWorld's visual scale. The current assets have four facings; check scale and rotation in-game before treating them as final.

Current game texture paths:

- `Textures/Goleum/Working/Body_south.png`, `Body_north.png`, `Body_east.png`, `Body_west.png`
- `Textures/Goleum/Soldier/Body_south.png`, `Body_north.png`, `Body_east.png`, `Body_west.png`
- `Textures/Goleum/Altar/Altar_south.png`, `Altar_north.png`, `Altar_east.png`, `Altar_west.png`

This template directory remains a sizing reference only. Do not place the blank canvases in the game `Textures/` folder.
