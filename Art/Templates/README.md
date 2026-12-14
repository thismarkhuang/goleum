# Goleum art templates

Open `Goleum_sprite_guide.svg` to see canvas scale and rough placement. Its simple vector shapes are sizing guides only, **not the current game art**. The current pawn art source sheets are in `../Source/`, and the selected original angled altar illustration is in `../Concepts/`. Their game PNGs are in `../../Textures/Goleum/`. The old guide and blank canvases remain only as layout studies.

| Asset | Game canvas | Current game draw size | Art direction |
| --- | --- | --- | --- |
| Working golem, four facings | 128 × 128 px per head/body layer | 1.5 × 1.5 tiles | Limb-free timber Hulk silhouette, carved log head |
| Soldier golem, four facings | 128 × 128 px per head/body layer | 1.6 × 1.6 tiles | Stone-armored Hulk silhouette, separate bound stone scepter |
| Golem altar, south/north | 448 × 288 px | 3.5 × 2.25 tiles over a 3 × 1 footprint | Original angled stone basin and timber posts |

Draw the south view first, then north and east. Keep the figure centered and leave transparent padding so it is legible at normal game zoom. A dark outer outline and restrained internal detail fit RimWorld's visual scale. The current assets have four facings; check scale and rotation in-game before treating them as final.

Current game texture paths:

- `Textures/Goleum/Working/Body_*.png` and `Head_*.png`
- `Textures/Goleum/Soldier/Body_*.png` and `Head_*.png`
- `Textures/Goleum/Altar/Altar_south.png`, `Altar_north.png`, `Altar_east.png`, `Altar_west.png`

This template directory remains a sizing reference only. Do not place the blank canvases in the game `Textures/` folder.
