#!/usr/bin/env python3
"""Spool's icon: a spool of silk, put together from the game's own drawings.

  make_icon.py <dataset dir> <out.png> [white|red]

Sprites (from the extracted game art, not shipped in the repo):
  all__Spool_Upgrade_UI0012.png             the silk spool as the HUD draws it
  achievement_icons_hornet__spool_first__2  the game's achievement frame
Only this is changed: the spool's core is relit from bare (dark) to wound with silk (white) and drawn out
sideways into a full bundle, and the frame's glow is made silk white. The lines of the winding follow the
paths of the game's own lines, taken from one half of the core so that they all run the same way, and are
redrawn thin and grey: the shadow between two turns of thread. No line in it is placed by hand.
"""
import sys
import numpy as np
from PIL import Image, ImageFilter

src, out = sys.argv[1], sys.argv[2]
tone = sys.argv[3] if len(sys.argv) > 3 else "white"
S = 4                      # work at 4x the achievement icon's 268 px, then reduce to 256
N = 268 * S


def smooth(a, b, x):
    t = np.clip((x - a) / (b - a), 0, 1)
    return t * t * (3 - 2 * t)


# --- the spool, core relit as silk --------------------------------------------------------------------------
spool = np.asarray(Image.open(f"{src}/all__Spool_Upgrade_UI0012.png").convert("RGBA")).astype(np.float32) / 255
h, w = spool.shape[:2]
lum = spool[..., :3].max(axis=2)
alpha = spool[..., 3]
ys = np.arange(h, dtype=np.float32)[:, None]
xs = np.arange(w, dtype=np.float32)[None, :]
# Rows that hold only the core; fades out under the end caps so their shadow stays.
rows = smooth(101, 112, ys) * (1 - smooth(219, 230, ys))
# The sprite is one half mirrored with a black seam down the middle (columns 94-104): bridge it, so that the
# two halves of the winding meet as one bundle.
left, right = lum[:, 93:94], lum[:, 105:106]
t = (np.arange(94, 105, dtype=np.float32)[None, :] - 93) / 12
lum = lum.copy()
lum[:, 94:105] = left * (1 - t) + right * t


def blur(a, sigma):
    # Pillow blurs 8-bit images only; 16 bits of range through two passes would be overkill for a shading map.
    img = Image.fromarray((np.clip(a, 0, 1) * 255).astype(np.uint8), "L").filter(ImageFilter.GaussianBlur(sigma))
    return np.asarray(img).astype(np.float32) / 255


# The core is drawn bare: dark, darker still on its right half. Divide the shading out, which leaves the game's
# ink lines (the winding) on an even ground, then light that ground as white silk on a round core.
shade = np.maximum(blur(lum * alpha, 6) / np.maximum(blur(alpha, 6), 1e-3), 0.035)
line = smooth(0.26, 0.80, lum / shade)                      # 0 on an ink line, 1 on the ground
cx = (w - 1) / 2
tint = np.array([0.985, 0.99, 1.0], dtype=np.float32)       # silk is white, a touch cool

# A full spool: the winding is drawn out sideways to a thick bundle, nearly as wide as the end caps. Only its
# width changes, so there are as many turns as the game drew and their lines keep their weight.
K = 4                                # work at 4x the sprite, so that the new edges come out smooth
TOP, BOTTOM = 106.0, 224.0           # the rows the bundle takes: from under one cap to the other
WAIST, FLARE = 80.0, 4.6             # half width in the middle, and how much wider it is at the ends
OUTLINE, CORNER = 2.0, 9.0           # outline and corner radius, in sprite pixels
LINE = 2.2                           # width of a line of the winding, in sprite pixels
THREAD = 0.50                        # grey of those lines: the shadow between two turns, not ink
H, W = h * K, w * K
Y = (np.arange(H, dtype=np.float32)[:, None] + 0.5) / K - 0.5
X = (np.arange(W, dtype=np.float32)[None, :] + 0.5) / K - 0.5
yc, hh = (TOP + BOTTOM) / 2, (BOTTOM - TOP) / 2
half = WAIST + FLARE * np.clip((Y - yc) / hh, -1, 1) ** 2
# Distance to the bundle's edge (a box with rounded corners; negative inside).
qx, qy = np.abs(X - cx) - half + CORNER, np.abs(Y - yc) - hh + CORNER
dist = np.hypot(np.maximum(qx, 0), np.maximum(qy, 0)) + np.minimum(np.maximum(qx, qy), 0) - CORNER

# Where each pixel of the bundle takes its winding from. The drawn core is one half mirrored, which gives a
# "V" of lines, and its right half is shaded so dark that the lines drown in it. A real spool is wound one
# way: so the whole bundle is taken from the left half, edge to seam, and its lines run across, falling
# slightly to the right. The rows next to the caps are in their shadow in the drawing, so the bundle is filled
# from the clear rows between them.
CLEAR_TOP, CLEAR_BOTTOM, SEAM = 113.0, 217.0, 93.0
sy = CLEAR_TOP + (Y[:, 0] - TOP) / (BOTTOM - TOP) * (CLEAR_BOTTOM - CLEAR_TOP)
y0 = np.clip(np.floor(sy).astype(int), 0, h - 2)
fy = np.clip(sy - y0, 0, 1)[:, None]
solid = alpha > 0.5
first = np.argmax(solid, axis=1).astype(np.float32) + OUTLINE + 1
u = np.clip((X - cx) / (half - OUTLINE) / 2 + 0.5, 0, 1)      # 0 at the bundle's left edge, 1 at its right


