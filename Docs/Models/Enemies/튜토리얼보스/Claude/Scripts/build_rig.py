# 튜토리얼 보스(Claude) 리그 생성: 뼈·IK·가중치
import sys; sys.path.insert(0,'D:/AW_ClaudeBoss')
from common import *
from mathutils import Vector, Matrix
import math, bmesh
o=load(); P=coords(o); C=colors(o); cl,gl,mk=classify(C); lab=np.load('D:/AW_ClaudeBoss/lab.npy')
NV=len(P)
# ---- 등 계단 강조: 어깨 받침(z 2.33) 기준으로 넓고 높은 아치로 키움
SX,SY,SZ,SB=1.4,1.2,1.7,2.33
_n=lab.max()+1
_cen=np.array([P[lab==i].mean(0) for i in range(_n)]); _clf=np.array([cl[lab==i].mean() for i in range(_n)])
_st=(_clf<0.5)&((_cen[:,2]>2.55)|((_cen[:,2]>2.35)&(np.abs(_cen[:,0])<0.5)&(_cen[:,1]>-0.3)))
_sv=_st[lab]
def SS(v): return Vector((v[0]*SX, 0.05+(v[1]-0.05)*SY, SB+(v[2]-SB)*SZ))
for i in np.where(_sv)[0]:
    P[i]=np.array(SS(P[i])); o.data.vertices[i].co=Vector(P[i])
# ---- 뼈 정의 (이름, 머리, 꼬리, 부모, 변형여부)
B=[]
def b(n,h,t,p=None,d=True): B.append((n,Vector(h),Vector(t),p,d))
b('Root',(0,0,0),(0,0.6,0),None,False)
b('Hips',(0,0.28,1.28),(0,0.18,1.62),'Root')
b('Spine',(0,0.18,1.62),(0,0.02,1.98),'Hips')
b('Chest',(0,0.02,1.98),(0,0.0,2.55),'Spine')
b('Mask',(0.18,-0.78,2.13),(0.19,-1.08,2.13),'Chest')
for s,k in (('L',-1),('R',1)):
    X=lambda v:(v[0]*k,v[1],v[2])
    if s=='L':
        b('Stair.L1',(-0.88,0.05,2.45),(-0.45,0.02,2.95),'Chest'); b('Stair.L2',(-0.45,0.02,2.95),(0.0,-0.05,3.16),'Stair.L1')
    else:
        b('Stair.R1',(0.88,0.15,2.45),(0.45,0.05,2.95),'Chest'); b('Stair.R2',(0.45,0.05,2.95),(0.0,-0.12,3.18),'Stair.R1')
    b(f'Shoulder.{s}',X((0.3,-0.1,2.3)),X((0.92,-0.2,2.2)),'Chest')
    b(f'UpperArm.{s}',X((0.92,-0.2,2.2)),X((1.1,-0.45,1.3)),f'Shoulder.{s}')
    b(f'Forearm.{s}',X((1.1,-0.45,1.3)),X((1.13,-0.7,0.6)),f'UpperArm.{s}')
    b(f'Hand.{s}',X((1.13,-0.7,0.6)),X((1.13,-0.78,0.08)),f'Forearm.{s}')
    b(f'Pauldron.{s}',X((0.9,-0.08,2.3)),X((0.9,-0.08,2.75)),f'Shoulder.{s}')
    b(f'Sleeve.{s}',X((1.1,-0.4,1.35)),X((1.45,-0.45,0.8)),f'UpperArm.{s}')
    b(f'Thigh.{s}',X((0.36,0.28,1.25)),X((0.43,0.2,0.75)),'Hips')
    b(f'Shin.{s}',X((0.43,0.2,0.75)),X((0.47,0.33,0.25)),f'Thigh.{s}')
    b(f'Foot.{s}',X((0.47,0.33,0.25)),X((0.47,-0.12,0.06)),f'Shin.{s}')
    cx=0.42 if s=='L' else 0.45
    b(f'Cape.{s}1',X((cx,0.55,2.6)),X((cx,0.72,2.1)),'Chest'); b(f'Cape.{s}2',X((cx,0.72,2.1)),X((cx,0.78,1.55)),f'Cape.{s}1'); b(f'Cape.{s}3',X((cx,0.78,1.55)),X((cx,0.8,1.0)),f'Cape.{s}2')
    dx=0.25 if s=='L' else 0.42
    b(f'Drape.{s}1',X((dx,-0.6,2.65)),X((dx,-0.72,2.05)),'Chest'); b(f'Drape.{s}2',X((dx,-0.72,2.05)),X((dx,-0.72,1.45)),f'Drape.{s}1')
    # 조작용(내보내지 않음)
    b(f'IK_Foot.{s}',X((0.47,0.33,0.25)),X((0.47,-0.12,0.06)),'Root',False)
    b(f'IK_Hand.{s}',X((1.13,-0.7,0.6)),X((1.13,-0.78,0.08)),'Root',False)
    b(f'Pole_Knee.{s}',X((0.5,-1.6,0.8)),X((0.5,-1.6,1.0)),'Root',False)
    b(f'Pole_Elbow.{s}',X((1.6,1.3,1.3)),X((1.6,1.3,1.5)),'Root',False)
