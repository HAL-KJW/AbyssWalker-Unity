# 수치 검증: 바닥 관통, 천-다리 관통, 단단한 조각 변형
import sys, bpy, numpy as np
bpy.ops.wm.open_mainfile(filepath='D:/AW_ClaudeBoss/Motion.blend')
ao=bpy.data.objects['AW_TutorialBoss_Claude_Rig']; me=bpy.data.objects['TutorialBoss_Skin']
R=np.load('D:/AW_ClaudeBoss/rigid.npy'); rigid,stair,cl,mask,pa=R
lab=np.load('D:/AW_ClaudeBoss/lab.npy')
sc=bpy.context.scene; dg=bpy.context.evaluated_depsgraph_get()
n=len(me.data.vertices)
rest=np.zeros(n*3); me.data.vertices.foreach_get('co',rest); rest=rest.reshape(-1,3)
# 단단한 섬: 대표 정점쌍 거리 변화
rng=np.random.default_rng(1); pairs=[]
for isl in np.unique(lab[rigid|stair]):
    idx=np.where(lab==isl)[0]
    if len(idx)>8: pairs.append(rng.choice(idx,(4,2)))
pairs=np.concatenate(pairs); d0=np.linalg.norm(rest[pairs[:,0]]-rest[pairs[:,1]],axis=1)
def seg(P,a,b):
    ab=b-a; t=np.clip(((P-a)@ab)/(ab@ab),0,1); return np.linalg.norm(P-(a+t[:,None]*ab),axis=1)
only=sys.argv[sys.argv.index('--')+1:] if '--' in sys.argv else []
for act in bpy.data.actions:
    if only and act.name not in only: continue
    ao.animation_data.action=act
    if act.slots: ao.animation_data.action_slot=act.slots[0]
    L=int(act.frame_range[1]); res=[]
    for f in range(0,L+1,3):
        sc.frame_set(f); ev=me.evaluated_get(dg); co=np.zeros(n*3); ev.data.vertices.foreach_get('co',co); co=co.reshape(-1,3)
        co=co@np.array(me.matrix_world.to_3x3()).T+np.array(me.matrix_world.translation)
        body=~stair
        mz=co[body,2].min()
        pen=0
        for s in 'LR':
            for b,r in ((f'Thigh.{s}',0.2),(f'Shin.{s}',0.17)):
                pb=ao.pose.bones[b]; a=np.array(ao.matrix_world@pb.head); t=np.array(ao.matrix_world@pb.tail)
                pen+=(seg(co[cl],a,t)<r).sum()
        d=np.linalg.norm(co[pairs[:,0]]-co[pairs[:,1]],axis=1); rd=np.abs(d-d0)/np.maximum(d0,1e-3)
        res.append((f,mz,pen,np.percentile(rd,99),co[stair,2].min()))
    r=np.array(res)
    i=r[:,1].argmin(); j=r[:,2].argmax(); k=r[:,3].argmax()
    print(f'{act.name:22s} 바닥최저 {r[i,1]:+.2f}(f{int(r[i,0])}) 천-다리관통 {int(r[j,2])}(f{int(r[j,0])}) 단단조각변형99% {r[k,3]*100:.1f}%(f{int(r[k,0])}) 계단최저 {r[:,4].min():.2f}')
