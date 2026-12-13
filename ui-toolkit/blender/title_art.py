"""시작(로딩) 화면 그림을 점토 느낌으로 만든다. 투명 배경 PNG.

PC(Blender 5.3):
  "C:/Program Files/Blender Foundation/Blender 5.3/blender.exe" -b --factory-startup -P title_art.py -- <출력폴더> [이름 ...]
파이썬 bpy 모듈:
  python title_art.py <출력폴더> [이름 ...]

이름: title_logo(제목 글자), title_man(날아가는 원시인), title_ground(언덕), title_cloud(구름), coin(돌 돈), chest_open(열린 상자)
clay_icons.py 의 장면·재질 도우미를 그대로 쓴다(같은 폴더에 있어야 함).
"""
import math
import os
import sys

argv = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else sys.argv[1:]
OUT = os.path.abspath(argv[0] if argv else "title_out")
ONLY = set(argv[1:])
HERE = os.path.dirname(os.path.abspath(__file__))
FONT = os.path.join(HERE, "..", "game-overlay", "Assets", "Resources", "Fonts", "BlackHanSans-Regular.ttf")

# clay_icons.py 의 도우미만 가져온다(그 파일 끝의 렌더 반복은 건너뜀)
sys.argv = [sys.argv[0], "--", OUT, "256", "__none__"]
import importlib.util  # noqa: E402

spec = importlib.util.spec_from_file_location("clay_icons", os.path.join(HERE, "clay_icons.py"))
ci = importlib.util.module_from_spec(spec)
spec.loader.exec_module(ci)

import bpy  # noqa: E402
from mathutils import Vector  # noqa: E402

sphere, box, cyl, cone, torus, finish, clay = ci.sphere, ci.box, ci.cyl, ci.cone, ci.torus, ci.finish, ci.clay
GREEN, GREEN_D, ORANGE, INK = ci.GREEN, ci.GREEN_D, ci.ORANGE, ci.INK
SKIN, HAIR, CREAM, WHITE, GOLD = ci.SKIN, ci.HAIR, ci.CREAM, ci.WHITE, ci.GOLD
WOOD, WOOD_D, STONE, STONE_D, DIRT, DIRT_D = ci.WOOD, ci.WOOD_D, ci.STONE, ci.STONE_D, ci.DIRT, ci.DIRT_D
GRASS, GRASS_D = "#7FCB3A", "#4E9A22"


def scene(w, h, ortho, cam_loc=(0.8, -9, 1.6), target=(0, 0, 0), samples=64):
    sc = ci.setup_scene()
    sc.cycles.samples = samples
    sc.render.resolution_x, sc.render.resolution_y = w, h
    sc.camera.data.ortho_scale = ortho
    sc.camera.location = cam_loc
    sc.camera.rotation_euler = (Vector(target) - Vector(cam_loc)).to_track_quat("-Z", "Y").to_euler()
    return sc


def text(body, loc, size, color, extrude=0.18, bevel=0.05, rot=(90, 0, 0)):
    cu = bpy.data.curves.new("T", "FONT")
    cu.body = body
    if os.path.exists(FONT):
        cu.font = bpy.data.fonts.load(FONT, check_existing=True)
    cu.size = size
    cu.align_x, cu.align_y = "CENTER", "CENTER"
    cu.extrude = extrude
    cu.bevel_depth = bevel
    cu.bevel_resolution = 4
    o = bpy.data.objects.new("T", cu)
    bpy.context.scene.collection.objects.link(o)
    o.location = loc
    o.rotation_euler = [math.radians(a) for a in rot]
    o.data.materials.append(clay(color, 0.5))
    return o


# ---------- 그림 ----------
def art_title_logo():
    """두 줄 제목: 'FLY, MAN,' / 'FLY!' 를 돌판 위에 점토 글자로. 1024x640"""
    scene(1024, 640, 8.6, cam_loc=(0.6, -12, 1.4), target=(0, 0, 0.1))
    # 돌판(뒤) — 살짝 기울어진 납작한 돌
    slab = box((0, 0.35, 0.1), (3.95, 0.22, 1.95), STONE, rot=(0, -2, 0), bevel=0.35, subdiv=2)
    slab.modifiers.new("D", "DISPLACE").strength = 0.06
    for x, z, r in ((-3.6, -1.65, 0.42), (3.7, 1.55, 0.34), (3.4, -1.8, 0.28)):
        sphere((x, 0.2, z), (r, r * 0.7, r * 0.8), STONE_D)
    # 글자: 그림자 겸 테두리(잉크) 위에 본색
    for body, z, col, size in (("FLY, MAN,", 0.78, ORANGE, 1.3), ("FLY!", -0.75, GREEN, 1.75)):
        text(body, (0.06, 0.12, z - 0.08), size, INK, extrude=0.12, bevel=0.09)
        text(body, (0, -0.12, z), size, col, extrude=0.16, bevel=0.05)
    # 반짝이는 작은 돌·풀
    for x, z in ((-3.7, 1.7), (3.85, -1.1)):
        box((x, -0.3, z), (0.16, 0.05, 0.16), GOLD, rot=(0, 45, 0), bevel=0.04)


