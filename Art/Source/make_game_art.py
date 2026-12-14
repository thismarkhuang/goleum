"""Generate original, editable SVG source for Goleum's first game-art pass.

No game or third-party art is read or copied. PNG export is a separate step.
"""

from pathlib import Path

ROOT = Path(__file__).resolve().parent


def svg(width, height, drawing):
    return (f'<svg xmlns="http://www.w3.org/2000/svg" width="{width}" '
            f'height="{height}" viewBox="0 0 {width} {height}">'
            f'{drawing}</svg>\n')


WORKER_SOUTH = '''
<g stroke="#29241f" stroke-width="3.5" stroke-linecap="round" stroke-linejoin="round">
  <path d="M55 53Q44 55 41 67L38 96Q37 108 49 110H80Q91 108 90 96L87 68Q85 56 73 53Z" fill="#805333"/>
  <path d="M40 79Q48 73 50 59L54 60Q53 81 46 99L42 101Z" fill="#5f3d2b" stroke="none"/>
  <path d="M85 77Q80 69 79 58L75 61Q77 81 83 101L88 99Z" fill="#a47446" stroke="none"/>
  <path d="M49 29Q52 23 65 23Q79 23 82 32L81 45Q79 57 65 58Q50 57 47 46Z" fill="#a67545"/>
  <path d="M52 30Q64 25 76 31M50 42Q55 48 61 48M70 50Q77 49 80 43" fill="none" stroke="#d2a16b" stroke-width="2"/>
  <path d="M54 61Q56 76 52 93M75 62Q73 75 76 96M44 103Q61 107 84 102" fill="none" stroke="#543725" stroke-width="2.5"/>
  <path d="M58 81Q62 77 68 81Q70 85 65 89Q59 89 58 81Z" fill="#b58854" stroke="#5a402e" stroke-width="2"/>
  <path d="M41 76Q36 77 34 84L39 86M88 75Q94 77 96 84L90 87" fill="#69452d"/>
</g>'''

WORKER_NORTH = '''
<g stroke="#29241f" stroke-width="3.5" stroke-linecap="round" stroke-linejoin="round">
  <path d="M54 52Q43 55 40 69L38 97Q38 109 50 110H79Q91 109 90 97L87 70Q84 56 74 52Z" fill="#754a31"/>
  <path d="M46 61Q48 78 45 99M80 61Q77 82 82 102" fill="none" stroke="#a06d43" stroke-width="4"/>
  <path d="M50 31Q55 23 66 23Q78 23 82 32L80 47Q78 56 65 57Q51 56 48 46Z" fill="#98663e"/>
  <path d="M55 34Q65 29 75 34M52 43Q65 49 79 42" fill="none" stroke="#c39059" stroke-width="2"/>
  <path d="M60 60Q58 77 60 100M70 61Q74 80 70 102M46 103Q64 108 84 103" fill="none" stroke="#4f3428" stroke-width="2.5"/>
  <path d="M42 77Q36 78 34 84L39 86M88 76Q94 78 96 84L90 87" fill="#69452d"/>
</g>'''

WORKER_EAST = '''
<g stroke="#29241f" stroke-width="3.5" stroke-linecap="round" stroke-linejoin="round">
  <path d="M58 53Q49 56 47 67L46 96Q46 108 57 110H82Q89 108 89 99L85 67Q82 56 73 53Z" fill="#805333"/>
  <path d="M48 81Q45 84 42 89L47 91M82 75Q90 77 94 84L88 87" fill="#69452d"/>
  <path d="M59 30Q64 23 73 24Q85 25 88 35L85 47Q83 55 69 58Q58 57 55 47Z" fill="#a67545"/>
  <path d="M61 32Q72 27 82 34M70 50Q78 49 85 44" fill="none" stroke="#d2a16b" stroke-width="2"/>
  <path d="M59 63Q57 78 56 98M79 61Q75 82 81 100M51 103Q68 108 85 103" fill="none" stroke="#543725" stroke-width="2.5"/>
  <path d="M70 83Q72 79 77 81Q80 85 76 88Q72 89 70 83Z" fill="#b58854" stroke="#5a402e" stroke-width="2"/>
</g>'''

SOLDIER_SOUTH = '''
<g stroke="#25292a" stroke-width="3.5" stroke-linejoin="round" stroke-linecap="round">
  <path d="M52 52Q40 56 37 69L35 94Q34 108 46 111H86Q97 109 96 96L92 67Q87 55 77 52Z" fill="#525a5b"/>
  <path d="M42 59L34 66L36 87L47 88L54 63ZM84 60L95 65L98 87L87 90L78 63Z" fill="#99998b"/>
  <path d="M50 27L59 22H75L84 29L83 47L76 56H55L47 48Z" fill="#aaa99a"/>
  <path d="M56 43H76" stroke="#ae8a49" stroke-width="3"/>
  <path d="M50 61L64 57L80 62L86 91L72 105H57L44 91Z" fill="#aba99a"/>
  <path d="M51 66L63 62M76 66L82 80M54 97H74" fill="none" stroke="#d3c8a9" stroke-width="2.5"/>
  <path d="M87 71L102 73L104 89L94 92L86 86Z" fill="#747c78"/>
  <path d="M95 76V88" stroke="#d1b16d" stroke-width="2.5"/>
</g>'''

