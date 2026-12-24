"""Draw original native-resolution icons and export the design review catalog.

Run with Python 3.10+, Pillow and numpy. No sprite sources or Unity writes.
"""
from collections import Counter
from decimal import Decimal
import json
from pathlib import Path
import re

import numpy as np
from PIL import Image, ImageColor, ImageDraw, ImageFilter, ImageFont

ROOT = Path(__file__).resolve().parents[2]
OUT = ROOT / "item_review/redesign_v2"
DOC = ROOT / "docs/nguon-claude"
GEAR = (DOC / "trang-bi.md").read_text(encoding="utf-8")
ECON = (DOC / "kinh-te.md").read_text(encoding="utf-8")
INK, WHITE = "#14101E", "#FFFFFF"
NEAREST = Image.Resampling.NEAREST


def ramp(colors):
    return tuple("#" + color for color in colors.split())


NAVY = ramp("201D36 303051 464E76 697FA1 97B6D0")
HIDE = ramp("351D31 643139 924935 CA7541 F0B369")
HEMP = ramp("412334 774339 AC6643 D79C5E FFDB93")
IRON = ramp("2D273A 574451 977063 CCA478 F9DCAF")
STEEL = ramp("22243C 394A6A 687FA1 A7BFCE E8F7FC")
GOLD = ramp("492038 963E22 DE781E FFC63D FFF3A0")
PLAT = ramp("31254F 54548D 879ED5 D5F6FC FFFFFF")
JADE = ramp("09263E 08564B 079B60 52DB52 DFFF6A")
SEA = ramp("151D59 153FA3 087EE3 16E5FF B5FFFF")
FIRE = ramp("381432 941539 EB3030 FF781B FFE653")
CLAY = ramp("392134 833F25 BF5E27 F39F36 FFE09A")
SUN = ramp("4B2430 B55309 FF9D09 FFE344 FFFCD2")
VIOLET = ramp("271345 55238F 873DD4 CF77FF FADFFF")
ROSE = ramp("461B43 8F215F D83383 FF7BA3 FFE1DB")
ICE = ramp("112F50 156978 22BEBA 82FDE4 EBFFF3")
PAPER = ramp("532639 905037 CA915C F6CC85 FFFFCA")
TRIM = (None, HEMP, IRON, STEEL, GOLD, PLAT)
ELEMENTS = ("kim", "moc", "thuy", "hoa", "tho")
LABELS = ("Kim", "Mộc", "Thủy", "Hỏa", "Thổ")
SETS = ("Vân Đồng", "Diệp Bì", "Triều Lam", "Hồng Nham", "Sơn Giáp")
CORES = (SUN, JADE, SEA, FIRE, CLAY)
BASES = (NAVY, ramp("162136 203644 335254 547873 91B29A"), STEEL,
         ramp("20152A 332136 543246 805063 B18078"), ramp("251E33 3E3545 63525A 897675 C4A98B"))
SLOTS = ("ao", "quan", "gang", "giay")
TITLES = ("Áo", "Quần", "Găng", "Giày")


class Tile:
    """Integer drawing surface. All coordinates are in final 32-pixel space."""

    def __init__(self):
        self.im = Image.new("RGBA", (32, 32))
        self.pen = ImageDraw.Draw(self.im)

    def poly(self, color, *points):
        self.pen.polygon(points, fill=color)

    def line(self, color, *points, w=1):
        self.pen.line(points, fill=color, width=w)

    def rect(self, color, x, y, u, v):
        self.pen.rectangle((x, y, u, v), fill=color)

    def dot(self, color, x, y):
        self.pen.point((x, y), fill=color)

    def oval(self, color, x, y, rx, ry=None, ring=False):
        ry = rx if ry is None else ry
        self.pen.ellipse((x-rx, y-ry, x+rx, y+ry), **{"outline" if ring else "fill": color})

    def shine(self, x, y, p=SUN, r=2):
        self.line(p[3], x-r+1, y, x+r-1, y)
        self.line(p[4], x, y-r, x, y+r)
        self.dot(WHITE, x, y)

    def gem(self, x, y, p, r=3):
        self.poly(p[0], x, y-r-1, x+r, y, x, y+r+1, x-r, y)
        self.poly(p[2], x, y-r, x+r-1, y, x, y+r, x-r+1, y)
        self.poly(p[3], x, y-r, x, y+1, x-r+1, y)
        self.line(p[4], x-r+1, y, x, y-r+1)
        self.dot(WHITE, x-1, y-1)

    def wing(self, x, y, side, metal, core, length=8):
        for i in reversed(range(3)):
            u, v = x + side*(length-i), y-7+i*4
            h = y+i*2
            self.poly(INK, x, h, u, v, u-side, v+4, x, h+4)
            self.poly(metal[2], x, h, u, v, u-2*side, v+3, x, h+3)
            self.line(metal[4], x, h, u, v)
            self.line(core[3] if i == 1 else GOLD[3], x, h+1, u-3*side, v+3)

    def finish(self):
        mask = self.im.getchannel("A")
        x, y, u, v = mask.getbbox()
        assert min(x, y) >= 1 and max(u, v) <= 31, (x, y, u, v)
        out = Image.new("RGBA", self.im.size)
        out.paste(INK, (0, 0, 32, 32), mask.filter(ImageFilter.MaxFilter(3)))
        out.paste(self.im, mask=mask)
        return out


def crest(a, x, y, e, t):
    p = CORES[e]
    if t < 3:
        a.rect(p[1], x-2, y-1, x+2, y+1)
        a.line(p[3], x-1, y-1, x+1, y-1)
        a.dot(WHITE, x-1, y-1)
        return
    if t >= 4:
        a.oval(GOLD[1], x, y, 4)
        a.oval(GOLD[4], x, y, 4, ring=True)
    if e == 4:
        a.poly(p[0], x-3,y-2, x+3,y-2, x+3,y+2, x,y+4, x-3,y+2)
        a.rect(p[2], x-2, y-1, x+2, y+1)
        a.line(p[3], x-2,y-2, x+2,y-2)
        a.dot(WHITE, x-2, y-2)
    else:
        a.gem(x, y, p, 3 if t < 5 else 4)
    if e == 1:  # forked leaf
        a.line(p[4], x, y+2, x+2, y-1, x+3, y-3)
    elif e == 2:
        a.line(p[4], x, y-3, x, y+1)
    elif e == 3:
        a.line(p[4], x, y, x+1, y-2, x, y-4)
    elif e == 4:
        a.line(p[4], x-2, y, x, y+2, x+2, y)
    else:
        a.line(p[4], x-2, y, x+2, y)


