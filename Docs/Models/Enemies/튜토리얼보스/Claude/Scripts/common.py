# 공용: 원본 임포트·스케일·정점 분류
import bpy, bmesh, numpy as np
SRC="D:/Unity/AbyssWalker-Unity/Docs/Models/Enemies/튜토리얼보스/Enemy_TutorialBoss_Tripo_v1.glb.glb"
H=3.2
def load():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.gltf(filepath=SRC)
    o=[x for x in bpy.data.objects if x.type=='MESH'][0]
    # 부모(빈 노드) 제거 후 높이 3.2m로 맞춤
    mw=o.matrix_world.copy(); o.parent=None; o.matrix_world=mw
    for x in list(bpy.data.objects):
        if x!=o: bpy.data.objects.remove(x)
    s=H/o.dimensions.z
    o.scale=(o.scale[0]*s,o.scale[1]*s,o.scale[2]*s)
    bpy.context.view_layer.objects.active=o; o.select_set(True)
    bpy.ops.object.transform_apply(location=True,rotation=True,scale=True)
    o.name="TutorialBoss_Skin"; o.data.name="TutorialBoss_Skin"
    return o
def colors(o):
    me=o.data; img=None
    for n in me.materials[0].node_tree.nodes:
        if n.type=='TEX_IMAGE' and img is None: img=n.image
    w,h=img.size; px=np.array(img.pixels[:]).reshape(h,w,4)
    uv=np.zeros((len(me.loops),2)); me.uv_layers[0].data.foreach_get('uv',uv.ravel())
    li=np.zeros(len(me.loops),int); me.loops.foreach_get('vertex_index',li)
    vuv=np.zeros((len(me.vertices),2)); vuv[li]=uv
    xi=np.clip((vuv[:,0]%1)*w,0,w-1).astype(int); yi=np.clip((vuv[:,1]%1)*h,0,h-1).astype(int)
    return px[yi,xi,:3]
def classify(c):
    r,g,b=c[:,0],c[:,1],c[:,2]
    cloth=(b>r*1.35+0.02)&(b>g*1.2)&(g<0.25)
    glow=(g>0.35)&(b>0.4)&(r<g*0.7)
    mask=(r>0.55)&(g>0.55)&(b>0.55)
    return cloth,glow,mask
def islands(o):
    bm=bmesh.new(); bm.from_mesh(o.data); bm.verts.ensure_lookup_table()
    lab=np.full(len(bm.verts),-1); k=0
    for v in bm.verts:
        if lab[v.index]>=0: continue
        st=[v]; lab[v.index]=k
        while st:
            x=st.pop()
            for e in x.link_edges:
                y=e.other_vert(x)
                if lab[y.index]<0: lab[y.index]=k; st.append(y)
        k+=1
    bm.free(); return lab
def coords(o):
    co=np.zeros(len(o.data.vertices)*3); o.data.vertices.foreach_get('co',co); return co.reshape(-1,3)
