# PNG 시퀀스로 렌더 (이미 있는 프레임은 건너뜀)
import sys, os, bpy
bpy.ops.wm.open_mainfile(filepath='D:/AW_ClaudeBoss/Motion.blend')
sc=bpy.context.scene; r=sc.render
r.image_settings.media_type='IMAGE'; r.image_settings.file_format='PNG'; r.image_settings.color_mode='RGB'
a,b=int(sys.argv[-2]),min(int(sys.argv[-1]),sc.frame_end+1)
for f in range(a,b,3):
    p=f'D:/AW_ClaudeBoss/frames/f_{f:05d}.png'
    if os.path.exists(p): continue
    sc.frame_set(f); r.filepath=p; bpy.ops.render.render(write_still=True)
    print('done',f,flush=True)