def sample(rows):
    sx = first[rows][:, None] + u * (SEAM - first[rows])[:, None]
    x0 = np.clip(np.floor(sx).astype(int), 0, w - 2)
    fx = sx - x0
    r2 = np.broadcast_to(rows[:, None], sx.shape)
    return line[r2, x0] * (1 - fx) + line[r2, x0 + 1] * fx


wound = sample(y0) * (1 - fy) + sample(y0 + 1) * fy
# The game's lines swell towards the seam. Thread has one thickness: keep each line's path (its middle, column
# by column) and give it the same width from end to end.
drawn = wound < 0.55
rows_i = np.arange(H, dtype=np.int32)[:, None]
blank = np.zeros((1, W), dtype=bool)
starts = drawn & ~np.vstack([blank, drawn[:-1]])
ends = drawn & ~np.vstack([drawn[1:], blank])
top = np.maximum.accumulate(np.where(starts, rows_i, 0), axis=0)
bottom = np.minimum.accumulate(np.where(ends, rows_i, H)[::-1], axis=0)[::-1]
off = np.abs(rows_i - (top + bottom) / 2)
wound = np.where(drawn, np.clip(off - LINE * K / 2 + 0.5, 0, 1), 1.0).astype(np.float32)
roundness = 1.0 - 0.11 * np.clip(np.abs(X - (cx - 10)) / (WAIST + FLARE), 0, 1) ** 2
under_caps = 0.86 + 0.14 * smooth(0.0, 7.0, hh - np.abs(Y - yc))   # the caps shade the bundle's ends
silk = ((THREAD + (1 - THREAD) * wound) * roundness * under_caps)[..., None] * tint

big = np.asarray(Image.fromarray((np.clip(spool, 0, 1) * 255).astype(np.uint8), "RGBA").resize((W, H), Image.LANCZOS))
big = big.astype(np.float32) / 255
inside = (dist <= -OUTLINE)[..., None]
edge = ((dist <= 0) & (dist > -OUTLINE))[..., None]
ink = np.array([0.20, 0.21, 0.23], dtype=np.float32)       # a dark grey edge: black would read as a frame
rgb = np.where(inside, silk, np.where(edge, ink, big[..., :3]))
a4 = np.where(dist <= 0, 1.0, big[..., 3])
spool_img = Image.fromarray((np.clip(np.dstack([rgb, a4]), 0, 1) * 255).astype(np.uint8), "RGBA")
sh = int(N * 0.80)
sw = round(w * sh / h)
spool_img = spool_img.resize((sw, sh), Image.LANCZOS)
ox, oy = (N - sw) // 2, (N - sh) // 2

# --- the frame ----------------------------------------------------------------------------------------------
ach = Image.open(f"{src}/achievement_icons_hornet__spool_first__2.png").convert("RGB").resize((N, N), Image.LANCZOS)
ach = np.asarray(ach).astype(np.float32) / 255
if tone == "white":
    g = ach.max(axis=2)
    ach = g[..., None] * tint
# Inside the frame the achievement's own spool is taken out: a squircle the frame's inner edge follows.
c = (np.arange(N, dtype=np.float32) - (N - 1) / 2) / (N / 2)
X, Y = np.meshgrid(c, c)
r = (np.abs(X) ** 2.6 + np.abs(Y) ** 2.6) ** (1 / 2.6)
inside = 1 - smooth(0.74, 0.90, r)

# What goes there instead: near black with the silk's glow around the spool.
alpha = Image.new("L", (N, N), 0)
alpha.paste(spool_img.split()[3], (ox, oy))
near = np.asarray(alpha.filter(ImageFilter.GaussianBlur(N * 0.030))).astype(np.float32) / 255
far = np.asarray(alpha.filter(ImageFilter.GaussianBlur(N * 0.085))).astype(np.float32) / 255
glow = np.clip(0.55 * near + 0.50 * far, 0, 1)
colour = tint if tone == "white" else np.array([1.0, 0.55, 0.55], dtype=np.float32)
base = np.array([0.030, 0.030, 0.036], dtype=np.float32)
# The achievement icons are lit from the middle and fall off to black at the frame.
pool = (1 - smooth(0.0, 0.88, r)) ** 1.5
light = np.clip(glow * (0.62 if tone == "white" else 0.75) + pool * (0.17 if tone == "white" else 0.34), 0, 1)
centre = base + light[..., None] * colour
canvas = ach * (1 - inside[..., None]) + centre * inside[..., None]

img = Image.fromarray((np.clip(canvas, 0, 1) * 255).astype(np.uint8), "RGB").convert("RGBA")
img.alpha_composite(spool_img, (ox, oy))
img.convert("RGB").resize((256, 256), Image.LANCZOS).save(out, optimize=True)
