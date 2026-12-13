"""LoadingScreen.cs / MissionUi.cs 와 같은 좌표·색·글꼴로 화면 시안을 그린다(Unity 없이 확인용).
python screens_mockup.py <출력폴더> [화면높이=1280] [노치높이(720 기준)=0]
만드는 것: loading.png(불러오는 중 62%), start.png(눌러서 시작), missions.png(카드 3종 + 알림), chest.png(상자 열림)"""
import math
import os
import sys

from PIL import Image, ImageDraw, ImageFont

out = sys.argv[1]
H = int(sys.argv[2]) if len(sys.argv) > 2 else 1280
TOP = float(sys.argv[3]) if len(sys.argv) > 3 else 0.0
BOTTOM = 0.0
os.makedirs(out, exist_ok=True)
root = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'game-overlay', 'Assets', 'Resources')
hexc = lambda h: tuple(int(h[i:i + 2], 16) for i in (0, 2, 4))
C = {k: hexc(v) for k, v in dict(Ink="592E12", Cream="FFF4DC", CreamDark="E9D3A8", Teal="3DB3C7", Orange="E8751A",
                                  OrangeDark="C95E12", Green="5CC740", GreenDark="2F8A1E", Sky="4FB3E8", Gold="F2C14E",
                                  Stone="B9AD96", StoneDark="857A66").items()}


def font(bold, size):
    return ImageFont.truetype(os.path.join(root, 'Fonts', 'BlackHanSans-Regular.ttf' if bold else 'Jua-Regular.ttf'), int(size))


class Canvas:
    def __init__(self, base=None):
        self.im = base.copy() if base else Image.new('RGBA', (720, H), (0, 0, 0, 255))
        self.d = ImageDraw.Draw(self.im)

    def rnd(self, x, y, w, h, c, r):
        self.d.rounded_rectangle([x, y, x + w, y + h], radius=min(r, h / 2, w / 2), fill=c)

    def slab(self, x, y, w, h, top, under, r, depth=6):
        self.rnd(x, y + depth, w, h, under, r)
        self.rnd(x, y, w, h, top, r)

    def label(self, x, y, w, h, text, size, color, anchor='c', bold=False):
        f = font(bold, size)
        bw = self.d.textlength(text, font=f)
        a, b = f.getmetrics()
        tx = x + (w - bw) / 2 if anchor == 'c' else (x if anchor == 'l' else x + w - bw)
        self.d.text((tx, y + (h - (a + b)) / 2), text, font=f, fill=color)
        return bw

    def shadow(self, x, y, w, h, text, size, color, bold=True, off=4):
        self.label(x, y + off, w, h, text, size, C['Ink'], bold=bold)
        self.label(x, y, w, h, text, size, color, bold=bold)

    def tex(self, path, x, y, w, h, rot=0, tint=None, alpha=1.0):
        p = os.path.join(root, path + '.png')
        if not os.path.exists(p):
            return
        t = Image.open(p).convert('RGBA')
        s = min(w / t.width, h / t.height)  # ScaleToFit
        t = t.resize((max(1, int(t.width * s)), max(1, int(t.height * s))), Image.LANCZOS)
        if tint or alpha < 1:
            r, g, b, a = t.split()
            if tint:
                r, g, b = (Image.new('L', t.size, v) for v in tint)
            a = a.point(lambda v: int(v * alpha))
            t = Image.merge('RGBA', (r, g, b, a))
        if rot:
            t = t.rotate(-rot, resample=Image.BICUBIC, expand=True)
        self.im.alpha_composite(t, (int(x + w / 2 - t.width / 2), int(y + h / 2 - t.height / 2)))

    def bar(self, x, y, w, h, t, back, fill):
        self.rnd(x, y, w, h, back, h / 2)
        if t > 0:
            self.rnd(x, y, max(h, w * t), h, fill, h / 2)


