# -*- coding: utf-8 -*-
import jb_lib
from jb_lib import *
import jb_caps, jb_low

# ---------- extras ----------
# percent: map existing glyph
# guillemets
sx, sy, ty = 0.625, 200 / 420.0, 60
p = pen_of(); xform(p, 'less', (sx, 0, 0, sy, 0, ty)); xform(p, 'less', (sx, 0, 0, sy, 250, ty))
add('uni00AB', 0xAB, 550, p)
p = pen_of(); xform(p, 'greater', (sx, 0, 0, sy, 20, ty)); xform(p, 'greater', (sx, 0, 0, sy, 270, ty))
add('uni00BB', 0xBB, 560, p)
# dashes, minus
p = pen_of(); rect(p, 0, 175, 1000, 245); add('uni2014', 0x2014, 1000, p)
p = pen_of(); rect(p, 50, 175, 570, 245); add('uni2013', 0x2013, 620, p)
p = pen_of(); rect(p, 0, 175, 369, 245); add('uni2212', 0x2212, 420, p)
# ellipsis
p = pen_of()
for x in (0, 200, 400):
    rect(p, x, 0, x + 70, 70)
add('uni2026', 0x2026, 520, p)
# ruble
p = pen_of(); xform(p, 'P', (1, 0, 0, 1, 0, 0)); rect(p, 0, 50, 400, 120); add('uni20BD', 0x20BD, 520, p)
# bullet
p = pen_of(); rect(p, 140, 140, 280, 280); add('uni2022', 0x2022, 420, p)
# multiply sign
p = pen_of(); c = (210.0, 210.0); a = 165.0; b = 35.0
u = (0.70710678, 0.70710678); v = (0.70710678, -0.70710678)
pts = []
for da, db in ((1, 0), (1, 0)):
    pass
raw = []
for sa in (-1, 1):
    for sb in (-1, 1):
        raw.append((c[0] + sa * a * u[0] + sb * b * v[0], c[1] + sa * a * u[1] + sb * b * v[1]))
        raw.append((c[0] + sa * a * v[0] + sb * b * u[0], c[1] + sa * a * v[1] + sb * b * u[1]))
raw.sort(key=lambda q: math.atan2(q[1] - c[1], q[0] - c[0]), reverse=True)
poly(p, raw); add('uni00D7', 0xD7, 420, p)
# numero
p = pen_of(); xform(p, 'N', (470 / 520.0, 0, 0, 1, 0, 0))
frame(p, 520, 260, 680, 390, t=30, rad=(45, 45, 45, 45), ri=12)
rect(p, 505, 215, 700, 255)
add('uni2116', 0x2116, 760, p)
# degree sign
p = pen_of(); frame(p, 75, 200, 295, 420, t=64, rad=(75, 75, 75, 75), ri=12)
add('uni00B0', 0xB0, 370, p)
# middle dot
p = pen_of(); rect(p, 50, 175, 120, 245); add('uni00B7', 0xB7, 170, p)
# right arrow: планка + чистый шеврон (без вырожденных дублей точек из greater)
p = pen_of(); rect(p, 0, 175, 410, 245)
poly(p, [(270, 350), (485, 236), (485, 184), (270, 70), (270, 117), (434, 210), (270, 303)],
     [0, 12, 12, 0, 0, RI, 0])
add('uni2192', 0x2192, 520, p)

# ---------- apply ----------
order = f.getGlyphOrder()
new_names = [n for n in NEW.keys() if n not in order]
f.setGlyphOrder(order + new_names)
newmap = {}
for name, (cp, adv, g) in NEW.items():
    glyf[name] = g
    g.expand(glyf)
    g.recalcBounds(glyf)
    hmtx[name] = (adv, g.xMin if g.numberOfContours > 0 else 0)
    if cp:
        newmap[cp] = name
newmap[0x25] = 'percent'
for t in f['cmap'].tables:
    if t.format == 4:
        t.cmap.update(newmap)
mp = f['maxp']; mp.numGlyphs = len(f.getGlyphOrder())
for name, (cp, adv, g) in NEW.items():
    if g.numberOfContours > 0:
        mp.maxPoints = max(mp.maxPoints, len(g.coordinates))
        mp.maxContours = max(mp.maxContours, g.numberOfContours)
hh = f['hhea']; advmax = 0; mlsb = 0; mrsb = 0; xme = 0
for gn, g in glyf.glyphs.items():
    g.expand(glyf)
    adv, lsb = hmtx[gn]
    advmax = max(advmax, adv)
    mlsb = min(mlsb, lsb)
    if g.numberOfContours > 0:
        mrsb = min(mrsb, adv - g.xMax)
        xme = max(xme, lsb + (g.xMax - g.xMin))
hh.advanceWidthMax = advmax; hh.minLeftSideBearing = mlsb; hh.minRightSideBearing = mrsb; hh.xMaxExtent = xme
os2 = f['OS/2']; os2.usWinAscent = 640; os2.sCapHeight = 420; os2.sxHeight = 320
os2.ulUnicodeRange1 |= (1 << 1) | (1 << 9); os2.ulUnicodeRange2 |= (1 << 5)
os2.ulCodePageRange1 |= (1 << 2)
os2.usFirstCharIndex = 0x20; os2.usLastCharIndex = 0xFB02
for tag in ('hdmx', 'LTSH', 'VDMX'):
    if tag in f:
        del f[tag]
f.save('FontWork/Jupiter/Jupiter_Cyrillic.ttf')
print('total glyphs:', len(f.getGlyphOrder()), 'new:', len(NEW))