b('Loin.F1',(0,-0.35,1.6),(0,-0.45,1.2),'Hips'); b('Loin.F2',(0,-0.45,1.2),(0,-0.5,0.82),'Loin.F1')
b('Loin.B1',(0,0.7,1.6),(0,0.8,1.2),'Hips'); b('Loin.B2',(0,0.8,1.2),(0,0.85,0.8),'Loin.B1')
B=[(n,SS(h),SS(t),p,d) if n.startswith('Stair') else (n,h,t,p,d) for n,h,t,p,d in B]
arm=bpy.data.armatures.new('AW_TutorialBoss_Claude_Rig'); ao=bpy.data.objects.new('AW_TutorialBoss_Claude_Rig',arm)
bpy.context.scene.collection.objects.link(ao); bpy.context.view_layer.objects.active=ao
bpy.ops.object.mode_set(mode='EDIT')
for n,h,t,p,d in B:
    e=arm.edit_bones.new(n); e.head=h; e.tail=t; e.use_deform=d
    if p: e.parent=arm.edit_bones[p]; e.use_connect=(e.parent.tail-e.head).length<1e-4 and not n.startswith(('IK','Pole'))
bpy.ops.object.mode_set(mode='OBJECT')
arm.display_type='STICK'; ao.show_in_front=True
for pb in ao.pose.bones: pb.rotation_mode='QUATERNION'
ao.pose.bones['Root'].rotation_mode='XYZ'
# ---- IK
for s in 'LR':
    c=ao.pose.bones[f'Shin.{s}'].constraints.new('IK'); c.target=ao; c.subtarget=f'IK_Foot.{s}'; c.pole_target=ao; c.pole_subtarget=f'Pole_Knee.{s}'; c.chain_count=2
    c=ao.pose.bones[f'Foot.{s}'].constraints.new('COPY_ROTATION'); c.target=ao; c.subtarget=f'IK_Foot.{s}'
    c=ao.pose.bones[f'Forearm.{s}'].constraints.new('IK'); c.target=ao; c.subtarget=f'IK_Hand.{s}'; c.pole_target=ao; c.pole_subtarget=f'Pole_Elbow.{s}'; c.chain_count=2
    c=ao.pose.bones[f'Hand.{s}'].constraints.new('COPY_ROTATION'); c.target=ao; c.subtarget=f'IK_Hand.{s}'; c.influence=0.6
    c=ao.pose.bones[f'Pauldron.{s}'].constraints.new('COPY_ROTATION'); c.target=ao; c.subtarget=f'UpperArm.{s}'; c.influence=0.35
# 극 각도: 휴식 자세 편차가 가장 작은 값
def dev(names):
    bpy.context.view_layer.update(); t=0
    for n in names:
        pb=ao.pose.bones[n]; t+=(pb.matrix.to_3x3()-ao.data.bones[n].matrix_local.to_3x3()).median_scale if False else sum(abs(a-b2) for ra,rb in zip(pb.matrix.to_3x3(),ao.data.bones[n].matrix_local.to_3x3()) for a,b2 in zip(ra,rb))
    return t
for s in 'LR':
    for bn,chain in ((f'Shin.{s}',[f'Thigh.{s}',f'Shin.{s}']),(f'Forearm.{s}',[f'UpperArm.{s}',f'Forearm.{s}'])):
        c=ao.pose.bones[bn].constraints[0]; best=None
        for a in [x*0.5 for x in range(-360,360)]:
            c.pole_angle=math.radians(a); d=dev(chain)
            if best is None or d<best[0]: best=(d,a)
        c.pole_angle=math.radians(best[1]); print('pole',bn,best)
