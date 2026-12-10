"""python -I tools/make_icon.py: draws release/icon.png (256x256): a research flask with three upgrade chevrons rising in
it, in the game's terminal orange on a dark background. Our own art, no game assets; no people (gender neutral)."""
import os
from PIL import Image, ImageDraw, ImageFilter

R = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
S = 4 * 256
ORANGE = (255, 107, 0)
DARK = (8, 9, 11)


def flask(d, width, colour):
    neck_l, neck_r = S * 0.40, S * 0.60
    top, shoulder = S * 0.12, S * 0.40
    base_l, base_r, bottom = S * 0.17, S * 0.83, S * 0.88
    pts = [(neck_l, top), (neck_l, shoulder), (base_l, bottom), (base_r, bottom), (neck_r, shoulder), (neck_r, top)]
    d.line(pts, fill=colour, width=width, joint="curve")
    d.line([(neck_l - S * 0.05, top), (neck_r + S * 0.05, top)], fill=colour, width=width)


def chevrons(d, width, colour):
    for i, y in enumerate((0.80, 0.68, 0.56)):
        cy, h, w = S * y, S * 0.08, S * (0.20 - 0.03 * i)
        d.line([(S / 2 - w, cy), (S / 2, cy - h), (S / 2 + w, cy)], fill=colour, width=width, joint="curve")


img = Image.new("RGB", (S, S), DARK)
glow = Image.new("RGB", (S, S), (0, 0, 0))
gd = ImageDraw.Draw(glow)
flask(gd, int(S * 0.06), ORANGE)
chevrons(gd, int(S * 0.07), ORANGE)
glow = glow.filter(ImageFilter.GaussianBlur(S // 28))
img = Image.blend(img, glow, 0.55)
d = ImageDraw.Draw(img)
flask(d, int(S * 0.03), ORANGE)
chevrons(d, int(S * 0.04), (255, 170, 90))
img = img.resize((256, 256), Image.LANCZOS)
os.makedirs(os.path.join(R, "release"), exist_ok=True)
img.save(os.path.join(R, "release", "icon.png"))
print("release/icon.png")
