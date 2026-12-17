"""보정 사본에서 FBX만 내보낸다. 텍스처와 Assets는 쓰지 않는다."""
from pathlib import Path
import sys

import bpy


dest = Path(sys.argv[sys.argv.index("--") + 1]).resolve()
assert dest.suffix == ".fbx" and not dest.exists()
assert Path("D:/AW_Temp").resolve() in dest.parents

# Claude/Scripts/export_unity.py와 같은 클립, 축, 크기 설정
scene = bpy.context.scene
scene.render.fps = 60
scene.render.fps_base = 1
rig = bpy.data.objects["AW_TutorialBoss_Claude_Rig"]
skin = bpy.data.objects["TutorialBoss_Skin"]
for obj in list(bpy.data.objects):
    if obj not in (rig, skin):
        bpy.data.objects.remove(obj)
for action in list(bpy.data.actions):
    if action.name.startswith(("Preview", "Quarter45")):
        bpy.data.actions.remove(action)
    else:
        action.use_fake_user = True
assert len(bpy.data.actions) == 32
rig.animation_data.action = None
rig.location = (0, 0, 0)
rig.rotation_euler = (0, 0, 0)
for bone in rig.pose.bones:
    bone.location = (0, 0, 0)
    bone.rotation_quaternion = (1, 0, 0, 0)
    bone.rotation_euler = (0, 0, 0)
    bone.scale = (1, 1, 1)
bpy.ops.object.select_all(action='DESELECT')
rig.select_set(True)
skin.select_set(True)
bpy.context.view_layer.objects.active = rig
bpy.ops.export_scene.fbx(
    filepath=str(dest), use_selection=True, object_types={'ARMATURE', 'MESH'},
    apply_scale_options='FBX_SCALE_ALL', add_leaf_bones=False, bake_anim=True,
    bake_anim_use_all_actions=True, bake_anim_use_nla_strips=False,
    bake_anim_force_startend_keying=True, bake_anim_simplify_factor=0.0,
    path_mode='STRIP', embed_textures=False, mesh_smooth_type='FACE')
