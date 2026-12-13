"""점토(클레이) 느낌의 미션 아이콘을 만든다. 투명 배경 PNG, 기본 256px.

PC(Blender 5.3):
  "C:/Program Files/Blender Foundation/Blender 5.3/blender.exe" -b --factory-startup -P clay_icons.py -- <출력폴더> [크기] [아이콘이름 ...]
파이썬 bpy 모듈(pip install bpy):
  python clay_icons.py <출력폴더> [크기] [아이콘이름 ...]

아이콘: check, m_far, m_roll, m_high, m_tap, m_perfect, chest, finger(첫 판 안내 손)
색은 위원회 UI/UX 사양(초록 #5CC740, 주황 #E8751A, 하늘 #4FB3E8, 잉크 #592E12)을 따른다.
"""
import math
import os
import sys

import bpy
from mathutils import Vector

argv = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else sys.argv[1:]
OUT = os.path.abspath(argv[0] if argv else "icons_out")
SIZE = int(argv[1]) if len(argv) > 1 else 256
ONLY = set(argv[2:])
os.makedirs(OUT, exist_ok=True)


def hex_rgb(h):
    h = h.lstrip("#")
    srgb = [int(h[i:i + 2], 16) / 255 for i in (0, 2, 4)]
    lin = [c / 12.92 if c <= 0.04045 else ((c + 0.055) / 1.055) ** 2.4 for c in srgb]
    return (*lin, 1.0)


# ---------- 장면 기본 설정 ----------
def setup_scene():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    sc = bpy.context.scene
    sc.render.engine = "CYCLES"
    sc.cycles.device = "CPU"
    sc.cycles.samples = 64
    try:
        sc.cycles.use_denoising = True
    except Exception:
        pass
    sc.render.resolution_x = sc.render.resolution_y = SIZE
    sc.render.film_transparent = True
    sc.render.image_settings.file_format = "PNG"
    sc.render.image_settings.color_mode = "RGBA"
    sc.view_settings.view_transform = "Standard"  # 지정한 색이 그대로 나오게

    world = bpy.data.worlds.new("W")
    world.use_nodes = True
    bg = world.node_tree.nodes["Background"]
    bg.inputs[0].default_value = (0.85, 0.85, 0.9, 1)
    bg.inputs[1].default_value = 0.55
    sc.world = world

    cam_data = bpy.data.cameras.new("Cam")
    cam_data.type = "ORTHO"
    cam_data.ortho_scale = 2.7
    cam = bpy.data.objects.new("Cam", cam_data)
    sc.collection.objects.link(cam)
    # 정면에서 살짝 위·오른쪽: 점토 덩어리의 두께가 보이게
    cam.location = (1.6, -7.5, 2.6)
    direction = Vector((0, 0, 0)) - cam.location
    cam.rotation_euler = direction.to_track_quat("-Z", "Y").to_euler()
    sc.camera = cam

    def sun(name, rot, energy, angle):
        d = bpy.data.lights.new(name, "SUN")
        d.energy = energy
        d.angle = math.radians(angle)
        o = bpy.data.objects.new(name, d)
        o.rotation_euler = [math.radians(a) for a in rot]
        sc.collection.objects.link(o)

    sun("Key", (40, 0, -35), 3.2, 12)   # 왼쪽 위
    sun("Rim", (-60, 0, 160), 1.6, 20)  # 뒤쪽 테두리 빛
    return sc


_mats = {}


def clay(color, rough=0.62):
    key = (color, rough)
    if key in _mats:
        return _mats[key]
    m = bpy.data.materials.new(f"clay_{color}")
    m.use_nodes = True
    nt = m.node_tree
    p = nt.nodes["Principled BSDF"]
    p.inputs["Base Color"].default_value = hex_rgb(color)
    p.inputs["Roughness"].default_value = rough
    for name, val in (("Subsurface Weight", 0.08), ("Coat Weight", 0.15), ("Coat Roughness", 0.35)):
        if name in p.inputs:
            p.inputs[name].default_value = val
    # 손으로 빚은 듯한 잔 요철
    noise = nt.nodes.new("ShaderNodeTexNoise")
    noise.inputs["Scale"].default_value = 18.0
    bump = nt.nodes.new("ShaderNodeBump")
    bump.inputs["Strength"].default_value = 0.08
    nt.links.new(noise.outputs["Fac"], bump.inputs["Height"])
    nt.links.new(bump.outputs["Normal"], p.inputs["Normal"])
    _mats[key] = m
    return m


