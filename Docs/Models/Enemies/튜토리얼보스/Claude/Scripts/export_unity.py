import bpy, numpy as np, os
OUT="D:/Unity/AbyssWalker-Unity/Assets/Art/Models/Enemies/튜토리얼보스"
os.makedirs(OUT+"/Textures",exist_ok=True)
sc=bpy.context.scene
sc.render.fps=60; sc.render.fps_base=1
rig=bpy.data.objects["AW_TutorialBoss_Claude_Rig"]; skin=bpy.data.objects["TutorialBoss_Skin"]
print("rig anim", rig.animation_data and rig.animation_data.action and rig.animation_data.action.name, rig.location[:])
# 미리보기 전용 액션·오브젝트 제거
for o in list(bpy.data.objects):
    if o not in (rig,skin): bpy.data.objects.remove(o)
for a in list(bpy.data.actions):
    if a.name.startswith("Preview") or a.name.startswith("Quarter45"): bpy.data.actions.remove(a)
if rig.animation_data: rig.animation_data.action=None
rig.location=(0,0,0); rig.rotation_euler=(0,0,0)
for b in rig.pose.bones: b.location=(0,0,0); b.rotation_quaternion=(1,0,0,0); b.rotation_euler=(0,0,0); b.scale=(1,1,1)
for a in bpy.data.actions: a.use_fake_user=True
print("acts",len(bpy.data.actions))
# 텍스처
def save(img,name,arr=None):
    if arr is None:
        img.filepath_raw=OUT+"/Textures/"+name; img.file_format='PNG' if name.endswith('png') else 'JPEG'; img.save(); return
    w,h=img.size; n=bpy.data.images.new(name,w,h,alpha=True); n.pixels.foreach_set(arr.ravel()); n.filepath_raw=OUT+"/Textures/"+name; n.file_format='PNG'; n.save()
imgs={i.name:i for i in bpy.data.images}
bc=imgs["Enemy_TutorialBoss_Tripo_v1.glb_basecolor.jpg"]; nm=imgs["Enemy_TutorialBoss_Tripo_v1.glb_normal.png"]; rm=imgs["Enemy_TutorialBoss_Tripo_v1.glb_rm.jpg"]
w,h=bc.size
for img,name in ((bc,"Enemy_TutorialBoss_BaseColor.png"),(nm,"Enemy_TutorialBoss_Normal.png")):
    p=np.empty(w*h*4,np.float32); img.pixels.foreach_get(p); save(img,name,p.reshape(-1,4))
p=np.empty(w*h*4,np.float32); rm.pixels.foreach_get(p); p=p.reshape(-1,4)
m=np.zeros_like(p); m[:,0]=p[:,2]; m[:,3]=1-p[:,1]
save(rm,"Enemy_TutorialBoss_Mask.png",m)
bpy.ops.object.select_all(action='DESELECT'); rig.select_set(True); skin.select_set(True); bpy.context.view_layer.objects.active=rig
bpy.ops.export_scene.fbx(filepath=OUT+"/Enemy_TutorialBoss.fbx",use_selection=True,object_types={'ARMATURE','MESH'},
  apply_scale_options='FBX_SCALE_ALL',add_leaf_bones=False,bake_anim=True,bake_anim_use_all_actions=True,
  bake_anim_use_nla_strips=False,bake_anim_force_startend_keying=True,bake_anim_simplify_factor=0.0,path_mode='STRIP',embed_textures=False,mesh_smooth_type='FACE')
print("DONE")
