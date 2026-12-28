# -*- coding: utf-8 -*-
import math, copy
from fontTools.ttLib import TTFont
from fontTools.pens.ttGlyphPen import TTGlyphPen
from fontTools.pens.transformPen import TransformPen

T = 70; R = 85; RI = 15
f = TTFont('FontWork/Jupiter/Jupiter_original.ttf')
glyf = f['glyf']; hmtx = f['hmtx']
gs0 = f.getGlyphSet()
NEW = {}   # name -> (cp, adv, glyph)

def rounded_poly(pen, pts, rad):
    n = len(pts); first = True
    for i in range(n):
        p = pts[i]; rr = rad[i]
        if rr <= 0:
            if first: pen.moveTo(p); first = False
            else: pen.lineTo(p)
            continue
        prev = pts[i - 1]; nxt = pts[(i + 1) % n]
        def unit(vx, vy):
            l = math.hypot(vx, vy); return vx / l, vy / l
        ux, uy = unit(prev[0] - p[0], prev[1] - p[1])
        vx, vy = unit(nxt[0] - p[0], nxt[1] - p[1])
        a = (p[0] + ux * rr, p[1] + uy * rr)
        b = (p[0] + vx * rr, p[1] + vy * rr)
        if first: pen.moveTo(a); first = False
        else: pen.lineTo(a)
        if rr >= 40:
            ax, ay = a[0] - p[0], a[1] - p[1]
            bx, by = b[0] - p[0], b[1] - p[1]
            pen.qCurveTo((p[0] + ax * 0.576, p[1] + ay * 0.576),
                         (p[0] + (ax + bx) * 0.294, p[1] + (ay + by) * 0.294))
            pen.qCurveTo((p[0] + bx * 0.576, p[1] + by * 0.576), b)
        else:
            pen.qCurveTo(p, b)
    pen.closePath()

def rect(pen, x0, y0, x1, y1):
    rounded_poly(pen, [(x0, y1), (x1, y1), (x1, y0), (x0, y0)], [0, 0, 0, 0])

def poly(pen, pts, rad=None):
    rounded_poly(pen, pts, rad or [0] * len(pts))

def frame(pen, x0, y0, x1, y1, t=T, rad=(R, R, R, R), ri=RI, hole=True):
    rounded_poly(pen, [(x0, y1), (x1, y1), (x1, y0), (x0, y0)], list(rad))
    if hole:
        tl, tr, br, bl = rad
        hr = [ri if bl > 0 else 0, ri if br > 0 else 0, ri if tr > 0 else 0, ri if tl > 0 else 0]
        rounded_poly(pen, [(x0 + t, y0 + t), (x1 - t, y0 + t), (x1 - t, y1 - t), (x0 + t, y1 - t)], hr)

def open_c(pen, W, H, t=T, rad=R, ri=RI, mirror=False):
    pts = [(0, H), (W, H), (W, H - t), (t, H - t), (t, t), (W, t), (W, 0), (0, 0)]
    rads = [rad, 0, 0, ri, ri, 0, 0, rad]
    if mirror:
        pts = [(W - x, y) for x, y in pts][::-1]
        rads = rads[::-1]
    rounded_poly(pen, pts, rads)

def breve(pen, cx, top, w=230, th=60, sag=30):
    l = cx - w / 2.0; r = cx + w / 2.0; bot = top - th - sag
    pen.moveTo((l, top)); pen.lineTo((r, top)); pen.lineTo((r, top - th))
    pen.qCurveTo((r - 18, bot), (cx + w * 0.14, bot)); pen.lineTo((cx - w * 0.14, bot))
    pen.qCurveTo((l + 18, bot), (l, top - th)); pen.closePath()

def dots(pen, xs, y0, size=70):
    for x in xs:
        rect(pen, x - size / 2.0, y0, x + size / 2.0, y0 + size)

def pen_of():
    return TTGlyphPen(None)

def finish(pen):
    g = pen.glyph()
    return g

def add(name, cp, adv, pen):
    NEW[name] = (cp, adv, pen.glyph())

def copy_src(name, cp, adv, src):
    NEW[name] = (cp, adv, copy.deepcopy(glyf[src]))

def xform(pen, src, m, lsb=0):
    gs0[src].draw(TransformPen(pen, m))

def add_xform(name, cp, adv, src, m):
    p = pen_of(); xform(p, src, m); add(name, cp, adv, p)