def finish(obj, color, subdiv=2, bevel=0.0, rough=0.62):
    if bevel > 0:
        b = obj.modifiers.new("Bevel", "BEVEL")
        b.width = bevel
        b.segments = 4
    if subdiv:
        s = obj.modifiers.new("Sub", "SUBSURF")
        s.levels = s.render_levels = subdiv
    for poly in obj.data.polygons:
        poly.use_smooth = True
    obj.data.materials.append(clay(color, rough))
    return obj


def sphere(loc, scale, color, **kw):
    bpy.ops.mesh.primitive_uv_sphere_add(segments=32, ring_count=16, location=loc)
    o = bpy.context.object
    o.scale = scale
    return finish(o, color, subdiv=kw.pop("subdiv", 1), **kw)


def box(loc, scale, color, rot=(0, 0, 0), bevel=0.06, **kw):
    bpy.ops.mesh.primitive_cube_add(location=loc, rotation=[math.radians(a) for a in rot])
    o = bpy.context.object
    o.scale = scale
    bpy.ops.object.transform_apply(scale=True)
    return finish(o, color, subdiv=kw.pop("subdiv", 0), bevel=bevel, **kw)


def cyl(loc, radius, depth, color, rot=(0, 0, 0), bevel=0.05, verts=48, **kw):
    bpy.ops.mesh.primitive_cylinder_add(vertices=verts, radius=radius, depth=depth, location=loc,
                                        rotation=[math.radians(a) for a in rot])
    return finish(bpy.context.object, color, subdiv=kw.pop("subdiv", 0), bevel=bevel, **kw)


def cone(loc, r1, depth, color, rot=(0, 0, 0), **kw):
    bpy.ops.mesh.primitive_cone_add(vertices=48, radius1=r1, radius2=0, depth=depth, location=loc,
                                    rotation=[math.radians(a) for a in rot])
    return finish(bpy.context.object, color, subdiv=0, bevel=kw.pop("bevel", 0.04), **kw)


def torus(loc, major, minor, color, rot=(0, 0, 0), **kw):
    bpy.ops.mesh.primitive_torus_add(major_radius=major, minor_radius=minor, major_segments=64, minor_segments=20,
                                     location=loc, rotation=[math.radians(a) for a in rot])
    return finish(bpy.context.object, color, subdiv=0, **kw)


# 정면(-Y)을 바라보는 원판: X축 90도 회전
FACE = (90, 0, 0)

GREEN, GREEN_D = "#5CC740", "#2F8A1E"
ORANGE, INK = "#E8751A", "#592E12"
SKY, WHITE, CREAM = "#4FB3E8", "#FFFFFF", "#FFF4DC"
SKIN, HAIR, DIRT, DIRT_D = "#E0A36A", "#6B3A1E", "#A86A3A", "#7A4522"
GOLD, WOOD, WOOD_D = "#F2C14E", "#B0682F", "#7C431C"
TEAL_D = "#2D8C9C"


# ---------- 아이콘 ----------
def icon_check():
    cyl((0, 0, 0), 1.0, 0.32, GREEN, rot=FACE, bevel=0.12)
    torus((0, -0.02, 0), 0.98, 0.09, WHITE, rot=FACE)
    # 짧은 획(\)과 긴 획(/)이 왼쪽 아래에서 만난다
    box((-0.27, -0.2, -0.12), (0.13, 0.08, 0.30), WHITE, rot=(0, -48, 0), bevel=0.07)
    box((0.15, -0.2, 0.06), (0.13, 0.08, 0.55), WHITE, rot=(0, 38, 0), bevel=0.07)


def icon_m_far():
    sphere((0, 0, -0.78), (1.1, 0.75, 0.42), DIRT)
    sphere((-0.55, -0.2, -0.62), (0.28, 0.24, 0.16), DIRT_D)
    cyl((0.05, 0, 0.1), 0.06, 1.75, WOOD_D, bevel=0.02)
    # 깃발: 살짝 접힌 두 조각
    box((0.46, -0.02, 0.68), (0.40, 0.05, 0.28), ORANGE, rot=(0, 0, -8), bevel=0.05)
    box((0.86, -0.08, 0.64), (0.10, 0.05, 0.24), "#C95E12", rot=(0, 0, -25), bevel=0.04)
    sphere((0.05, 0, 0.98), (0.1, 0.1, 0.1), GOLD)