def coat(a, t, b, m, p, e):
    # Two tailored halves, overlapping shoulder plates and an open collar.
    top, low = 9-t, 23+t
    for s in (-1, 1):
        x = lambda n: 15 + s*n
        w = 8+t
        if t == 5:
            a.wing(x(6), 10, s, m, p)
        a.poly(b[0], 15, top+3, x(4), top, x(w), top+3, x(w+1), 16,
               x(7), 18, x(6), low, 15, low+1)
        a.poly(b[2], x(1), top+5, x(6), top+1, x(7), 14, x(4), low-1, x(1), low)
        a.poly(b[3], x(7), top+2, x(w-1), top+4, x(w), 14, x(8), 15)
        a.line(m[3], x(8), 16, x(w), 15)
        a.line(m[2], x(6), low-1, 15, low, w=2)
        a.line(m[4], x(5), low-2, 15, low-1)
        if t >= 2:
            a.poly(m[0], x(5), top+1, x(w-3), top, x(w), top+3,
                   x(w+1), 13, x(7), 12, x(5), 14)
            a.poly(m[2], x(6), top+2, x(w-3), top+1, x(w), top+4, x(w), 11, x(7), 10)
            a.line(m[4], x(6), top+2, x(w-3), top+1, x(w-1), top+3)
            a.dot(WHITE, x(w-3), top+1)
            a.line(m[3], x(7), 11, x(w), 12)
        if t >= 3:
            a.poly(b[1], x(1), 14, x(8), 12, x(6), 19, 15, 22)
            a.poly(b[3], x(1), 14, x(7), 12, x(5), 16, x(1), 18)
            a.line(p[3], x(7), 13, x(5), 17, x(2), 19)
            a.line(m[3], x(5), 19, x(1), 22, x(1), low-2)
        if t >= 4:
            a.poly(m[2], x(8), top+3, x(w+1), top-1, x(w), top+5)
            a.line(m[4], x(8), top+3, x(w+1), top-1)
            a.line(GOLD[3], x(5), 21, x(3), 23, x(5), 24)
        a.line(m[4], x(4), top, x(4), top+3, 15, 14, w=2)
    a.poly(INK, 12, top, 18, top, 17, top+3, 15, 11, 13, top+3)
    a.line(p[2], 12, top+3, 15, 12, 18, top+3)
    for s in (-1, 1):
        x = lambda n: 15+s*n
        if t == 5:
            a.line(GOLD[4], x(5), 6, x(9), 10, x(14), 7)
            a.line(INK, x(7), 7, x(13), 4)
            a.line(m[4], x(7), 6, x(13), 3)
            a.line(GOLD[3], x(6), 16, x(4), 20, x(1), 22)
            a.line(p[3], x(7), 9, x(11), 7)
    crest(a, 15, 15, e, t)


def trousers(a, t, b, m, p, e):
    y, end = 9-t, 23+t
    for s in (-1, 1):
        x = lambda n: 15+s*n
        w = 7+t
        if t == 5:
            a.wing(x(7), 11, s, m, p, 7)
        a.poly(b[0], 15, y, x(7), y, x(w), 15, x(w-1), 21, x(w-2), end,
               x(3), end, x(2), 19, 15, 15)
        a.poly(b[2], x(1), y+4, x(7), y+3, x(w-1), 15, x(w-3), end-2,
               x(4), end-2, x(3), 17)
        a.line(b[3], x(6), y+5, x(4), 15, x(6), 14)
        a.line(b[1], x(2), 13, x(4), 17, x(7), 16)
        a.rect(m[2], min(x(3), x(w-2)), end-2, max(x(3), x(w-2)), end-1)
        a.line(m[4], x(3), end-2, x(w-3), end-2)
        if t >= 2:
            a.line(m[2], x(7), y+2, x(w-1), 15, x(w-2), 19, w=2)
            a.line(m[4], x(7), y+3, x(w-1), 14)
        if t >= 3:
            a.poly(m[0], x(3), 18, x(w-1), 16, x(w-2), 22, x(6), 24, x(4), 22)
            a.poly(m[2], x(4), 18, x(w-2), 17, x(w-3), 21, x(6), 22)
            a.line(m[4], x(4), 18, x(w-2), 17)
            a.line(p[3], x(5), 19, x(6), 21, x(w-3), 18)
        if t >= 4:
            a.line(GOLD[3], x(3), y+3, x(6), 13, x(8), 12)
            a.line(p[3], x(8), 10, x(10), 14, x(9), 16)
    a.rect(m[0], 7, y, 23, y+4)
    a.rect(m[2], 8, y+1, 22, y+3)
    a.line(m[4], 8, y, 22, y)
    for x in (9, 21):
        a.rect(b[1], x, y, x+1, y+4)
        a.dot(WHITE, x, y+1)
    crest(a, 15, y+3, e, t)