def caveman(loc=(0, 0, 0), tilt=-25):
    """팔다리를 벌리고 날아가는 원시인(풀잎 치마). loc 기준."""
    x0, y0, z0 = loc
    parts = []
    body = sphere((x0, y0, z0), (0.62, 0.5, 0.7), SKIN)
    parts.append(body)
    head = sphere((x0 + 0.05, y0 - 0.05, z0 + 0.95), (0.48, 0.45, 0.46), SKIN)
    parts.append(head)
    for x, z, r in ((-0.28, 1.3, 0.22), (0.05, 1.42, 0.26), (0.36, 1.3, 0.22), (-0.42, 1.08, 0.17), (0.5, 1.05, 0.16)):
        parts.append(sphere((x0 + x, y0 + 0.08, z0 + z), (r, r, r), HAIR))
    # 눈·입(신나서 벌린 입)
    for x in (-0.12, 0.22):
        parts.append(sphere((x0 + x, y0 - 0.46, z0 + 1.0), (0.07, 0.04, 0.1), INK))
    parts.append(sphere((x0 + 0.06, y0 - 0.46, z0 + 0.74), (0.13, 0.04, 0.1), INK))
    parts.append(sphere((x0 - 0.22, y0 - 0.4, z0 + 0.82), (0.08, 0.03, 0.05), "#F08A7A"))
    parts.append(sphere((x0 + 0.34, y0 - 0.4, z0 + 0.82), (0.08, 0.03, 0.05), "#F08A7A"))
    # 팔: 위로 벌림
    for sx in (-1, 1):
        parts.append(cyl((x0 + sx * 0.78, y0, z0 + 0.45), 0.14, 0.75, SKIN, rot=(0, sx * 55, 0), bevel=0.12))
        parts.append(sphere((x0 + sx * 1.1, y0, z0 + 0.7), (0.18, 0.18, 0.18), SKIN))
    # 다리: 아래로 벌림
    for sx in (-1, 1):
        parts.append(cyl((x0 + sx * 0.36, y0, z0 - 0.88), 0.15, 0.6, SKIN, rot=(0, -sx * 22, 0), bevel=0.12))
        parts.append(sphere((x0 + sx * 0.5, y0 - 0.08, z0 - 1.2), (0.22, 0.26, 0.14), SKIN))
    # 풀잎 치마: 허리띠 + 잎
    parts.append(torus((x0, y0, z0 - 0.3), 0.58, 0.08, WOOD_D, rot=(0, 0, 0)))
    for i in range(12):
        a = math.radians(i * 30)
        col = GRASS if i % 2 else GRASS_D
        parts.append(cone((x0 + 0.55 * math.cos(a), y0 + 0.45 * math.sin(a), z0 - 0.55), 0.13, 0.55, col,
                          rot=(math.degrees(0.35 * math.sin(a)), 180 - math.degrees(0.35 * math.cos(a)), 0)))
    # 몸 전체 기울이기(날아가는 방향)
    piv = bpy.data.objects.new("Piv", None)
    bpy.context.scene.collection.objects.link(piv)
    piv.location = loc
    for p in parts:
        p.parent = piv
        p.matrix_parent_inverse = piv.matrix_world.inverted()
    piv.rotation_euler = (0, math.radians(tilt), 0)
    return piv


def art_title_man():
    scene(512, 512, 4.2, cam_loc=(0.8, -9, 1.2), target=(0, 0, 0.1))
    caveman((0, 0, 0.05), tilt=-20)