SOLDIER_NORTH = '''
<g stroke="#25292a" stroke-width="3.5" stroke-linejoin="round" stroke-linecap="round">
  <path d="M52 52Q40 56 37 69L35 94Q34 108 46 111H86Q97 109 96 96L92 67Q87 55 77 52Z" fill="#525a5b"/>
  <path d="M41 59L34 67L36 87L47 89L54 63ZM84 60L95 66L98 87L87 90L78 63Z" fill="#99998b"/>
  <path d="M50 27L59 22H75L84 29L83 47L76 56H55L47 48Z" fill="#aaa99a"/>
  <path d="M54 39Q65 43 80 39" fill="none" stroke="#d1c7ad" stroke-width="2"/>
  <path d="M50 61L64 57L80 62L86 91L72 105H57L44 91Z" fill="#93958c"/>
  <path d="M53 66L65 63L79 67M52 94L63 100L79 93" fill="none" stroke="#c2bda9" stroke-width="2.5"/>
  <path d="M87 71L102 73L104 89L94 92L86 86Z" fill="#747c78"/>
</g>'''

SOLDIER_EAST = '''
<g stroke="#25292a" stroke-width="3.5" stroke-linejoin="round" stroke-linecap="round">
  <path d="M57 53Q47 55 44 68L43 96Q43 108 54 111H84Q95 109 94 97L89 67Q85 55 76 53Z" fill="#525a5b"/>
  <path d="M49 59L40 66L42 88L53 88L60 62Z" fill="#99998b"/>
  <path d="M57 28L68 22H78L88 30L87 47L80 55H59L53 47Z" fill="#aaa99a"/>
  <path d="M72 45H86" stroke="#ae8a49" stroke-width="3"/>
  <path d="M56 61L72 57L84 66L88 93L77 105H59L50 92Z" fill="#aba99a"/>
  <path d="M60 66L71 62M57 96L76 99M80 70L84 87" fill="none" stroke="#d3c8a9" stroke-width="2.5"/>
  <path d="M84 70L103 71L108 76V90L98 93L85 87Z" fill="#747c78"/>
  <path d="M104 77V88" stroke="#d1b16d" stroke-width="3"/>
</g>'''

ALTAR_SOUTH = '''
<g stroke="#2a2925" stroke-linejoin="round" stroke-linecap="round">
  <path d="M42 48L64 35H386L407 49L409 139L387 157H61L39 140Z" fill="#514d44" stroke-width="6"/>
  <path d="M63 56H385L393 69V132L382 141H66L55 132V68Z" fill="#837c6e" stroke-width="5"/>
  <path d="M72 62L113 62L118 132L72 134Z" fill="#795437" stroke-width="5"/>
  <path d="M335 62H377L377 133L331 132Z" fill="#795437" stroke-width="5"/>
  <path d="M78 69H108M341 69H371M83 125H109M341 125H368" stroke="#ad7950" stroke-width="4"/>
  <path d="M125 72L156 65L168 79L157 126L129 126L120 110Z" fill="#a7a18f" stroke-width="5"/>
  <path d="M291 79L304 64L326 72L328 111L315 126L287 126Z" fill="#a7a18f" stroke-width="5"/>
  <ellipse cx="224" cy="96" rx="66" ry="46" fill="#373a36" stroke-width="6"/>
  <ellipse cx="224" cy="94" rx="48" ry="31" fill="#a39574" stroke-width="5"/>
  <ellipse cx="224" cy="91" rx="33" ry="18" fill="#615b4d" stroke-width="3"/>
  <path d="M188 87Q224 66 261 87M179 110Q224 127 268 109" fill="none" stroke="#d1bb83" stroke-width="3"/>
  <path d="M190 56L224 47L258 56M190 137L224 145L258 137" fill="none" stroke="#555045" stroke-width="4"/>
  <path d="M66 57L85 46H365L386 57" fill="none" stroke="#bbb09a" stroke-width="3"/>
  <path d="M65 140L86 150H365L387 140" fill="none" stroke="#242724" stroke-width="4"/>
</g>'''


def main():
    sprites = {
        "Working_Body_south": WORKER_SOUTH,
        "Working_Body_north": WORKER_NORTH,
        "Working_Body_east": WORKER_EAST,
        "Working_Body_west": f'<g transform="translate(128 0) scale(-1 1)">{WORKER_EAST}</g>',
        "Soldier_Body_south": SOLDIER_SOUTH,
        "Soldier_Body_north": SOLDIER_NORTH,
        "Soldier_Body_east": SOLDIER_EAST,
        "Soldier_Body_west": f'<g transform="translate(128 0) scale(-1 1)">{SOLDIER_EAST}</g>',
    }
    for name, drawing in sprites.items():
        (ROOT / f"{name}.svg").write_text(svg(128, 128, drawing), encoding="utf-8")
    (ROOT / "FlatAltar_south.svg").write_text(svg(448, 192, ALTAR_SOUTH), encoding="utf-8")
    (ROOT / "FlatAltar_north.svg").write_text(
        svg(448, 192, f'<g transform="rotate(180 224 96)">{ALTAR_SOUTH}</g>'),
        encoding="utf-8",
    )
    (ROOT / "FlatAltar_east.svg").write_text(
        svg(192, 448, f'<g transform="translate(192 0) rotate(90)">{ALTAR_SOUTH}</g>'),
        encoding="utf-8",
    )
    (ROOT / "FlatAltar_west.svg").write_text(
        svg(192, 448, f'<g transform="translate(0 448) rotate(-90)">{ALTAR_SOUTH}</g>'),
        encoding="utf-8",
    )


if __name__ == "__main__":
    main()