def gauntlet(a, t, b, m, p, e):
    # Closed fist rising to the right. The thumb crosses the palm.
    if t == 1:
        a.poly(b[0], 6,19, 8,12, 13,8, 23,12, 24,17, 14,26)
        a.poly(b[2], 8,18, 12,10, 22,15, 14,23)
        for i in range(4):
            x, y = 13+i*3, 7+i*2
            a.poly(INK, x-2,y+4, x,y-1, x+3,y+1, x+2,y+5)
            a.line(m[2], x-1,y+3, x+1,y, w=2)
            a.line(m[4], x,y, x+1,y+1)
        a.line(m[2], 8,15, 10,11, w=3)
        a.line(m[4], 7,14, 9,11)
        for i in range(3):
            a.line(m[1], 5+2*i,21-2*i, 13+2*i,27-2*i, w=2)
            a.line(m[3], 5+2*i,20-2*i, 13+2*i,26-2*i)
        crest(a, 15, 16, e, 1)
        return
    d = t-1
    if t == 5:
        a.wing(10, 11, -1, m, p)
    a.poly(b[0], 7, 18, 15, 8, 23, 9, 25, 16, 16, 25)
    a.poly(b[2], 9, 17, 15, 9, 22, 11, 21, 17, 14, 23)
    for i in range(3, -1, -1):
        x, y = 14+4*i, 6+2*i-d//2
        k = m if t > 1 else HIDE
        a.poly(INK, x-3, y+3, x, y-2, x+3, y, x+2, y+5, x-3, y+8)
        a.poly(k[2], x-2, y+3, x, y-1, x+2, y+1, x+1, y+4, x-2, y+6)
        a.line(k[4], x-1, y+1, x, y, x+2, y+1)
        a.line(k[1], x, y+4, x+2, y+2)
        if t >= 3:
            a.dot(p[3], x, y+2)
    a.poly(b[0], 10, 15, 15, 10, 26, 16, 17, 23)
    for i in range(4):
        a.line(m[4], 13+4*i, 8+2*i-d//2, 15+4*i, 9+2*i-d//2)
        a.line(INK, 15+4*i, 9+2*i-d//2, 13+4*i, 12+2*i-d//2)
    a.poly(b[3], 11, 15, 16, 11, 22, 16, 16, 20)
    a.poly(m[0], 7, 16, 6, 12, 10, 7, 14, 10, 12, 14)
    a.poly(m[2], 7, 13, 10, 8, 12, 10, 10, 14)
    a.line(m[4], 7, 12, 10, 8, 12, 10)
    if t >= 3:
        a.line(p[3], 13, 14, 16, 11, 22, 16, 19, 20)
    a.poly(m[0], 9, 14, 19, 22, 14, 25+d, 5-d, 20)
    a.poly(m[2], 9, 16, 17, 22, 13, 24+d, 6-d, 20)
    a.line(m[4], 6-d, 20, 9, 16, 17, 22)
    a.line(b[0], 7-d, 19, 14, 23+d)
    if t >= 4:
        a.line(GOLD[4], 3, 20, 13, 23+d, 18, 23)
        a.line(p[3], 7, 18, 11, 21, 10, 22, 14, 24)
        a.poly(m[3], 19, 20, 27, 16, 24, 21, 17, 23)
        a.line(m[4], 19, 20, 27, 16)
    a.line(m[4], 5-d//2, 18, 15, 26+d//2, w=2)
    a.line(m[1], 4-d//2, 20, 14, 27+d//2, w=2)
    a.line(m[3], 4-d//2, 19, 14, 27+d//2)
    if t >= 4:
        a.line(GOLD[3], 4, 18, 8, 16, 9, 19)
    crest(a, 16, 16, e, t)


def boots(a, t, b, m, p, e):
    for side in (-1, 1):
        x = lambda n: 15+side*(n if t >= 3 else n - int(n >= 9) - int(t == 1 and n >= 12))
        y, floor = 11-t, 23+t-(side == 1)
        if t >= 4:
            a.wing(x(7), y+4, side, m, p, 7)
        a.poly(b[0], x(2), y, x(10), y, x(9), floor-7, x(12), floor-5,
               x(14), floor-3, x(14), floor, x(2), floor, x(1), floor-4)
        a.poly(b[2], x(3), y+1, x(9), y+2, x(8), floor-6, x(13), floor-3,
               x(12), floor-2, x(3), floor-2)
        a.line(b[3], x(4), y+3, x(4), floor-5, x(7), floor-4)
        a.line(m[2], x(3), floor-1, x(13), floor-1)
        a.line(m[4], x(10), floor-1, x(12), floor-1)
        a.line(m[1], x(2), y+2, x(10), y+2, w=4)
        a.line(m[4], x(2), y, x(10), y)
        a.line(m[3], x(2), y+1, x(9), y+1)
        a.line(b[0], x(3), y+3, x(9), y+3)
        if t >= 2:
            a.poly(m[2], x(7), floor-2, x(9), floor-6, x(12), floor-5, x(13), floor-2)
            a.line(m[4], x(8), floor-4, x(9), floor-5, x(11), floor-5)
        if t >= 3:
            a.poly(m[0], x(2), y+3, x(10), y+3, x(8), floor-7, x(5), floor-5)
            a.poly(m[2], x(3), y+3, x(9), y+3, x(7), floor-8, x(5), floor-6)
            a.line(m[4], x(3), y+3, x(5), floor-7)
            a.line(p[3], x(8), y+5, x(6), floor-9)
        if t >= 4:
            a.line(GOLD[3], x(2), y, x(6), y-3, x(10), y, w=2)
            a.line(p[4], x(5), floor-5, x(8), floor-7)
        a.gem(x(6), y+3, p, 2 if t <= 3 else 3)


def inlay(a, x, y, e, direction):
    # Twin chevrons, leaf, ice lance, flame and keystone.
    paths = [
        [(0,0), (2,2), (4,0)],
        [(0,2), (1,0), (4,-1), (3,1), (0,2)],
        [(0,0), (2,-1), (2,2), (4,0)],
        [(0,1), (1,-1), (2,1), (4,-2), (3,1)],
        [(0,1), (0,-1), (4,-1), (4,1), (2,2), (0,1)],
    ]
    p = CORES[e]
    for offset, shade in ((1, 0), (0, 3)):
        a.pen.line([(x+direction*u, y+v+offset) for u, v in paths[e]], fill=p[shade])
    a.dot(p[4], x+direction, y)


def equipment(slot, e, t):
    a = Tile()
    (coat, trousers, gauntlet, boots)[slot](a, t, BASES[e], TRIM[t], CORES[e], e)
    if t >= 3:
        for s in (-1, 1):
            if slot == 0:
                inlay(a, 15+7*s, 9 if t == 3 else 8, e, s)
            elif slot == 1:
                inlay(a, 15+4*s, 19, e, s)
            elif slot == 3:
                inlay(a, 15+4*s, 16, e, s)
        if slot == 2:
            inlay(a, 7, 21, e, 1)
    if t == 5:
        for x, y in (((3, 21), (27, 23)), ((3, 5), (28, 24)),
                     ((5, 7), (26, 24)), ((4, 16), (26, 16)))[slot]:
            a.shine(x, y, CORES[e])
    return a


def jewel(a, p, shape, mark=None):
    # Unequal bevels give each cut a lit crown and dark pavilion.
    start = (16, 16)
    hull = [shape[i:i+2] for i in range(0, len(shape), 2)]
    inner = [(10+x//3, 9+y//3) for x, y in hull]
    for i, (x, y) in enumerate(hull):
        u, v = hull[i-1]
        shade = 4 if x+u+y+v < 51 else 3 if x+u+y+v < 64 else 2 if i%2 else 1
        a.poly(p[shade], *start, u, v, x, y)
        a.poly(p[shade-1], x, y, *inner[i], *inner[i-1])
        a.line(p[0], u, v, x, y)
    a.pen.polygon(inner, fill=p[2], outline=p[1])
    x, y = min(hull, key=lambda c: sum(c))
    a.shine(x+2, y+2, p)
    if mark is not None:
        emblem(a, mark, 15, 15, p[4])


MARKS = {
    "coin": ("01110","11001","10101","10011","01110"),
    "star": ("00100","01110","11111","01110","00100"),
    "drop": ("00100","01100","11110","10111","01110"),
    "moon": ("00110","01100","11000","11101","01110"),
    "back": ("01000","11110","01001","00001","00110"),
    "blade": ("00011","00011","10100","01000","10100"),
    "heart": ("01010","11111","11111","01110","00100"),
    "bolt": ("00110","01100","11111","00110","01100"),
    "shield": ("11111","10101","10101","01110","00100"),
    "lock": ("01100","10000","11111","11011","11111"),
    "hand": ("01010","11111","11111","01110","01110"),
    "x2": ("0001110","1010001","0100010","1010100","0001111"),
    "reset": ("01110","10001","10000","10010","01111"),
    "paw": ("10101","10101","00100","01110","11011"),
}


def emblem(a, mark, x, y, light=WHITE):
    shape = MARKS[mark]
    for shadow in (True, False):
        for j, row in enumerate(shape):
            for i, bit in enumerate(row):
                if bit == "1":
                    u, v = x+i-len(row)//2, y+j-2
                    if shadow:
                        a.rect(INK, u-1, v-1, u+1, v+1)
                    else:
                        a.dot(light, u, v)


CUTS = [
    (9,5,21,5,27,12,25,22,16,27,6,22,4,12),
    (16,3,27,15,16,28,4,15),
    (16,3,24,12,26,20,21,26,10,26,5,20,7,12),
    (15,3,24,10,24,22,15,28,7,22,7,10),
    (5,6,23,6,28,15,19,26,8,25,3,14),
    (19,2,24,13,20,23,12,28,7,18,10,8),
    (5,8,11,5,16,10,21,5,27,9,27,16,16,27,4,16),
    (10,4,22,4,27,9,27,21,22,26,10,26,5,21,5,9),
    (4,8,16,4,27,8,25,21,16,28,6,21),
]


def sphere(a, x, y, r, p):
    a.oval(p[0], x, y, r)
    a.oval(p[1], x, y, r-1)
    a.oval(p[2], x-1, y-1, r-2)
    a.oval(p[3], x-r//4, y-r//3, r//2, max(1, r//3))
    a.line(p[4], x-r//2, y-r//2+1, x-1, y-r//2-1)
    a.line(p[3], x+1, y+r-2, x+r//2, y+r-3)
    a.rect(WHITE, x-r//2, y-r//2, x-r//2+1, y-r//2+1)


def orbit(a, r, tilt, metal, front):
    # Two halves of an oblique ellipse pass behind and in front of the glass.
    angle = np.linspace(0 if front else -np.pi, np.pi if front else 0, 64)
    x = r * np.cos(angle)
    y = r*.31*np.sin(angle) + x*tilt
    points = list(zip(np.rint(16+x).astype(int).tolist(), np.rint(16+y).astype(int).tolist()))
    a.pen.line(points, fill=metal[1], width=3)
    a.pen.line(points, fill=metal[4])


def orb(t):
    a = Tile()
    radius = (6, 7, 8, 9, 9, 10, 10, 10, 11, 11)[t-1]
    metal = STEEL if t < 8 else GOLD
    p = (ICE, SEA, VIOLET, JADE, SEA, ROSE, VIOLET, FIRE, SEA, VIOLET)[t-1]
    angles = [] if t < 5 else [-.38] if t < 8 else [-.45, .45]
    for k in angles:
        orbit(a, 12 if t < 8 else 13, k, metal, False)
    sphere(a, 16, 16, radius, p)
    if t >= 3:
        a.gem(16, 16, SUN if t >= 7 else ICE, 2+t//3)
    if t >= 5:
        a.line(p[4], 9, 15, 14, 9, 21, 11, 23, 16)
        a.line(p[3], 9, 15, 12, 21, 19, 23, 23, 16)
    for k in angles:
        orbit(a, 12 if t < 8 else 13, k, metal, True)
    if t >= 7:
        a.shine(6, 6, p)
        a.shine(25, 26, p)
    if t >= 9:
        a.gem(16, 6, SUN)
    if t == 10:
        a.shine(16, 16, SUN, 4)
        a.shine(25, 5, SUN)
        a.shine(6, 26, SUN)
    return a


def stone(i):
    a = Tile()
    if i < 3:
        p = (JADE, FIRE, VIOLET)[i]
        if i == 2:
            jewel(a, p, (16,2,20,10,29,12,22,19,24,28,16,23,7,28,9,18,2,12,12,10))
            a.shine(16, 15, SUN, 4)
        else:
            a.gem(7, 19, p, 5)
            a.gem(24, 18, p, 5)
            jewel(a, p, (16,2,23,9,20,25,14,29,9,22,10,9) if i == 0
                  else (23,3,25,14,13,28,6,25,7,15,14,7))
            a.shine(16, 13, p)
    elif i == 3:
        jewel(a, ICE, CUTS[8])
        a.line(GOLD[3], 5, 9, 16, 5, 26, 9, 24, 21, 16, 27, 7, 21, 5, 9, w=2)
        emblem(a, "shield", 16, 15)
    elif i == 4:
        a.line(HIDE[1], 5, 27, 19, 11, w=5)
        a.line(HIDE[3], 4, 26, 18, 10, w=2)
        a.line(GOLD[3], 3, 25, 7, 29, w=2)
        a.poly(GOLD[1], 8, 8, 13, 2, 28, 14, 23, 21)
        a.poly(GOLD[3], 8, 8, 13, 3, 25, 13, 21, 18)
        a.line(GOLD[4], 9, 8, 13, 4, 24, 13)
        a.line(STEEL[0], 19, 17, 24, 11, w=3)
        a.gem(16, 10, FIRE)
        a.shine(11, 5)
    else:
        j = i-5
        jewel(a, (SUN, JADE, FIRE, SEA, ROSE, CLAY, ROSE, ICE, STEEL)[j],
              CUTS[j], list(MARKS)[j])
    return a


def fruit(t):
    a = Tile()
    p = (JADE, JADE, ICE, SEA, VIOLET, ROSE, FIRE, CLAY, SUN, SUN)[t-1]
    r = 5+t//2
    if t >= 8:
        a.oval(GOLD[2], 16, 17, 12, ring=True)
        a.shine(6, 8)
        a.shine(26, 24)
    sphere(a, 16, 18, r, p)
    if t < 9:
        y = 18-r
        a.line(HIDE[2], 16, y+1, 14, y-4, w=2)
        a.poly(JADE[1], 16, y, 19, y-4, 25, y-5, 22, y, 17, y+1)
        a.line(JADE[4], 17, y, 20, y-3, 24, y-4)
        if t >= 3:
            a.poly(JADE[2], 16, y, 11, y-4, 6, y-3, 10, y, 14, y+1)
            a.line(JADE[3], 7, y-3, 15, y)
    if t in (4, 6, 7):
        a.shine(24, 12, p)
    if t >= 5:
        a.line(GOLD[4], 12, 19, 16, 23, 20, 19)
        a.shine(16, 18, p, 3)
    if t == 10:
        a.wing(10, 13, -1, PLAT, SUN)
        a.wing(22, 13, 1, PLAT, SUN)
        a.gem(16, 7, FIRE)
    return a


def potion(t):
    a = Tile()
    p = (JADE, SEA, ROSE, FIRE, VIOLET)[t-1]
    m = HEMP if t == 1 else STEEL if t < 4 else GOLD
    r, top = 5+t, 9-t
    a.rect(ICE[1], 12, top+2, 20, 16)
    a.rect(ICE[4], 13, top+3, 15, 15)
    a.oval(STEEL[1], 16, 19, r)
    a.oval(ICE[4], 16, 19, r-1)
    a.oval(SEA[2], 16, 19, r-2)
    a.oval(p[1], 16, 20, r-2, r-3)
    a.oval(p[2], 15, 19, r-3, r-4)
    a.oval(p[3], 16, 17, r-3, 1)
    a.line(p[4], 13, 16, 17, 16)
    a.line(WHITE, 17-r, 19, 19-r, 15)
    a.dot(WHITE, 14, 20)
    a.dot(p[4], 18, 21)
    a.rect(HEMP[1], 13, top-1, 19, top+2)
    a.rect(HEMP[3], 13, top-1, 18, top)
    a.rect(m[1], 11, top+2, 21, top+5)
    a.rect(m[3], 11, top+2, 20, top+3)
    a.line(m[4], 12, top+2, 16, top+2)
    if t >= 3:
        a.gem(16, top+5, p)
        for s in (-1, 1):
            a.line(m[3], 16+s*5, 13, 16+s*r, 18, 16+s*(r-2), 23, 16, 19+r)
    if t == 5:
        a.wing(11, 12, -1, GOLD, p, 7)
        a.wing(21, 12, 1, GOLD, p, 7)
        a.shine(15, 20, SUN, 3)
    return a


def scroll(a, p, mark):
    a.poly(PAPER[2], 9, 5, 25, 5, 21, 25, 5, 25)
    a.poly(PAPER[4], 10, 6, 23, 6, 20, 23, 7, 23)
    for y, x in ((4, 8), (23, 4)):
        a.rect(HIDE[1], x-1, y, x+19, y+3)
        a.rect(GOLD[3], x, y, x+18, y+1)
        a.rect(p[2], x+2, y, x+16, y+2)
        a.line(p[4], x+2, y, x+14, y)
    a.line(PAPER[2], 12, 9, 21, 9)
    a.line(PAPER[2], 9, 21, 18, 21)
    a.oval(p[1], 15, 15, 5)
    a.oval(p[2], 15, 14, 4)
    emblem(a, mark, 15, 15, p[4])
    a.poly(p[2], 20, 20, 25, 17, 28, 27, 25, 25, 23, 29)
    a.gem(23, 19, GOLD)


def chest(a, i):
    p = (HIDE, FIRE, SEA)[i]
    m = (IRON, GOLD, PLAT)[i]
    if i == 2:
        a.wing(10, 11, -1, m, p)
        a.wing(22, 11, 1, m, p)
    a.poly(p[0], 4, 25, 4, 10, 8, 6, 24, 6, 28, 10, 28, 25)
    a.rect(p[2], 5, 12, 27, 24)
    a.rect(p[3], 6, 10, 26, 13)
    a.line(p[4], 6, 10, 9, 7, 24, 7)
    for y in (14, 20, 24):
        a.line(p[0], 5, y, 27, y)
    for x in (7, 23):
        a.rect(m[1], x, 8, x+2, 25)
        a.rect(m[3], x, 9, x+1, 23)
        a.dot(m[4], x, 10)
        a.dot(m[0], x+1, 21)
    a.rect(INK, 4, 14, 28, 17)
    a.line(m[3], 4, 15, 28, 15)
    a.line(m[3], 4, 25, 28, 25)
    a.rect(m[1], 12, 13, 20, 20)
    a.rect(m[4], 13, 13, 19, 19)
    if i == 0:
        a.oval(INK, 16, 15, 1)
        a.line(INK, 16, 15, 16, 18)
    else:
        a.gem(16, 16, (ICE if i == 2 else FIRE))
        a.shine(9, 8, m)


def cloak(a, i):
    p, m = (JADE, SEA, VIOLET, FIRE)[i], (HEMP, STEEL, GOLD, PLAT)[i]
    if i >= 2:
        for side in (-1, 1):
            a.wing(16+side*6, 11, side, m, p)
    a.poly(p[0], 12, 9, 20, 9, 28, 25, 19, 28, 13, 28, 4, 25)
    for s in (-1, 1):
        a.poly(p[2], 16, 12, 16+s*6, 10, 16+s*11, 24, 16+s*4, 27)
        a.line(p[3], 16+s*5, 14, 16+s*7, 23, 16+s*5, 21)
        a.line(m[3], 16+s*11, 24, 16+s*4, 27, 16, 15)
        if i >= 1:
            a.line(m[4], 16+s*10, 23, 16+s*7, 24)
    a.poly(p[1], 8, 12, 12, 5, 18, 3, 23, 10, 20, 15, 12, 15)
    a.poly(INK, 11, 11, 16, 6, 21, 11, 17, 15, 14, 15)
    a.line(p[4], 10, 11, 16, 5, 21, 10)
    a.line(m[3], 8, 12, 16, 16, 23, 12, w=2)
    a.gem(16, 16, SUN, 2+i//2)
    if i == 3:
        a.gem(16, 6, GOLD)
        a.shine(5, 17)
        a.shine(27, 17)


def special(i):
    a = Tile()
    if i in (0, 3):
        if i == 0:
            for x, y in ((11, 23), (11, 19), (11, 15)):
                a.oval(GOLD[1], x, y, 9, 4)
                a.oval(GOLD[3], x, y-2, 9, 3)
                a.line(GOLD[4], x-7, y, x-4, y+1)
        m = GOLD if i == 0 else STEEL
        x, y = (20, 13) if i == 0 else (16, 15)
        if i == 3:
            a.poly(FIRE[2], 7, 26, 11, 12, 21, 12, 25, 26, 16, 23)
        a.oval(m[1], x, y+1, 10)
        a.oval(m[3], x, y, 10)
        a.oval(m[4], x-1, y-1, 8, ring=True)
        a.oval(m[2] if i == 0 else FIRE[1], x, y, 7)
        emblem(a, "coin" if i == 0 else "blade", x, y)
        a.shine(x-6, y-6)
    elif i in (1, 2):
        if i == 2:
            for s in (-1, 1):
                a.wing(16+6*s, 14, s, GOLD, ICE)
        jewel(a, VIOLET if i == 1 else ICE, (17,2,25,10,21,24,13,29,7,19,9,8))
        a.shine(16, 14, SUN, 3)
    elif 4 <= i <= 7 or i == 9:
        scroll(a, {4: GOLD, 5:JADE, 6:VIOLET, 7:SEA, 9:FIRE}[i],
               {4:"lock", 5:"hand", 6:"x2", 7:"reset", 9:"paw"}[i])
    elif i == 8:
        a.line(GOLD[1], 4, 27, 21, 10, w=5)
        a.line(GOLD[4], 3, 26, 20, 9, w=2)
        for n in (6, 10):
            a.line(GOLD[3], n, 31-n, n+3, 34-n, w=3)
        a.oval(GOLD[1], 21, 10, 8)
        a.oval(GOLD[3], 21, 9, 7)
        a.oval(INK, 21, 9, 5)
        a.gem(21, 9, VIOLET, 4)
        a.shine(16, 5)
    elif i == 10:
        a = potion(4)
        a.gem(16, 20, VIOLET, 5)
    elif i == 11:
        jewel(a, STEEL, CUTS[7], "star")
        a.oval(GOLD[3], 16, 15, 8, ring=True)
        a.line(ICE[4], 16, 7, 8, 15, 16, 23, 24, 15, 16, 7)
    elif i == 12:
        a.rect(HIDE[1], 6, 4, 25, 28)
        a.rect(PAPER[3], 7, 22, 24, 26)
        a.rect(VIOLET[1], 6, 3, 24, 23)
        a.rect(VIOLET[2], 9, 5, 22, 21)
        a.line(GOLD[3], 10, 3, 10, 23)
        a.line(PAPER[4], 7, 24, 22, 24)
        a.gem(17, 12, GOLD, 5)
        a.rect(FIRE[2], 16, 21, 19, 29)
    elif i < 16:
        chest(a, i-13)
    else:
        cloak(a, i-16)
    return a


# The per-element tables already include the rounded bias. Keep the neutral
# reference and recovery lines separate from Unity's four integer ItemStats.
TL = [0, 15_000_000, 200_000_000, 1_000_000_000, 10_000_000_000]
ORB_TL = [0, 5_000_000, 15_000_000, 80_000_000, 200_000_000,
          1_000_000_000, 4_000_000_000, 10_000_000_000, 25_000_000_000, 50_000_000_000]
CRIT = [1, 2, 3, 4, 5, 7, 9, 11, 13, 15]
BIAS = [(-6, 0, 6, 0), (0, 6, -6, 0), (-6, 0, 0, 6), (0, -6, 6, 0), (6, 0, 0, -6)]
FIELDS = ("armor", "hp", "attack", "ki")
RARITY = ("common", "common", "rare", "epic", "legendary")
STONE_CODES = ("ho_the chien_than tinh_tu bao_ve bua_duc_lo vang tinh_nang hut_hp hut_ki "
               "phan_don suc_danh sinh_luc noi_luc phong_thu").split()
SPECIAL = [
    ("vang", "Vàng", "currency"), ("tinh_thach", "Tinh Thạch", "currency"),
    ("tinh_thach_bang", "Tinh Thạch Bang", "currency"),
    ("xu_chien_truong", "Xu Chiến Trường", "currency"),
    ("bua_giai_khoa", "Bùa Giải Khóa", "charm"), ("bua_tu_nhat", "Bùa Tự Nhặt", "charm"),
    ("bua_x2_tn", "Bùa x2 TN 1h", "charm"), ("bua_tay_diem", "Bùa Tẩy Điểm", "charm"),
    ("chia_khoa_ket_gioi", "Chìa Khóa Kết Giới", "dungeon"),
    ("khe_uoc_thu", "Khế Ước Thú", "beast"),
    ("tinh_chat_di_bien", "Tinh Chất Dị Biến", "progression"),
    ("da_quy_tac", "Đá Quy Tắc", "progression"),
    ("bi_kip_that_truyen", "Bí Kíp Thất Truyền", "progression"),
    ("ruong_chien_cong", "Rương Chiến Công", "chest"),
    ("ruong_chien_loi_pham", "Rương Chiến Lợi Phẩm Bang", "chest"),
    ("ruong_ngoc_bang", "Rương Ngọc Tinh Cầu Bang", "chest"),
    ("cai_trang_thuong", "Cải Trang Thường", "costume"),
    ("cai_trang_hiem", "Cải Trang Hiếm", "costume"),
    ("cai_trang_su_thi", "Cải Trang Sử Thi", "costume"),
    ("cai_trang_than_thoai", "Cải Trang Thần Thoại", "costume"),
]


def rows(text):
    return [[cell.strip().replace("*", "") for cell in line.strip("|").split("|")]
            for line in text.splitlines() if line.startswith("|")]


def number(cell):
    return int(re.search(r"[\d.]+", cell)[0].replace(".", ""))


def gold_list(cell):
    return [int(Decimal(val)*{"k": 1000, "M": 1000000, "": 1}[unit])
            for val, unit in re.findall(r"(\d+(?:\.\d+)?)([kM]?)", cell)]


def read_design():
    base = {}
    for cells in rows(GEAR):
        if len(cells) != 9:
            continue
        label = cells[1].split(" (")[0]
        if label not in (*TITLES, "Dòng Hồi HP", "Dòng Hồi KI"):
            continue
        if cells[0]:
            tier = number(cells[0])
        base[label, tier] = [number(cell) for cell in cells[2:]]
    assert len(base) == 30
    shop = [r for r in rows(ECON) if len(r) == 5
            and r[0].startswith(("Áo /", "Găng", "Ngọc Tinh Cầu (", "Dược Thủy"))
            and r[1].startswith(("Cấp 1 /", "Cấp 6 /"))]
    assert len(shop) == 5
    prices = [gold_list(r[2]) for r in shop]
    for r, values in zip(shop, prices):
        assert [v//5 for v in values] == gold_list(r[4])
    return base, prices


def boost(value):
    return (value*140+99)//100


def stats(field=None, value=0):
    return {key: value if field == key else 0 for key in FIELDS}


def export():
    table, prices = read_design()
    items = []

    def add(group, code, name, slot, tile, tier=None, tl=None, gold=None, crystals=None,
            element="", rarity="common", base=None, plus=None, description="", **extra):
        path = f"assets/icons/{group}/{code}.png"
        (OUT/path).parent.mkdir(exist_ok=True, parents=True)
        tile.finish().save(OUT/path)
        items.append(dict(id=10000+len(items), code=code, name=name, slot=slot, element=element,
                          rarity=rarity, iconPath=path, partId=-1, stats=base or stats(),
                          description=description or name, tier=tier, requiredTL=tl,
                          statsPlus5=plus, buyGold=gold, sellGold=gold//5 if gold else None,
                          buyTinhThach=crystals, **extra))

    for e, element in enumerate(ELEMENTS):
        for s, slot in enumerate(SLOTS):
            for i, tl in enumerate(TL):
                t = i+1
                ref, maxref, *levels = table[TITLES[s], t]
                field, amount = FIELDS[s], levels[e]
                extra = {}
                if s in (1, 3):
                    line = table["Dòng Hồi "+field.upper(), t][2+e]
                    extra["regen"] = dict(resource=field, listed=line, per10s=line//2,
                                          listedPlus5=boost(line), per10sPlus5=boost(line)/2)
                stem = f"{TITLES[s]} {SETS[e]}"
                add("equip", f"{element}_{slot}_cap{t}", stem if t == 1 else f"{stem} Cấp {t}",
                    ("body", "leg", "weapon", "leg")[s], equipment(s, e, t), t, tl,
                    prices[int(s == 2)][i], element=element, rarity=RARITY[i],
                    base=stats(field, amount), plus=stats(field, boost(amount)),
                    description=f"{TITLES[s]} hệ {LABELS[e]} cấp {t}.",
                    equipSlot=slot, biasPercent=BIAS[e][s], standardStats=stats(field, ref),
                    standardStatsPlus5=stats(field, maxref), bindOnEquip=t >= 4, **extra)

    for i, tl in enumerate(ORB_TL):
        t = i+1
        add("orbs", f"ngoc_tinh_cau_{t}", f"Ngọc Tinh Cầu Cấp {t}", "orb", orb(t), t, tl,
            (prices[2]+prices[3])[i], rarity=RARITY[i//2], plus=stats(), critPercent=CRIT[i],
            critPercentPlus5=CRIT[i]+1, bindOnEquip=t >= 6, equipSlot="orb",
            description=f"Chí mạng +{CRIT[i]}%. Dùng chung cho năm hệ.")

    gems = [r for r in rows(GEAR) if len(r) == 5 and r[0].startswith("Đá ")]
    assert len(gems) == 9
    materials = ["Đá Hộ Thể", "Đá Chiến Thần", "Đá Tinh Tú", "Đá Bảo Vệ", "Búa Đục Lỗ"]
    usages = ["Cường hóa Áo và Quần.", "Cường hóa Găng và Giày.", "Cường hóa Ngọc Tinh Cầu.",
              "Ngăn tụt cấp khi nâng lên +4 hoặc +5.", "Mở lần lượt lỗ khảm từ 1 đến 5."]
    for i, key in enumerate(STONE_CODES):
        code = key if i == 4 else "da_"+key
        if i < 5:
            add("stones", code, materials[i], "enhancement" if i < 3 else "tool", stone(i),
                gold=[15000, 15000, 15000, 150000, 300000][i], crystals={3:2, 4:15}.get(i),
                goldDailyLimit={3:5, 4:2}.get(i), description=usages[i])
        else:
            name, effect, total, title, bonus = gems[i-5]
            add("stones", code, name, "socket", stone(i), description=effect,
                setName=title, setCount=25, setTotal=total, setBonus=bonus)

    for r in rows(ECON):
        if not re.match(r"Cấp [0-9]", r[0]):
            continue
        t = number(r[0])
        if len(r) == 7:
            amount = number(r[2])
            add("consumables", f"linh_dan_{t}", f"Linh Đan Cấp {t}", "consumable", fruit(t), t,
                description=r[2], instantHp=amount, instantKi=amount, cooldownSeconds=10,
                treeStage=r[1], harvestMinutes=number(r[3]), treeCapacity=number(r[4]),
                treeUpgradeGold=number(r[5]) if t > 1 else 0,
                instantUpgradeTinhThach=number(r[6]) if t > 1 else None)
        elif len(r) == 6:
            rate = number(r[3])
            add("consumables", f"duoc_thuy_{t}", r[1], "consumable", potion(t), t,
                gold=number(r[5]), description=r[3]+" trong 10 giây.", suggestedStage=r[2],
                hpPerSecond=rate, kiPerSecond=rate, durationSeconds=10, cooldownSeconds=3,
                stacks=False)
    for i, (code, name, slot) in enumerate(SPECIAL):
        extra = {}
        if i == 16:
            extra["buyGoldRange"] = [500000, 2000000]
        if i in (5, 6, 7):
            extra["buyTinhThachRange"] = [5, 50]
        if i == 15:
            extra["orbTierRange"] = [3, 8]
        add("special", code, name, slot, special(i), tier=i-15 if i >= 16 else None,
            crystals={4:10, 17:30, 18:80, 19:200}.get(i),
            rarity=("common", "rare", "epic", "legendary")[i-16] if i >= 16 else "common",
            **extra)
    return items


CATALOG = OUT / "data/items_full_catalog.json"


def save(items):
    CATALOG.parent.mkdir(parents=True, exist_ok=True)
    catalog = {
        "items": items,
        "notes": {
            "stats": "stats = +0 theo hệ. statsPlus5 = làm tròn lên sau khi nhân 1,4 ở phẩm chất chuẩn. Không cộng thiên hướng lần hai.",
            "orb": "Chí mạng tính theo điểm phần trăm trong critPercent và critPercentPlus5.",
            "prices": "Giá bán chỉ áp dụng khi chưa khóa. Mua bằng Tinh Thạch sẽ khóa vật phẩm. null là không áp dụng hoặc chưa niêm yết.",
            "tiers": "Cấp trang bị khác độ hiếm. Ngoài Cải Trang, rarity là nhãn hiển thị đề xuất.",
            "slots": "slot theo lớp hiển thị. equipSlot theo ô chỉ số. Các vật phẩm dùng chung có element rỗng.",
            "names": "Bốn ô theo tên bộ quê trong OriginBag.Set. Từ cấp 2 ghi thêm cấp để phân biệt.",
            "sources": ["nguon-claude/trang-bi.md", "nguon-claude/kinh-te.md", "BANG_SO_LIEU_MO_RONG.md",
                        "SU_KIEN_THUONG_NHAT.md", "MODULAR_CHARACTER.md", "CUM_1.md"]
        }}
    CATALOG.write_text(json.dumps(catalog, ensure_ascii=False, indent=2)+"\n", encoding="utf-8")


BOARD_FILES = ("preview_01_trang_bi_100.png", "preview_02_ngoc_da_duoc.png", "preview_03_dac_biet.png")
BG, PANEL, MUTED, TEXT = "#0C1020", "#202B41", "#AABDD6", "#FAF4DF"


def font(size, bold=False):
    for face in (("DejaVuSans-Bold.ttf", "arialbd.ttf") if bold else ("DejaVuSans.ttf", "arial.ttf")):
        try:
            return ImageFont.truetype(face, size)
        except OSError:
            pass
    raise RuntimeError("Vietnamese labels require DejaVu Sans or Arial")


class Board:
    def __init__(self, index, width, height, title, sub):
        self.path = OUT / BOARD_FILES[index]
        self.image = Image.new("RGB", (width, height), BG)
        self.d = ImageDraw.Draw(self.image)
        self.tiles = []
        self.d.text((36, 22), "MA PHÁP HUYỄN GIỚI    /    VẬT PHẨM    +    02", font=font(15, True), fill=GOLD[3])
        self.d.text((36, 48), title, font=font(34, True), fill=TEXT)
        self.d.text((38, 100), sub, font=font(17), fill=MUTED)
        self.d.text((width-36, 49), f"0{index+1} / 03", font=font(23, True), fill=MUTED, anchor="ra")
        self.d.line((36, 137, width-36, 137), fill=STEEL[1])

    def label(self, x, y, text, width, size=18, color=TEXT):
        face = font(size, True)
        while self.d.textlength(text, font=face) > width:
            size -= 1
            face = font(size, True)
        self.d.text((x, y), text, font=face, anchor="mm", fill=color)

    def tile(self, x, y, width, item, color, label):
        self.d.rounded_rectangle((x, y, x+width-1, y+177), radius=10, fill=PANEL)
        self.d.line((x+13, y+1, x+width-14, y+1), fill=color, width=2)
        u, v = x+width//2-64, y+10
        with Image.open(OUT/item["iconPath"]) as image:
            expanded = image.resize((128, 128), NEAREST)
        self.image.paste(expanded, (u, v), expanded)
        self.tiles.append((u, v, item["code"]))
        self.label(x+width//2, y+154, label, width-14, 16)

    def save(self, pixels):
        self.image.save(self.path)
        with Image.open(self.path) as check:
            for x, y, code in self.tiles:
                expected = pixels[code].repeat(4, 0).repeat(4, 1)
                actual = np.asarray(check.crop((x, y, x+128, y+128)))
                visible = expected[:, :, 3] != 0
                assert np.array_equal(actual[visible], expected[visible, :3]), code
                assert (actual[~visible] == ImageColor.getrgb(PANEL)).all(), code
        print(self.path.name, self.image.size, len(self.tiles), "verified tiles")


def boards(items, pixels):
    b = Board(0, 1832, 2380, "Trang bị ngũ hành", "100 món   /   Mỗi hàng so sánh năm cấp của hai ô trang bị   /   Mốc Tinh Lực ghi dưới mỗi hình")
    tier_labels = ("I   ·   0 TL", "II   ·   15 triệu", "III   ·   200 triệu", "IV   ·   1 tỷ", "V   ·   10 tỷ")
    for e, title in enumerate(LABELS):
        y = 155+e*442
        color = CORES[e][3]
        b.d.text((38, y+4), f"{title.upper()}     /     {SETS[e]}", fill=color, font=font(22, True))
        for s, name in enumerate(TITLES):
            x0 = 36+(s%2)*890
            top = y+44+s//2*187
            b.d.rounded_rectangle((x0, top, x0+80, top+177), radius=8, fill=CORES[e][0])
            b.label(x0+40, top+87, name, 76, 20, CORES[e][4])
            for i in range(5):
                b.tile(x0+90+i*156, top, 148, items[20*e+5*s+i], TRIM[i+1][3], tier_labels[i])
    b.save(pixels)

    sections = [
        [("Ngọc Tinh Cầu", 10, SEA[3]), ("Cường hóa và đục lỗ", 5, SUN[3]),
         ("Đá Khảm", 9, VIOLET[3]), ("Linh Đan", 10, JADE[3]), ("Dược Thủy", 5, ICE[3])],
        [("Tiền tệ", 4, GOLD[3]), ("Bùa và dịch vụ", 4, JADE[3]),
         ("Phó bản, linh thú và đột phá", 5, SEA[3]), ("Rương thưởng", 3, FIRE[3]),
         ("Cải Trang", 4, VIOLET[3])]]
    cursor = 100
    for j, groups in enumerate(sections, 1):
        height = 180+sum(54+((n+4)//5)*188 for _, n, _ in groups)
        b = Board(j, 1296, height, "Ngọc, đá và dược phẩm" if j == 1 else "Vật phẩm đặc biệt",
                  ("39" if j == 1 else "20")+" vật phẩm   /   Biểu tượng 32 × 32 px   /   Phóng đại 4 lần")
        y = 150
        for title, n, color in groups:
            b.d.text((36, y+8), title, font=font(22, True), fill=color)
            y += 54
            for k in range(n):
                item = items[cursor]
                cursor += 1
                label = item["name"]
                if title == "Ngọc Tinh Cầu":
                    label = f"Cấp {k+1}   ·   {item['critPercent']}% chí mạng"
                b.tile(36+k%5*246, y+(k//5)*188, 238, item, color, label)
            y += ((n+4)//5)*188
        b.save(pixels)
    assert cursor == len(items)


def verify():
    items = json.loads(CATALOG.read_text(encoding="utf-8"))["items"]
    counts = Counter(i["iconPath"].split("/")[2] for i in items)
    assert counts == dict(equip=100, orbs=10, stones=14, consumables=15, special=20)
    assert {OUT/i["iconPath"] for i in items} == set((OUT/"assets/icons").rglob("*.png"))
    assert len({i["id"] for i in items}) == len({i["code"] for i in items}) == 159
    schema = (ROOT/"Assets/_Project/Scripts/Client/Characters/Modular/CharacterData.cs").read_text(encoding="utf-8")
    for model, records in [("CharacterItem", items), ("ItemStats", [i["stats"] for i in items]),
                           ("Recovery", [i["regen"] for i in items if "regen" in i])]:
        block = re.search(rf"(?:class|struct) {model}\s*{{([^}}]*)}}", schema)[1]
        block = block.split("[Serializable]", 1)[0]  # Recovery is a nested model.
        for kind, fields in re.findall(r"public (\w+) ([\w, ]+);", block):
            for key in fields.split(","):
                key = key.strip()
                expected = {"int": int, "string": str, "ItemStats": dict, "Recovery": dict}[kind]
                for row in records:
                    # Unity defaults fields that do not apply to this item category.
                    if model == "CharacterItem" and row.get(key) is None:
                        group = row["iconPath"].split("/")[2]
                        required = {
                            "equipSlot": group in ("equip", "orbs"),
                            "critPercent": group == "orbs",
                            "tier": group in ("equip", "orbs", "consumables") or row["code"].startswith("cai_trang_"),
                            "regen": row.get("equipSlot") in ("quan", "giay"),
                        }
                        if not required.get(key, True):
                            continue
                    assert type(row.get(key)) is expected, (model, key, row)
    pixels, signatures, colors = {}, set(), []
    for item in items:
        code = item["code"]
        with Image.open(OUT/item["iconPath"]) as icon:
            assert (icon.size, icon.format, icon.mode) == ((32, 32), "PNG", "RGBA"), code
            arr = np.array(icon)
        assert set(np.unique(arr[:, :, 3])) == {0, 255}, code
        mask = arr[:, :, 3] == 255
        assert mask.sum() >= 60
        # The outermost one-pixel rim must contain only the outline ink.
        inner = np.asarray(Image.fromarray(mask.astype("uint8")).filter(ImageFilter.MinFilter(3)))
        edge = mask & (inner == 0)
        assert (arr[edge, :3] == ImageColor.getrgb(INK)).all(), code
        rgb = arr[mask, :3]
        palette = set(map(tuple, rgb))
        assert len(palette) >= 6 and ImageColor.getrgb(INK) in palette, code
        colors.append(len(palette))
        assert arr.tobytes() not in signatures, code
        signatures.add(arr.tobytes())
        pixels[code] = arr
        if item["buyGold"] is not None:
            assert item["sellGold"] * 5 == item["buyGold"]
        if item["element"]:
            e = ELEMENTS.index(item["element"])
            t = item["tier"]
            for mat in (BASES[e], TRIM[t], CORES[e]):
                assert any(ImageColor.getrgb(color) in palette for color in mat), (code, mat)
    for start in range(0, 100, 5):
        areas = [np.count_nonzero(pixels[i["code"]][:, :, 3]) for i in items[start:start+5]]
        assert all(a < b for a, b in zip(areas, areas[1:])), (start, areas)
    table, prices = read_design()
    for item in items[:100]:
        e, s, t = ELEMENTS.index(item["element"]), SLOTS.index(item["equipSlot"]), item["tier"]
        ref, upgraded, *level = table[TITLES[s], t]
        assert item["requiredTL"] == TL[t-1]
        assert item["buyGold"] == prices[int(s == 2)][t-1]
        assert (ref*(100+BIAS[e][s])+50)//100 == level[e]
        assert item["stats"] == stats(FIELDS[s], level[e])
        assert item["statsPlus5"] == stats(FIELDS[s], (7*level[e]+4)//5)
        assert item["standardStatsPlus5"] == stats(FIELDS[s], upgraded)
        if s in (1, 3):
            line = table["Dòng Hồi "+FIELDS[s].upper(), t][2+e]
            assert item["regen"]["listed"] == line and item["regen"]["per10s"] == line/2
            assert item["regen"]["listedPlus5"] == (line*7+4)//5
    orbs = [r for r in rows(GEAR) if len(r) == 4 and r[0].startswith("Cấp ") and "%" in r[2]]
    assert len(orbs) == 10
    for item, row in zip(items[100:110], orbs):
        assert item["critPercent"] == float(row[2].strip("+%"))
        assert item["critPercentPlus5"] == float(row[3].strip("+%"))
        amount, unit = re.search(r"\((\d+) (TL|triệu|tỷ)", row[1]).groups()
        assert item["requiredTL"] == int(amount)*{"TL":1, "triệu":10**6, "tỷ":10**9}[unit]
    assert [i["instantHp"] for i in items[124:134]] == [500,1500,6000,15000,35000,75000,130000,220000,350000,500000]
    assert [i["hpPerSecond"] for i in items[134:139]] == [60,1000,4500,15000,45000]
    assert [i["buyGold"] for i in items[134:139]] == prices[4]
    print(dict(counts), len(signatures), "unique icons, colors", min(colors), "to", max(colors))
    print("Schema, alpha, materials, stat tables, recovery, orb and consumable checks passed")
    return items, pixels


if __name__ == "__main__":
    if not __debug__:
        raise SystemExit("Run without -O to keep verification enabled")
    save(export())
    boards(*verify())