def art_title_ground():
    """화면 아래를 채우는 언덕: 가로로 긴 1024x512. 위쪽은 투명."""
    scene(1024, 512, 10.0, cam_loc=(0, -14, 3.0), target=(0, 0, -1.2), samples=48)
    for x, z, sx, sz, col in ((-3.6, -2.4, 3.4, 1.9, GRASS_D), (2.8, -2.6, 4.2, 2.0, GRASS_D),
                              (-0.6, -2.9, 4.5, 1.7, GRASS), (4.6, -3.1, 2.6, 1.6, GRASS)):
        sphere((x, 0.6, z), (sx, 1.2, sz), col, subdiv=2)
    sphere((0, -0.2, -3.75), (6.5, 1.5, 1.0), DIRT, subdiv=2)  # 앞쪽 흙길
    for x, z, r, col in ((-3.9, -1.0, 0.42, STONE), (-3.35, -1.2, 0.26, STONE_D), (3.9, -1.25, 0.36, STONE),
                         (1.2, -1.55, 0.2, STONE_D), (-1.8, -1.6, 0.16, STONE)):
        sphere((x, -0.4, z), (r * 1.3, r, r), col)
    # 나무(야자 느낌): 줄기 + 잎 공
    for x, z, h in ((-4.6, -0.6, 1.6), (4.4, -0.8, 1.3)):
        cyl((x, 0.2, z + h / 2), 0.12, h, WOOD, bevel=0.05)
        for k in range(5):
            a = math.radians(k * 72 + 20)
            sphere((x + 0.45 * math.cos(a), 0.2 + 0.2 * math.sin(a), z + h + 0.1), (0.55, 0.3, 0.2), GRASS_D)
    # 꽃
    for x, z in ((-2.4, -1.75), (0.4, -1.9), (2.4, -1.8)):
        sphere((x, -0.6, z), (0.1, 0.06, 0.1), "#F7DC8A")


def art_coin():
    """원시 시대 돈: 가운데 구멍 뚫린 둥근 돌(금빛)."""
    scene(256, 256, 2.7)
    cyl((0, 0, 0), 0.95, 0.34, GOLD, rot=ci.FACE, bevel=0.16)
    cyl((0, -0.12, 0), 0.26, 0.4, "#C9962E", rot=ci.FACE, bevel=0.08)
    cyl((0, -0.2, 0), 0.17, 0.4, INK, rot=ci.FACE, bevel=0.02)
    for x, z in ((-0.55, 0.42), (0.5, -0.5), (0.55, 0.35)):
        sphere((x, -0.18, z), (0.07, 0.03, 0.07), "#C9962E")
    box((0.62, -0.32, 0.62), (0.1, 0.04, 0.1), WHITE, rot=(0, 45, 0), bevel=0.03)


def art_title_cloud():
    """폭신한 점토 구름 512x256."""
    scene(512, 256, 4.2, cam_loc=(0, -9, 0.8), target=(0, 0, 0.1), samples=48)
    for x, z, rr in ((-1.2, -0.15, 0.62), (-0.45, 0.25, 0.85), (0.45, 0.3, 0.78), (1.2, -0.1, 0.6), (0.0, -0.3, 0.7)):
        sphere((x, 0, z), (rr, rr * 0.8, rr * 0.85), WHITE, subdiv=2)
    sphere((0, 0.1, -0.45), (1.75, 0.6, 0.35), "#E3F1FA", subdiv=2)  # 아래쪽 그늘


def art_chest_open():
    """열린 상자: 뚜껑이 뒤로 젖혀지고 금빛 돌 돈이 보인다."""
    scene(256, 256, 2.9, target=(0, 0, 0.05))
    box((0, 0, -0.45), (0.95, 0.6, 0.45), WOOD, bevel=0.1)
    # 뚜껑: 뒤로 젖혀진 둥근 판(안쪽이 보이게) + 금테
    box((0, 0.62, 0.42), (0.98, 0.16, 0.5), WOOD_D, rot=(-18, 0, 0), bevel=0.14)
    box((0, 0.52, 0.42), (0.86, 0.06, 0.4), "#5E3315", rot=(-18, 0, 0), bevel=0.05)
    for x in (-0.6, 0.6):
        box((x, 0.6, 0.42), (0.1, 0.2, 0.52), GOLD, rot=(-18, 0, 0), bevel=0.04)
    for x in (-0.6, 0.6):
        box((x, -0.02, -0.42), (0.1, 0.64, 0.5), GOLD, bevel=0.04)
    for x, z, r in ((-0.45, 0.05, 0.28), (0.0, 0.12, 0.32), (0.45, 0.04, 0.27), (-0.2, 0.28, 0.24), (0.25, 0.3, 0.24)):
        cyl((x, -0.05, z), r, 0.14, GOLD, rot=(70, 0, x * 40), bevel=0.06)
    for x, z, s in ((-0.85, 0.75, 0.12), (0.9, 0.9, 0.09), (0.15, 0.95, 0.14)):
        box((x, -0.6, z), (s, 0.04, s), "#FFF2B0", rot=(0, 45, 0), bevel=0.03)


ART = {
    "title_logo": art_title_logo, "title_man": art_title_man, "title_ground": art_title_ground,
    "title_cloud": art_title_cloud, "coin": art_coin, "chest_open": art_chest_open,
}

os.makedirs(OUT, exist_ok=True)
for name, build in ART.items():
    if ONLY and name not in ONLY:
        continue
    ci._mats.clear()
    build()
    sc = bpy.context.scene
    sc.render.filepath = os.path.join(OUT, name + ".png")
    bpy.ops.render.render(write_still=True)
    print("rendered", sc.render.filepath)
