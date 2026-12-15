# 미리보기 장면 구성: 쿼터뷰 카메라·바닥·예고 범위·자막 → Motion.blend 저장
import sys, json, math, bpy
from mathutils import Vector, Matrix

bpy.ops.wm.open_mainfile(filepath='D:/AW_ClaudeBoss/Motion.blend')
J = json.load(open('D:/AW_ClaudeBoss/preview.json', encoding='utf-8'))
sc = bpy.context.scene
ao = bpy.data.objects['AW_TutorialBoss_Claude_Rig']; skin = bpy.data.objects['TutorialBoss_Skin']
act = bpy.data.actions['Preview_TutorialBoss_Claude']
ao.animation_data.action = act; ao.animation_data.action_slot = act.slots[0]
N = J['n']
sc.frame_start, sc.frame_end = 0, N - 1

col = bpy.data.collections.new('Preview'); sc.collection.children.link(col)


def link(o): col.objects.link(o); return o


def mat(name, rgb, emit=0.0, alpha=1.0):
    m = bpy.data.materials.new(name); m.use_nodes = True
    nt = m.node_tree; bs = next(x for x in nt.nodes if x.type == 'BSDF_PRINCIPLED')
    bs.inputs['Base Color'].default_value = (*rgb, 1)
    bs.inputs['Roughness'].default_value = 0.9
    if emit:
        bs.inputs['Emission Color'].default_value = (*rgb, 1); bs.inputs['Emission Strength'].default_value = emit
    if alpha < 1:
        bs.inputs['Alpha'].default_value = alpha
        m.surface_render_method = 'BLENDED'
    return m


# 바닥: 어두운 석판 + 격자
bpy.ops.mesh.primitive_plane_add(size=200); g = bpy.context.object; sc.collection.objects.unlink(g); link(g); g.name = 'Preview_Ground'
gm = bpy.data.materials.new('Preview_Ground'); gm.use_nodes = True; nt = gm.node_tree
bs = next(x for x in nt.nodes if x.type == 'BSDF_PRINCIPLED'); bs.inputs['Roughness'].default_value = 0.95
ck = nt.nodes.new('ShaderNodeTexChecker'); ck.inputs['Scale'].default_value = 100
ck.inputs['Color1'].default_value = (0.035, 0.04, 0.055, 1); ck.inputs['Color2'].default_value = (0.05, 0.055, 0.075, 1)
nt.links.new(ck.outputs['Color'], bs.inputs['Base Color']); g.data.materials.append(gm)

# 빛·배경
sun = bpy.data.lights.new('Preview_Sun', 'SUN'); sun.energy = 4.5; sun.angle = math.radians(8)
so = link(bpy.data.objects.new('Preview_Sun', sun)); so.rotation_euler = (math.radians(50), math.radians(10), math.radians(-35))
fill = bpy.data.lights.new('Preview_Fill', 'SUN'); fill.energy = 0.8; fill.use_shadow = False
fo = link(bpy.data.objects.new('Preview_Fill', fill)); fo.rotation_euler = (math.radians(60), 0, math.radians(150))
w = sc.world or bpy.data.worlds.new('World'); sc.world = w; w.use_nodes = True
next(x for x in w.node_tree.nodes if x.type == 'BACKGROUND').inputs['Color'].default_value = (0.05, 0.06, 0.09, 1)
next(x for x in w.node_tree.nodes if x.type == 'BACKGROUND').inputs['Strength'].default_value = 0.9


def key_vis(o, spans):
    """spans: [(s,e)] 동안만 보이기"""
    o.hide_render = True; o.keyframe_insert('hide_render', frame=0)
    for s, e in spans:
        o.hide_render = False; o.keyframe_insert('hide_render', frame=s)
        o.hide_render = True; o.keyframe_insert('hide_render', frame=e + 1)