def sky_bg():
    c = Canvas()
    top, bot = hexc("BFE8FA"), C['Sky']
    for y in range(H):
        k = y / H
        c.d.line([(0, y), (720, y)], fill=tuple(int(top[i] + (bot[i] - top[i]) * k) for i in range(3)))
    for i in range(4):  # 구름(t=0 위치)
        x = (i * 290.0) % (720 + 360) - 300
        y = TOP + 330 + i * 120 + (i % 2) * 30
        w = 260 - i * 35
        c.tex('Title/title_cloud', x, y, w, w * 0.5, alpha=0.95 - i * 0.1)
    c.tex('Title/title_ground', 0, H - 360, 720, 360)
    return c


def title_common(c):
    groundH = 360
    manY = TOP + 470 + ((H - groundH - 60) - (TOP + 470)) * 0.5
    c.tex('Title/title_man', 360 - 180, manY - 180, 360, 360)
    c.tex('Title/title_logo', 40, TOP + 60, 640, 400)


def tip(c):
    pill = Image.new('RGBA', (720, H), (0, 0, 0, 0))
    ImageDraw.Draw(pill).rounded_rectangle([40, H - BOTTOM - 72, 680, H - BOTTOM - 28], radius=22, fill=(89, 46, 18, 115))
    c.im.alpha_composite(pill)
    c.shadow(20, H - BOTTOM - 70, 680, 40, "초록 칸에서 손을 떼면 더 멀리 날아가요", 24, C['Cream'], bold=False, off=3)


def loading(p=0.62):
    c = sky_bg()
    title_common(c)
    baseY = H - BOTTOM - 170
    bx, bw, bh = 130, 460, 30
    c.rnd(bx - 6, baseY - 6 + 5, bw + 12, bh + 12, C['StoneDark'], 21)
    c.rnd(bx - 6, baseY - 6, bw + 12, bh + 12, C['Stone'], 21)
    c.bar(bx, baseY, bw, bh, p, C['CreamDark'], C['Orange'])
    cx = bx + max(bh, bw * p) - 4
    c.tex('Icons/coin', cx - 26, baseY + bh / 2 - 26, 52, 52, rot=p * 720)
    c.shadow(0, baseY + 44, 720, 44, f"불러오는 중 {round(p * 100)}%", 26, (255, 255, 255), bold=False, off=3)
    tip(c)
    return c


def start():
    c = sky_bg()
    title_common(c)
    baseY = H - BOTTOM - 170
    c.slab(110, baseY - 20, 500, 92, C['Green'], C['GreenDark'], 46, 7)
    c.label(110, baseY - 20, 500, 92, "눌러서 시작!", 38, (255, 255, 255), bold=True)
    tip(c)
    return c


def card(c, x, y, icon, title, cur, goal, unit, reward, done, claimed):
    w, h = 640, 132
    claimable = done and not claimed
    c.slab(x, y, w, h, C['CreamDark'] if claimed else C['Cream'], C['GreenDark'] if claimable else C['CreamDark'], 28, 7)
    if claimable:
        c.rnd(x - 4, y - 4, w + 8, h + 8, C['Green'], 32)
        c.rnd(x, y, w, h, C['Cream'], 28)
    pad = 18
    s = h - 2 * pad
    c.rnd(x + pad, y + pad, s, s, (226, 240, 213) if done else (225, 238, 233), 22)
    c.tex('Icons/' + icon, x + pad + 6, y + pad + 6, s - 12, s - 12)
    if done:
        c.tex('Icons/check', x + pad + s - 40, y + pad + s - 40, 46, 46)
    tx = x + pad + s + 18
    right = x + w - pad
    btnW = 150
    textRight = right - btnW - 14
    c.label(tx, y + pad - 4, textRight - tx, 44, title, 27, C['Ink'], 'l', True)
    t = min(cur, goal) / goal
    by = y + h / 2 + 6
    c.bar(tx, by, textRight - tx, 20, t, C['CreamDark'], C['Green'] if done else C['Teal'])
    c.label(tx, by + 22, textRight - tx, 30, f"{min(cur, goal):,} / {goal:,}{unit}", 21, (120, 95, 80), 'l')
    sx, sy = right - btnW, y + (h - 76) / 2
    if claimable:
        c.slab(sx, sy, btnW, 76, C['Green'], C['GreenDark'], 38, 6)
        c.label(sx, sy, btnW, 76, "받기", 30, (255, 255, 255), bold=True)
    elif claimed:
        c.label(sx, sy, btnW, 76, "받음", 26, C['StoneDark'], bold=True)
    else:
        c.tex('Icons/coin', sx + 4, sy + 12, 52, 52)
        c.label(sx + 60, sy, btnW - 60, 76, f"+{reward:,}", 30, C['OrangeDark'], 'l', True)