# ---- 가중치
bh={n:(h,t) for n,h,t,p,d in B}
def segd(names,Q):
    out=np.zeros((len(Q),len(names)))
    for j,n in enumerate(names):
        h=np.array(bh[n][0]); t=np.array(bh[n][1]); v=t-h
        u=np.clip(((Q-h)@v)/(v@v),0,1); out[:,j]=np.linalg.norm(Q-(h+u[:,None]*v),axis=1)
    return out
W=[dict() for _ in range(NV)]
x,y,z=P[:,0],P[:,1],P[:,2]
ncl=lab.max()+1
cen=np.array([P[lab==i].mean(0) for i in range(ncl)]); clf=np.array([cl[lab==i].mean() for i in range(ncl)])
ext=np.array([np.linalg.norm(P[lab==i].max(0)-P[lab==i].min(0)) for i in range(ncl)])
stair=_st
sv=stair[lab]
# 몸통·팔·다리 그룹 (표면거리 = 축거리 - 반경)
groups={'T':(['Hips','Spine','Chest'],0.55)}
for s in 'LR':
    groups['A'+s]=([f'Shoulder.{s}',f'UpperArm.{s}',f'Forearm.{s}',f'Hand.{s}'],0.32)
    groups['G'+s]=([f'Thigh.{s}',f'Shin.{s}',f'Foot.{s}'],0.26)
gk=list(groups); gd=np.stack([segd(groups[g][0],P).min(1)-groups[g][1] for g in gk],1)
own=gd.argmin(1)
def limbw(idx,names,anchor,pw=6):
    D=segd(names+([anchor] if anchor else []),P[idx])+0.03
    w=1/D**pw; w/=w.sum(1,keepdims=True); return names+([anchor] if anchor else []),w
body=np.zeros((NV,0)); BW=[None]*NV
anch={'T':None,'AL':'Chest','AR':'Chest','GL':'Hips','GR':'Hips'}
bodyW=[dict() for _ in range(NV)]
for gi,g in enumerate(gk):
    idx=np.where(own==gi)[0]
    if not len(idx): continue
    names,w=limbw(idx,groups[g][0],anch[g])
    if g[0]=='A': w[:,-1]*=0.25; w/=w.sum(1,keepdims=True)
    for r,i in enumerate(idx):
        bodyW[i]={names[j]:w[r,j] for j in range(len(names)) if w[r,j]>0.01}
# 특수 부위
for i in range(NV): W[i]=dict(bodyW[i])
def setall(m,bone):
    for i in np.where(m)[0]: W[i]={bone:1.0}
for nm,lo,hi in [('Stair.L1',-9,-0.63),('Stair.L2',-0.63,0),('Stair.R2',0,0.63),('Stair.R1',0.63,9)]:
    isl=np.where(stair&(cen[:,0]>=lo)&(cen[:,0]<hi))[0]; setall(np.isin(lab,isl),nm)
mask=(np.linalg.norm(P-np.array([0.19,-0.95,2.13]),axis=1)<0.2)&(y<-0.82)
setall(mask,'Mask')
for s,k in (('L',-1),('R',1)):
    isl=np.where(~stair&(clf<0.5)&(cen[:,0]*k>0.62)&(cen[:,2]>2.2))[0]; setall(np.isin(lab,isl)&~sv,f'Pauldron.{s}')
# 천 사슬: 위쪽은 몸, 아래로 갈수록 천 뼈
def chain(m,names,ztop,zbot,soft=0.25):
    m=m&~sv&~mask&(clf[lab]>0.5)
    idx=np.where(m)[0]
    if not len(idx): return
    D=segd(names,P[idx])+0.03; w=1/D**4; w/=w.sum(1,keepdims=True)
    t=np.clip((ztop-P[idx,2])/(ztop-zbot),0,1); sm=np.clip(t/soft,0,1); sm=sm*sm*(3-2*sm)
    for r,i in enumerate(idx):
        d={k2:v*(1-sm[r]) for k2,v in W[i].items()}
        for j,n in enumerate(names): d[n]=d.get(n,0)+w[r,j]*sm[r]
        W[i]=d
