"""SettingsPanel.cs 와 같은 좌표·색·글꼴로 설정 화면 시안을 그린다(Unity 없이 확인용).
python settings_mockup.py <출력.png> [화면높이=1280] [bigtext=0]"""
import sys, os
from PIL import Image, ImageDraw, ImageFont
out = sys.argv[1]; H = int(sys.argv[2]) if len(sys.argv) > 2 else 1280; big = len(sys.argv) > 3 and sys.argv[3] == '1'
root = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'game-overlay', 'Assets', 'Resources')
F = lambda bold: os.path.join(root, 'Fonts', 'BlackHanSans-Regular.ttf' if bold else 'Jua-Regular.ttf')
hexc = lambda h: tuple(int(h[i:i+2], 16) for i in (0, 2, 4))
Ink, Cream, CreamDark, Teal, Off, Orange, Green, GreenDark = map(hexc, "592E12 FFF4DC E9D3A8 3DB3C7 CDBFA6 E8751A 5CC740 2F8A1E".split())
ts = 1.15 if big else 1.0
im = Image.new('RGB', (720, H))
d = ImageDraw.Draw(im)
for y in range(H):  # 임시 배경: 하늘→땅
    t = y / H
    d.line([(0, y), (720, y)], fill=(int(120 + 90 * t), int(190 - 40 * t), int(235 - 150 * t)))
ov = Image.new('RGBA', (720, H), (31, 15, 5, 140)); im.paste(ov, (0, 0), ov)
d = ImageDraw.Draw(im)
def rnd(x, y, w, h, c, r): d.rounded_rectangle([x, y, x + w, y + h], radius=min(r, h / 2, w / 2), fill=c)
def lab(x, y, w, h, text, size, color, anchor='c', bold=False):
    f = ImageFont.truetype(F(bold), int(size))
    bw = d.textlength(text, font=f); a, b = f.getmetrics()
    tx = x + (w - bw) / 2 if anchor == 'c' else (x if anchor == 'l' else x + w - bw)
    d.text((tx, y + (h - (a + b)) / 2), text, font=f, fill=color)
    return bw
def icon(name, x, y, s):
    p = os.path.join(root, 'Icons', name + '.png')
    if os.path.exists(p):
        ic = Image.open(p).convert('RGBA').resize((s, s), Image.LANCZOS); im.paste(ic, (int(x), int(y)), ic)
W, PH = 620, 850; px = (720 - W) / 2; py = max(20, (H - PH) / 2)
rnd(px, py + 10, W, PH, CreamDark, 40); rnd(px, py, W, PH, Cream, 40)
lab(px, py + 26, W, 56, "설정", 44 * ts, Ink, bold=True)
rnd(px + W - 86, py + 22, 64, 64, CreamDark, 32); lab(px + W - 86, py + 22, 64, 64, "X", 30, Ink, bold=True)
left, right, y = px + 36, px + W - 36, py + 112
def il(y, ic, text):
    tx = left
    if ic: icon(ic, left, y + 14, 60); tx = left + 74
    lab(tx, y + 14, 330, 60, text, 28 * ts, Ink, 'l', True)
def slider(y, ic, text, v):
    il(y, ic, text); tx = right - 300
    kc = tx + 22 + (210 - 44) * v  # 손잡이 중심은 게이지 안쪽만 오감
    rnd(tx, y + 36, 210, 18, CreamDark, 9); rnd(tx, y + 36, kc - tx, 18, Orange, 9)
    kx = kc - 22; rnd(kx, y + 27, 44, 44, hexc("C95E12"), 22); rnd(kx, y + 23, 44, 44, (255, 255, 255), 22)
    lab(right - 62, y + 26, 62, 38, str(round(v * 100)), 24 * ts, Ink, 'r', True)
def toggle(y, ic, text, on):
    il(y, ic, text); x0 = right - 120
    rnd(x0, y + 16, 120, 56, Teal if on else Off, 28)
    rnd(x0 + 68 if on else x0 + 4, y + 20, 48, 48, (255, 255, 255), 24)
    lab(x0 + 10 if on else x0 + 54, y + 16, 60, 56, "켬" if on else "끔", 22 * ts, (255, 255, 255) if on else Ink, bold=True)
slider(y, "set_music", "배경음악", 0.7); y += 92
slider(y, "set_sound", "효과음", 1.0); y += 92
d.rectangle([left, y - 8, right, y - 5], fill=(226, 211, 190))
toggle(y, "set_vibrate", "진동", True); y += 92
il(y, None, "화면 프레임"); sx = right - 300
rnd(sx, y + 14, 300, 58, CreamDark, 29); rnd(sx + 152, y + 18, 144, 50, Teal, 25)
lab(sx + 4, y + 18, 144, 50, "절전 30", 22 * ts, Ink); lab(sx + 152, y + 18, 144, 50, "부드럽게 60", 22 * ts, (255, 255, 255)); y += 92
toggle(y, None, "글자 크게", big); y += 92
toggle(y, None, "흔들림, 번쩍임 줄이기", False); y += 92
ry = py + PH - 140
rnd(left, ry + 6, 190, 76, hexc("B9A988"), 38); rnd(left, ry, 190, 76, Off, 38); lab(left, ry, 190, 76, "처음 값으로", 22 * ts, Ink)
okw = right - left - 206
rnd(left + 206, ry + 6, okw, 76, GreenDark, 38); rnd(left + 206, ry, okw, 76, Green, 38); lab(left + 206, ry, okw, 76, "확인", 32 * ts, (255, 255, 255), bold=True)
lab(px, py + PH - 52, W - 36, 44, "v1.0.0", 18, (172, 150, 136), 'r')
bw_ = lab(left - 8, py + PH - 54, 260, 46, "만든 사람들, 라이선스", 20 * ts, Teal, 'l', True)
d.rounded_rectangle([left, py + PH - 18, left + 206 * ts, py + PH - 15], radius=1, fill=Teal)
im.save(out)
print(out, im.size, "panel bottom", py + PH, "rows end", y)
