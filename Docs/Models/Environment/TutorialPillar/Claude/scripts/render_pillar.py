# 렌더 세팅(카메라·조명·그림자 받이) 추가 후 정면·45도 렌더
# 사용: blender -b <blend> -P render_pillar.py -- <출력폴더> [samples] [view]
import bpy, math, sys
from mathutils import Vector

args = sys.argv[sys.argv.index("--") + 1:]
OUTDIR = args[0]
SAMPLES = int(args[1]) if len(args) > 1 else 96
scene = bpy.context.scene

rc = bpy.data.collections.get("RenderSetup")
if rc is None:
    rc = bpy.data.collections.new("RenderSetup")
    scene.collection.children.link(rc)
    # 그림자 받이 바닥
    me = bpy.data.meshes.new("ShadowCatcher")
    s = 20
    me.from_pydata([(-s, -s, 0), (s, -s, 0), (s, s, 0), (-s, s, 0)], [], [(0, 1, 2, 3)])
    g = bpy.data.objects.new("ShadowCatcher", me)
    g.is_shadow_catcher = True
    rc.objects.link(g)
    # 주광: 왼쪽 앞 위
    key = bpy.data.lights.new("Key", 'SUN')
    k = bpy.data.objects.new("Key", key)
    rc.objects.link(k)
    # 뒤쪽 차가운 림
    rim = bpy.data.lights.new("Rim", 'SUN')
    r = bpy.data.objects.new("Rim", rim)
    rc.objects.link(r)
    # 균열 빛
    gl = bpy.data.lights.new("CrackLight", 'POINT')
    o = bpy.data.objects.new("CrackLight", gl)
    rc.objects.link(o)
    # 카메라 2대
    for name in ("Cam_Front", "Cam_Quarter45"):
        cd = bpy.data.cameras.new(name); cd.type = 'ORTHO'
        rc.objects.link(bpy.data.objects.new(name, cd))

# 조명 값 (매번 갱신)
k = bpy.data.objects["Key"]; key = k.data
key.energy = 3.0; key.angle = math.radians(30); key.color = (1.0, 0.90, 0.82)
k.rotation_euler = (math.radians(15), 0, math.radians(-40))
r = bpy.data.objects["Rim"]; rim = r.data
rim.energy = 1.0; rim.use_shadow = False; rim.angle = math.radians(10); rim.color = (0.65, 0.70, 1.0)
r.rotation_euler = (math.radians(60), 0, math.radians(150))
o = bpy.data.objects["CrackLight"]; gl = o.data
gl.energy = 0.9; gl.color = (0.45, 0.7, 1.0); gl.shadow_soft_size = 0.05
o.location = (0.0, -0.42, 0.95)

world = scene.world or bpy.data.worlds.new("World")
scene.world = world
world.use_nodes = True
wn = world.node_tree.nodes
bg = wn.get("Background") or wn.new("ShaderNodeBackground")
wo = wn.get("World Output") or wn.new("ShaderNodeOutputWorld")
world.node_tree.links.new(bg.outputs[0], wo.inputs[0])
bg.inputs[0].default_value = (0.32, 0.32, 0.36, 1)
bg.inputs[1].default_value = 0.9

scene.render.engine = 'CYCLES'
scene.cycles.samples = SAMPLES
scene.cycles.use_denoising = True
scene.cycles.denoising_use_gpu = False
try:
    prefs = bpy.context.preferences.addons["cycles"].preferences
    prefs.compute_device_type = "CUDA"
    prefs.get_devices()
    if any(d.type == "CUDA" for d in prefs.devices):
        for d in prefs.devices:
            d.use = d.type == "CUDA"
        scene.cycles.device = 'GPU'
        print("DEVICE CUDA")
except Exception as e:
    print("DEVICE CPU", e)
scene.render.film_transparent = True
scene.view_settings.view_transform = 'Standard'
scene.view_settings.look = 'None'
scene.view_settings.exposure = 0.0
scene.render.resolution_x, scene.render.resolution_y = 1000, 1125
scene.render.image_settings.file_format = 'PNG'
scene.render.image_settings.color_mode = 'RGBA'


def aim(cam, target, az_deg, el_deg, scale, dist=20):
    az, el = math.radians(az_deg), math.radians(el_deg)
    d = Vector((math.sin(az) * math.cos(el), -math.cos(az) * math.cos(el), math.sin(el)))
    cam.location = Vector(target) + d * dist
    cam.rotation_euler = (-d).to_track_quat('-Z', 'Y').to_euler()
    cam.data.ortho_scale = scale
    cam.data.clip_end = 100


views = {"Front": ("Cam_Front", (0.85, 0, 1.80), 0, 6, 4.3),
         "Quarter45": ("Cam_Quarter45", (0.80, 0.40, 1.75), 45, 30, 4.3)}
only = args[2] if len(args) > 2 else None
for v, (cn, tgt, az, el, sc) in views.items():
    cam = bpy.data.objects[cn]
    aim(cam, tgt, az, el, sc)
    if only and v != only:
        continue
    scene.camera = cam
    scene.render.filepath = f"{OUTDIR}/raw_{v}.png"
    bpy.ops.render.render(write_still=True)
scene.camera = bpy.data.objects["Cam_Front"]
bpy.ops.wm.save_mainfile()