def icon_m_roll():
    sphere((0.15, 0, 0.12), (0.78, 0.78, 0.78), SKIN)
    torus((0.15, 0, 0.12), 0.74, 0.11, HAIR, rot=(90, 30, 0))
    # 웅크린 원시인: 머리카락 뭉치, 눈, 웃는 입, 무릎과 발
    for x, z, rr in ((-0.05, 0.85, 0.2), (0.25, 0.9, 0.22), (0.52, 0.78, 0.18)):
        sphere((x, 0.05, z), (rr, rr, rr), HAIR)
    sphere((0.32, -0.7, 0.36), (0.1, 0.06, 0.12), INK)
    sphere((0.62, -0.6, 0.34), (0.1, 0.06, 0.12), INK)
    sphere((0.47, -0.7, 0.04), (0.11, 0.06, 0.09), INK)  # "우와" 벌린 입
    sphere((0.75, -0.45, -0.42), (0.24, 0.22, 0.2), SKIN)
    sphere((0.35, -0.5, -0.6), (0.22, 0.2, 0.18), SKIN)
    for x, z, r in ((-0.85, -0.62, 0.26), (-0.55, -0.72, 0.2), (-1.05, -0.42, 0.16),
                    (-0.62, -0.38, 0.13)):
        sphere((x, -0.1, z), (r, r, r), CREAM)


def icon_m_high():
    for x, z, r in ((-0.45, -0.35, 0.42), (0.05, -0.25, 0.52), (0.55, -0.38, 0.38), (0.1, -0.55, 0.4)):
        sphere((x, 0.25, z), (r, r * 0.8, r), WHITE)
    box((0.05, -0.05, 0.05), (0.2, 0.14, 0.62), SKY, bevel=0.08)
    cone((0.05, -0.05, 0.86), 0.52, 0.62, SKY)


def icon_m_tap():
    # 바닥의 고리 두 겹(누른 자리에서 퍼지는 물결)
    torus((-0.1, 0, -0.5), 0.5, 0.11, GOLD, rot=(72, 0, 0))
    torus((-0.1, 0.05, -0.5), 0.76, 0.05, "#F7DC8A", rot=(72, 0, 0))
    # 손가락: 위·오른쪽에서 내려와 고리 가운데를 누른다. 끝마디와 손톱이 보이게
    cyl((0.42, -0.02, 0.38), 0.27, 1.25, SKIN, rot=(0, -28, 0), bevel=0.2)
    sphere((0.08, -0.02, -0.28), (0.27, 0.27, 0.27), SKIN)
    sphere((0.2, -0.24, -0.05), (0.15, 0.06, 0.2), "#FFE3C8", rough=0.4)
    torus((0.5, -0.02, 0.32), 0.27, 0.025, "#C98552", rot=(0, 62, 0))  # 마디 주름


def icon_m_perfect():
    cyl((0, 0.06, 0), 1.0, 0.22, GREEN_D, rot=FACE, bevel=0.08)
    cyl((0, -0.02, 0), 0.72, 0.22, WHITE, rot=FACE, bevel=0.07)
    cyl((0, -0.1, 0), 0.45, 0.22, GREEN, rot=FACE, bevel=0.07)
    cyl((0, -0.18, 0), 0.18, 0.22, WHITE, rot=FACE, bevel=0.06)
    # 반짝임
    for x, z, s in ((0.78, 0.78, 0.16), (0.98, 0.42, 0.09)):
        box((x, -0.3, z), (s, 0.05, s), GOLD, rot=(0, 45, 0), bevel=0.03)


def icon_chest():
    box((0, 0, -0.35), (0.95, 0.6, 0.5), WOOD, bevel=0.1)
    cyl((0, 0, 0.18), 0.6, 1.9, WOOD_D, rot=(0, 90, 0), bevel=0.08)
    bpy.context.object.scale = (1, 1, 0.62)
    for x in (-0.6, 0.6):
        box((x, -0.02, -0.08), (0.1, 0.64, 0.72), GOLD, bevel=0.04)
    box((0, -0.62, -0.12), (0.2, 0.06, 0.22), GOLD, bevel=0.05)
    sphere((0, -0.68, -0.15), (0.06, 0.03, 0.06), INK)


