"""Generate the Express courier's 36px animation cells with Pillow.

Rows: walk, board, bicycle, each down/right/up/left. Column 0 is stationary.
The extra gutter is an artist note, never included in the sprite rectangles.
"""
from pathlib import Path
from PIL import Image, ImageDraw, ImageOps

HERE = Path(__file__).resolve().parent
ART = HERE.parents[1] / 'Assets/_Game/Sprites'
IDLE = Image.open(HERE / 'ExpressIdle.png').convert('RGBA')
BIKE = Image.open(ART / 'FigmaImports/Courier_SpriteSheet.png').convert('RGBA')
BOARD = Image.open(ART / 'DistrictMorning/Nico Board Vertical.png').convert('RGBA')
COLORS = dict(zip('odbhlsafwigtuvyzmnkjr', (
    '3a3a50 46465e 5b4141 674d49 80594b f0ae80 e6976d d49a71 ebe4f2 fff6df '
    'c8bac1 34969b 24667a 70c1b6 f9b74a ffe695 c47238 975130 565972 6c6e85 db5943'
).split()))
COLORS.update(c='cb794d', G='5ed081', H='299154', L='b3ec9f', B='4c6ea8', C='6e92cc')
INK = {k: bytes.fromhex(v) for k, v in COLORS.items()}


def stamp(im, x, y, *rows):
    for j, row in enumerate(rows):
        for i, key in enumerate(row):
            if key != '.':
                assert 0 <= x+i < 36 and 0 <= y+j < 36, (x, y, row)
                im.putpixel((x+i, y+j), (*INK[key], 255))


def line(im, points, key, width=1):
    ImageDraw.Draw(im).line(points, fill=(*INK[key], 255), width=width)


def side_head(im, x, y):
    stamp(im, x-8, y,
          '.....oooooo......',
          '...oogwiiiwoo....',
          '..ogwwiiiiiiwo...',
          '.ogwwiiiiiiiigo..',
          '.ogwiiiiiiiiywo..',
          'ogwwiiiiiiiiygo..',
          'oggwwwwwwwwwwgo..',
          'ouuuuuutttttttto.',
          'obbbhhoottvvvvvvo',
          'obhhlhhboooooooo.',
          'obhhhhhhbffssso..',
          'obbhhaahbssssso..',
          '.obbasahbsssoso..',
          '.obbhahbsssssho..',
          '..obbbbsaaaccco..',
          '....oooooooooo...')


def bag(im, x, y):
    stamp(im, x, y, '.oooooo.', 'oyzzzzyo', 'omyyyymo',
          'onmwwmno', '.ommmmo.', '..oooo..')


def shoe(im, x, y):
    stamp(im, x-2, y-2, 'ooo..', 'ottuo', 'ooooo')


def leg(im, hip, knee, foot, far=False):
    for path, key in (([hip, knee], 'd' if far else 'k'), ([knee, foot], 'g' if far else 'w')):
        line(im, path, 'o', 4)
        line(im, path, key, 2)
    shoe(im, *foot)


def arm(im, shoulder, hand):
    line(im, [shoulder, hand], 'o', 4)
    line(im, [shoulder, hand], 't', 2)
    x, y = hand
    stamp(im, x-1, y-1, '.oo.', 'osso', 'oao.', '.o..')


def shirt(im, x, y):
    stamp(im, x-5, y, '..oooooooo.', '.ottttvvwo.', 'outtttttwo.',
          'outtnttttuo', 'outntttttuo', '.onuttttuo.', '.ooooooooo.')


def upright(im, rear, x, top):
    src = 16 if rear else 0
    im.alpha_composite(IDLE.crop((src, 7, src+16, 29)), (x-8, top))