loinF=cl&(abs(x)<0.55)&(y<0.15)&(z>0.8)&(z<1.7); loinB=cl&(abs(x)<0.55)&(y>0.3)&(z>0.8)&(z<1.6)
chain(loinF,['Loin.F1','Loin.F2'],1.6,0.85); chain(loinB,['Loin.B1','Loin.B2'],1.6,0.85)
for s,k in (('L',-1),('R',1)):
    cape=cl&(y>0.3)&(z>0.9)&(z<2.9)&(x*k>0)&(x*k<0.95)&~loinB
    chain(cape,[f'Cape.{s}1',f'Cape.{s}2',f'Cape.{s}3'],2.65,1.0,0.2)
    drape=cl&(y<-0.3)&(z>1.4)&(z<2.7)&(x*k>0)&(x*k<0.75)&~mask
    chain(drape,[f'Drape.{s}1',f'Drape.{s}2'],2.6,1.5,0.3)
    # 팔 천의 늘어진 끝 (팔 축에서 먼 정점)
    ga=gk.index('A'+s); am=cl&(own==ga)&(clf[lab]>0.5)
    da=segd([f'UpperArm.{s}',f'Forearm.{s}'],P).min(1)
    for i in np.where(am&(da>0.36)&(z>0.7)&(z<2.0))[0]:
        f=min(1,(da[i]-0.36)/0.2)*0.4
        d={k2:v*(1-f) for k2,v in W[i].items()}; d[f'Sleeve.{s}']=d.get(f'Sleeve.{s}',0)+f; W[i]=d
# 단단한 돌 조각: 섬 단위로 평균 → 형태 유지
rigid=(clf<0.3)&(ext<0.9)&~stair
print('big stone islands',((clf<0.3)&(ext>=0.9)).sum(),'rigid',rigid.sum())
for isl in np.where(rigid)[0]:
    idx=np.where(lab==isl)[0]; acc={}
    for i in idx:
        for k2,v in W[i].items(): acc[k2]=acc.get(k2,0)+v
    t=sum(acc.values()); acc={k2:v/t for k2,v in acc.items()}
    # 작은 조각은 가장 강한 뼈 하나에만 → 관절에서도 찌그러지지 않음
    if ext[isl]<0.45: top=max(acc,key=acc.get); acc={top:1.0}
    for i in idx: W[i]=dict(acc)
# 큰 섬·천은 이웃 평균으로 부드럽게
bm=bmesh.new(); bm.from_mesh(o.data); bm.verts.ensure_lookup_table()
nb=[[e.other_vert(v).index for e in v.link_edges] for v in bm.verts]; bm.free()
soft=~(rigid[lab]|sv|mask)
pa=np.zeros(NV,bool)
for s in 'LR':
    isl=np.where(~stair&(clf<0.5)&(cen[:,0]*(1 if s=='R' else -1)>0.62)&(cen[:,2]>2.2))[0]; pa|=np.isin(lab,isl)
soft&=~pa
for it in range(3):
    NW=list(W)
    for i in np.where(soft)[0]:
        acc=dict(W[i])
        for j in nb[i]:
            for k2,v in W[j].items(): acc[k2]=acc.get(k2,0)+v
        t=sum(acc.values()); NW[i]={k2:v/t for k2,v in acc.items()}
    W=NW
# 최대 4개, 정규화 후 기록
for n,h,t,p,d in B:
    if d: o.vertex_groups.new(name=n)
cnt=np.zeros(NV,int)
for i in range(NV):
    it=sorted(W[i].items(),key=lambda a:-a[1])[:4]; it=[a for a in it if a[1]>0.02]; t=sum(v for _,v in it)
    cnt[i]=len(it)
    for k2,v in it: o.vertex_groups[k2].add([i],v/t,'REPLACE')
print('influences',np.bincount(cnt))
o.parent=ao; md=o.modifiers.new('Armature','ARMATURE'); md.object=ao
np.save('D:/AW_ClaudeBoss/rigid.npy',np.stack([rigid[lab],sv,cl,mask,pa]))
bpy.context.scene.name='AW_TutorialBoss_Claude_Rig'
bpy.context.scene.render.fps=60
bpy.ops.wm.save_as_mainfile(filepath='D:/AW_ClaudeBoss/Rig.blend')
print('saved')