def icon_finger():
    """첫 판 안내용 손: 주먹에서 검지가 왼쪽 아래를 가리킨다."""
    sphere((0.38, 0.05, 0.42), (0.55, 0.42, 0.5), SKIN)                     # 주먹
    cyl((-0.12, -0.02, -0.08), 0.22, 1.15, SKIN, rot=(0, 45, 0), bevel=0.18)  # 검지
    sphere((-0.5, -0.02, -0.46), (0.22, 0.22, 0.22), SKIN)                   # 손가락 끝
    sphere((-0.42, -0.2, -0.36), (0.12, 0.05, 0.14), "#FFE3C8", rough=0.4)   # 손톱
    torus((-0.05, -0.02, 0.0), 0.22, 0.022, "#C98552", rot=(0, 45 + 90, 0))  # 마디 주름
    for k in range(3):                                                       # 접은 손가락
        sphere((0.3 + 0.2 * k, -0.36, 0.12 + 0.08 * k), (0.15, 0.12, 0.14), SKIN)
    sphere((0.08, -0.3, 0.55), (0.3, 0.15, 0.14), SKIN)                      # 엄지


# ---------- 설정 화면 아이콘 ----------
STONE, STONE_D = "#B9AD96", "#857A66"


def icon_set_gear():
    # 원시 시대 느낌: 돌로 깎은 톱니바퀴
    cyl((0, 0, 0), 0.72, 0.36, STONE, rot=FACE, bevel=0.1)
    for i in range(8):
        a = i * 45
        rad = math.radians(a)
        box((0.82 * math.cos(rad), 0, 0.82 * math.sin(rad)), (0.17, 0.17, 0.2), STONE, rot=(0, -a, 0), bevel=0.07)
    cyl((0, -0.12, 0), 0.3, 0.2, STONE_D, rot=FACE, bevel=0.06)
    cyl((0, -0.2, 0), 0.16, 0.12, INK, rot=FACE, bevel=0.04)


def icon_set_music():
    sphere((-0.3, 0, -0.55), (0.34, 0.24, 0.27), ORANGE)
    box((-0.02, 0, 0.05), (0.07, 0.07, 0.62), ORANGE, bevel=0.04)
    box((0.22, 0, 0.55), (0.26, 0.07, 0.12), ORANGE, rot=(0, -30, 0), bevel=0.05)


def icon_set_sound():
    box((-0.6, 0, 0), (0.2, 0.22, 0.26), TEAL_D, bevel=0.07)
    cone((-0.32, 0, 0), 0.55, 0.55, SKY, rot=(0, -90, 0))
    for k, rr in enumerate((0.42, 0.72)):
        for a in (-35, -12, 12, 35):
            rad = math.radians(a)
            box((-0.05 + rr * math.cos(rad), -0.05, rr * math.sin(rad)), (0.05, 0.05, 0.11 + 0.03 * k), SKY,
                rot=(0, -a, 0), bevel=0.035)


def icon_set_vibrate():
    box((0, 0, 0), (0.42, 0.1, 0.75), INK, rot=(0, 12, 0), bevel=0.1)
    box((0.0, -0.11, 0.02), (0.33, 0.02, 0.6), CREAM, rot=(0, 12, 0), bevel=0.04)
    for sx in (-1, 1):
        for k in range(2):
            box((sx * (0.68 + 0.18 * k), -0.05, 0.05 + 0.1 * k * sx), (0.045, 0.05, 0.22 - 0.05 * k), ORANGE,
                rot=(0, 12, 0), bevel=0.03)


ICONS = {
    "check": icon_check, "m_far": icon_m_far, "m_roll": icon_m_roll, "m_high": icon_m_high,
    "m_tap": icon_m_tap, "m_perfect": icon_m_perfect, "chest": icon_chest, "finger": icon_finger,
    "set_gear": icon_set_gear, "set_music": icon_set_music, "set_sound": icon_set_sound,
    "set_vibrate": icon_set_vibrate,
}

for name, build in ICONS.items():
    if ONLY and name not in ONLY:
        continue
    _mats.clear()
    sc = setup_scene()
    build()
    sc.render.filepath = os.path.join(OUT, name + ".png")
    bpy.ops.render.render(write_still=True)
    print("rendered", sc.render.filepath)