RED = mat('Preview_Telegraph', (0.9, 0.05, 0.03), emit=0.8, alpha=0.22)
RING = mat('Preview_Shock', (1.0, 0.85, 0.55), emit=6.0, alpha=0.9)
for i, t in enumerate(J['tels']):
    if t['k'] == 'rect':
        bpy.ops.mesh.primitive_plane_add(size=1); o = bpy.context.object
        for v in o.data.vertices: v.co.y -= 0.5  # 뒤쪽 가장자리 기준, 앞(-Y)으로 뻗음
        o.scale = (t['W'], t['L'], 1); o.rotation_euler = (0, 0, t['yaw'])
    elif t['k'] == 'circle':
        bpy.ops.mesh.primitive_circle_add(vertices=64, radius=t['r'], fill_type='NGON'); o = bpy.context.object
    else:
        bpy.ops.mesh.primitive_circle_add(vertices=96, radius=1.0, fill_type='NOTHING'); o = bpy.context.object
        bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_all(action='SELECT')
        bpy.ops.mesh.extrude_region_shrink_fatten(TRANSFORM_OT_shrink_fatten={'value': 0.035}); bpy.ops.object.mode_set(mode='OBJECT')
    sc.collection.objects.unlink(o); link(o); o.name = f'Preview_Tel_{i}'
    o.location = (t['p'][0], t['p'][1], 0.02 + i * 0.0005)
    o.data.materials.append(RING if t['k'] == 'ring' else RED)
    key_vis(o, [(t['s'], t['e'])])
    if t['k'] == 'ring':
        for f, r in ((t['s'], t['r0']), (t['s'] + t['dur'], t['r1'])):
            o.scale = (r, r, 1); o.keyframe_insert('scale', frame=f)
        for fc in o.animation_data.action.fcurves if hasattr(o.animation_data.action, 'fcurves') else []:
            pass

if J['wall']:
    bpy.ops.mesh.primitive_cube_add(size=1); o = bpy.context.object; sc.collection.objects.unlink(o); link(o); o.name = 'Preview_Wall'
    W = J['wall']; o.scale = (6, 0.8, 1.1); o.rotation_euler = (0, 0, W['yaw'])
    o.location = (W['p'][0], W['p'][1], 0.55)
    o.data.materials.append(mat('Preview_WallMat', (0.32, 0.33, 0.38)))
    key_vis(o, [(W['s'], N)])

# 카메라: 45도 쿼터뷰, 보스 위치를 부드럽게 따라감
cam = bpy.data.cameras.new('Quarter45'); cam.lens = 38
co = link(bpy.data.objects.new('Quarter45', cam)); sc.camera = co
off = Vector((math.sin(math.radians(45)), -math.cos(math.radians(45)), 0)) * math.cos(math.radians(45)) * 14 + Vector((0, 0, math.sin(math.radians(45)) * 14))
look = Vector(J['path'][0]); s = look.copy()
for f, p in enumerate(J['path']):
    tgt = Vector((p[0], p[1], 1.2))
    s = s + (tgt - s) * 0.06 if f else tgt
    co.location = s + off
    co.rotation_euler = (-off).to_track_quat('-Z', 'Y').to_euler()
    if f % 2 == 0 or f == N - 1:
        co.keyframe_insert('location', frame=f)
co.rotation_euler = (-off).to_track_quat('-Z', 'Y').to_euler()

# 자막 (카메라에 붙임)
font = bpy.data.fonts.load('C:/Windows/Fonts/malgunbd.ttf')
TXT = mat('Preview_Text', (1, 1, 1), emit=3.0)
labs = J['labels']


def text(body, loc, size, name):
    cu = bpy.data.curves.new(name, 'FONT'); cu.body = body; cu.font = font; cu.size = size
    o = link(bpy.data.objects.new(name, cu)); o.parent = co; o.location = loc; o.data.materials.append(TXT)
    return o


for i, (s0, body) in enumerate(labs):
    e = labs[i + 1][0] - 1 if i + 1 < len(labs) else N
    o = text(body, (-0.88, 0.40, -2), 0.06, f'Preview_Label_{i}')
    key_vis(o, [(s0, e)])
text('튜토리얼 보스 · Claude 버전', (-0.88, -0.46, -2), 0.04, 'Preview_Title')

# 렌더 설정 (가볍게)
r = sc.render
r.engine = 'BLENDER_EEVEE'
sc.eevee.taa_render_samples = 6
r.resolution_x, r.resolution_y, r.resolution_percentage = 854, 480, 100
r.fps = 20; sc.frame_step = 3
r.image_settings.media_type = 'VIDEO' if hasattr(r.image_settings, 'media_type') else None
r.image_settings.file_format = 'FFMPEG'
r.ffmpeg.format = 'MPEG4'; r.ffmpeg.codec = 'H264'; r.ffmpeg.constant_rate_factor = 'MEDIUM'
r.filepath = 'D:/AW_ClaudeBoss/Preview.mp4'
sc.view_settings.view_transform = 'AgX' if 'AgX' in [x.identifier for x in sc.view_settings.bl_rna.properties['view_transform'].enum_items] else 'Standard'
skin.modifiers['Armature'].show_viewport = True
bpy.ops.wm.save_as_mainfile(filepath='D:/AW_ClaudeBoss/Motion.blend')
print('prepared', N)