def walk(im, side, rear, frame):
    t = max(frame, 0)
    bob = (0, 0, -1, -1)[t % 4] if frame >= 0 else 0
    stride = (3, 2, 0, -2, -3, -2, 0, 2)[t] if frame >= 0 else 0
    if side:
        lift = (0, 0, 0, 0, 0, 1, 2, 1)
        leg(im, (18, 30), (19-stride//2, 32), (18-stride, 35-lift[(t+4)%8]), True)
        leg(im, (17, 30), (18+stride//2, 32), (17+stride, 35-lift[t]))
        shirt(im, 18, 25+bob)
        bag(im, 11, 27+bob)
        arm(im, (18, 26+bob), (18-stride, 30+bob-abs(stride)//3))
        side_head(im, 18, 11+bob)
    elif frame < 0:
        im.alpha_composite(IDLE.crop((16*rear, 0, 16*rear+16, 32)), (10, 4))
    else:
        for sign in (-1, 1):
            x = 18+sign*3
            lift = min(2, max(0, sign*stride))
            stamp(im, x-2, 31-lift, 'okko', 'okko', 'oggo', 'otto', '.oo.')
        upright(im, rear, 18, 11+bob)
        x = 10 if stride > 0 else 23
        if abs(stride) >= 2:
            stamp(im, x, 28+bob, '.oo', 'oss', 'oaa', '.oo')


# Basic deck from sovietshnuckums.itch.io/dex, first 32x16 cell.
# Indexed here in Nico's blue and gold so the source pack isn't required.
def deck(im, t):
    stamp(im, 2, 29, '.odo.........................do.',
          '.oCBodo....................doCo.',
          '...BBCCoodooooooooooodoodoCBB...',
          '......BBdByyyyyyyyyyyyBdBBd.....')
    for x in (7, 26):
        stamp(im, x, 33, 'ooo', 'oyo' if t % 2 else 'ozo', '.o.')
    stamp(im, 10, 33, 'ddo..........odd')


def skate(im, side, rear, frame):
    # Load, plant, extend, recover and coast. The loaded front foot stays fixed.
    t = max(frame, 0)
    dip = (1, 2, 2, 1, 0, 0, 0, 0)[t] if frame >= 0 else 0
    lean = (1, 2, 2, 2, 1, 0, 0, 0)[t] if frame >= 0 else 0
    if side:
        deck(im, t)
        leg(im, (19, 25+dip), (23, 27+dip), (22, 30), True)
        foot = [(16, 31), (15, 35), (10, 35), (7, 32),
                (9, 29), (12, 29), (14, 30), (14, 30)][t] if frame >= 0 else (14, 30)
        leg(im, (16, 25+dip), ((18+foot[0])//2, 28+dip), foot)
        arm(im, (20, 22+dip), (25+lean, 26-dip))
        shirt(im, 18+lean, 20+dip)
        bag(im, 9+lean, 23+dip)
        arm(im, (17, 22+dip), (13-lean*2, 23-dip))
        side_head(im, 19+lean, 6+dip)
    else:
        im.alpha_composite(BOARD.resize((12, 17), Image.Resampling.NEAREST), (11, 19))
        x = 18-lean
        stamp(im, 14, 25+dip, 'okko', 'okko', 'oggo', 'otto', 'oooo')
        reach = (1, 3, 4, 4, 3, 1, 0, 0)[t] if frame >= 0 else 0
        y = (31, 35, 35, 32, 29, 29, 30, 30)[t] if frame >= 0 else 30
        leg(im, (x+2, 26+dip), (20+reach, 28+dip), (19+reach, y))
        upright(im, rear, x, 6+dip)
        stamp(im, 12, 31, 'oo......oo', 'oyooooooyo', '.oBBBBBBo.', '..oCCCCo..', '...oooo...')
        if reach:
            arm(im, (x+5, 23+dip), (x+6+reach, 25-dip))


def bicycle(im, side, rear, frame):
    t = max(frame, 0)
    bob = (0, 0, 1, 0)[t % 4] if frame >= 0 else 0
    dx = (3, 2, 0, -2, -3, -2, 0, 2)[t]
    dy = (0, 2, 3, 2, 0, -2, -3, -2)[t]
    if side:
        leg(im, (14, 21), (18-dx//2, 24-dy//2), (17-dx, 30-dy), True)
        # Reuse the parked bike's frame, with the green paint from BuildDetails.ps1.
        bike = BIKE.crop((40, 168, 68, 184))
        for x in range(28):
            for y in range(16):
                color = bytes(bike.getpixel((x, y))[:3]).hex()
                if color in ('8dbcb6', '5f9a96'):
                    bike.putpixel((x, y), (*INK['G' if color == '8dbcb6' else 'H'], 255))
        im.alpha_composite(bike, (3, 20))
        for x in (8, 26):
            dot = [(3, 0), (2, 2), (0, 3), (-2, 2), (-3, 0), (-2, -2), (0, -3), (2, -2)][t]
            stamp(im, x+dot[0], 31+dot[1], 'y')
        stamp(im, 24, 19, '..ii......', '..iiiii...', 'oooooooooo',
              'oLGGGGGGGo', '.oGHGHGHo.', '.oGGGGGGo.', '..oooooo..')
        line(im, [(16, 31), (17+dx, 30+dy)], 'o', 2)
        leg(im, (14, 21), (19+dx//2, 24+dy//2), (17+dx, 30+dy))
        shirt(im, 16, 15+bob)
        bag(im, 8, 17+bob)
        arm(im, (17, 17+bob), (22, 20))
        side_head(im, 18, 1+bob)
    else:
        for sign in (-1, 1):
            x = 18+sign*4
            y = 30+sign*dy
            leg(im, (18+sign*2, 21), (x, 25+sign*dy//2), (x, y))
            stamp(im, x-2, y-2, 'ooooo', 'otvto', 'ooooo')
        stamp(im, 16, 21, '.oo.', 'oGGo', 'oGHo', 'oHHo', 'okko', 'okko', 'okko',
              'ojko', 'okko', 'okko', 'okko', 'okko', 'okko', 'okko', '.oo.')
        stamp(im, 17, 29+t%4, 'jj')
        upright(im, rear, 18, 2+bob)
        if rear:
            stamp(im, 15, 23, '.oooo.', 'oHHHHo', 'oGGGGo', 'oorroo', '.oooo.')
        else:
            stamp(im, 10, 21, 'oo............oo', 'ossoddddddddosso', '.oo..........oo.')
            stamp(im, 12, 22, '...zzzzzz...', '..oywwyyyo..', 'oooooooooooo',
                  'oLGGGGGGGGGo', 'oGHGHGHGHGHo', '.oGGGGGGGGo.', '.oHGHGHGHGo.', '..oooooooo..')


def build():
    sheet = Image.new('RGBA', (9*36+60, 12*36))
    for group, draw in enumerate((walk, skate, bicycle)):
        for direction in range(4):
            y = (group*4+direction)*36
            for col in range(9):
                cell = Image.new('RGBA', (36, 36))
                draw(cell, direction in (1, 3), direction == 2, col-1)
                if direction == 3:
                    cell = ImageOps.mirror(cell)
                sheet.alpha_composite(cell, (col*36, y))
        pen = ImageDraw.Draw(sheet)
        label_y = group*144 + 44
        pen.rectangle((326, label_y, 382, label_y+24), '#ffbf58')
        pen.text((332, label_y+1), 'REDRAW', '#302338')
        pen.text((332, label_y+12), ('WALK', 'SKATE', 'BIKE')[group], '#302338')
    sheet.save(ART / 'ExpressCourier.png')


if __name__ == '__main__':
    build()