def missions():
    c = Canvas(Image.new('RGBA', (720, H), (0, 0, 0, 255)))
    for y in range(H):  # 임시 배경
        k = y / H
        c.d.line([(0, y), (720, y)], fill=(int(120 + 90 * k), int(190 - 40 * k), int(235 - 150 * k)))
    c.shadow(0, TOP + 200, 720, 60, "미션", 44, (255, 255, 255))
    y = TOP + 290
    card(c, 40, y, 'm_roll', "한 번에 580m 구르기", 580, 580, "m", 120, True, False)
    card(c, 40, y + 160, 'm_far', "모두 합쳐 1,750m 구르기", 1240, 1750, "m", 200, False, False)
    card(c, 40, y + 320, 'm_tap', "구르며 버둥 8번 하기", 8, 8, "번", 80, True, True)
    # 알림(다 내려온 상태)
    r = (60, TOP + 24, 600, 110)
    c.slab(*r, C['Cream'], C['GreenDark'], 30, 7)
    c.rnd(r[0], r[1], 14, r[3], C['Green'], 7)
    c.tex('Icons/m_roll', r[0] + 28, r[1] + 15, 80, 80)
    c.tex('Icons/check', r[0] + 78, r[1] + 58, 40, 40)
    c.label(r[0] + 128, r[1] + 14, r[2] - 150, 44, "미션 완료!", 30, C['GreenDark'], 'l', True)
    c.label(r[0] + 128, r[1] + 56, r[2] - 150, 40, "한 번에 580m 구르기", 24, C['Ink'], 'l')
    return c


def chest():
    c = missions()
    ov = Image.new('RGBA', (720, H), (31, 15, 5, 178))
    c.im.alpha_composite(ov)
    cx, cy = 360, H * 0.42
    n = 560
    lay = Image.new('RGBA', (n, n), (0, 0, 0, 0))
    px = lay.load()
    for y in range(n):  # UiDraw.Rays(금빛 0.55) + UiDraw.Glow(0.75배, 0.9)
        for x in range(n):
            dx, dy = (x + .5) / n * 2 - 1, (y + .5) / n * 2 - 1
            d = math.hypot(dx, dy)
            ray = max(0.0, min(1.0, (math.cos(math.atan2(dy, dx) * 12 + 0.3) - 0.35) / 0.65)) * max(0.0, 1 - d) * 0.55
            d2 = d / 0.75
            gl = max(0.0, 1 - d2) ** 2 * 0.9
            a = gl + ray * (1 - gl)
            if a > 0:
                col = [int((255 * gl + v * ray * (1 - gl)) / a) for v in (255, 230, 128)]
                px[x, y] = (*col, int(a * 255))
    c.im.alpha_composite(lay, (int(cx - n / 2), int(cy - n / 2)))
    for i in range(10):  # 반짝이(o=0.35초쯤)
        a = math.radians(i * 36)
        d = (1 - (1 - 0.5) ** 3) * (170 + (i % 3) * 40)
        c.tex('Particles/star_06', cx + math.cos(a) * d - 22, cy + math.sin(a) * d - 22, 44, 44, tint=(255, 235, 140))
    c.tex('Icons/chest_open', cx - 160, cy - 160, 320, 320)
    ly = cy + 175
    c.tex('Icons/coin', 250, ly + 10, 60, 60)
    c.shadow(300, ly, 160, 80, "+120", 52, C['Gold'], off=5)
    by = H - BOTTOM - 220
    c.slab(170, by, 380, 96, C['Green'], C['GreenDark'], 48, 6)
    c.label(170, by, 380, 96, "받기", 38, (255, 255, 255), bold=True)
    return c


for name, fn in (("loading", loading), ("start", start), ("missions", missions), ("chest", chest)):
    p = os.path.join(out, name + ".png")
    fn().im.convert('RGB').save(p)
    print(p)
