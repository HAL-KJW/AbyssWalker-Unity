# 1단계: 조작 키 입력 → IK 포함 결과를 프레임별로 구워 pickle 저장 + 도달 오차 검사
import sys, math, pickle
sys.path.insert(0, 'D:/AW_ClaudeBoss')
import bpy
from mathutils import Euler, Vector, Quaternion
import importlib, poses, lib
importlib.reload(poses)
from lib import qw, lw

bpy.ops.wm.open_mainfile(filepath='D:/AW_ClaudeBoss/Rig.blend')
ao = bpy.data.objects['AW_TutorialBoss_Claude_Rig']
me = bpy.data.objects['TutorialBoss_Skin']
me.modifiers['Armature'].show_viewport = False
sc = bpy.context.scene
ONLY = sys.argv[sys.argv.index('--') + 1:] if '--' in sys.argv else []

CTRL = ['Root', 'Hips', 'Spine', 'Chest', 'Mask', 'Shoulder.L', 'Shoulder.R', 'Stair.L1', 'Stair.L2', 'Stair.R1', 'Stair.R2',
        'IK_Hand.L', 'IK_Hand.R', 'IK_Foot.L', 'IK_Foot.R', 'Pole_Elbow.L', 'Pole_Elbow.R', 'Pole_Knee.L', 'Pole_Knee.R']
DEF = [b.name for b in ao.data.bones if b.use_deform] + ['Root']
REST = {}
for n in CTRL:
    if n.startswith(('IK_', 'Pole_')):
        REST[n] = ao.data.bones[n].head_local.copy()
IPO = {'B': ('BEZIER', 'AUTO'), 'L': ('LINEAR', 'AUTO'), 'I': ('QUAD', 'EASE_IN'), 'O': ('QUAD', 'EASE_OUT')}


def values(pose, n):
    v = pose.get(n, {})
    if n == 'Root':
        return ('e', [math.radians(a) for a in v.get('e', (0, 0, 0))])
    rot = qw(ao, n, v['r']) if 'r' in v else Quaternion()
    if 'p' in v:
        loc = lw(ao, n, Vector(v['p']) - REST[n])
    else:
        loc = lw(ao, n, v.get('l', (0, 0, 0)))
    return ('q', loc, rot)


def author(name, c):
    act = bpy.data.actions.new(name + '_Ctrl'); act.use_fake_user = True
    ao.animation_data_create(); ao.animation_data.action = act
    slot = ao.animation_data.action_slot
    prevq = {}
    curves = {}

    def fc(path, i, g):
        k = (path, i)
        if k not in curves:
            curves[k] = act.fcurve_ensure_for_datablock(ao, path, index=i, group_name=g)
        return curves[k]
    for f, pose, ip in c['keys']:
        for n in CTRL:
            pth = f'pose.bones["{n}"]'
            val = values(pose, n)
            if val[0] == 'e':
                items = [(pth + '.rotation_euler', val[1])]
            else:
                q = val[2]
                if n in prevq and prevq[n].dot(q) < 0: q = -q
                prevq[n] = q
                items = [(pth + '.location', val[1]), (pth + '.rotation_quaternion', q)]
            for path, vec in items:
                for i, x in enumerate(vec):
                    kp = fc(path, i, n).keyframe_points.insert(f, x, options={'FAST'})
                    kp.interpolation, kp.easing = IPO[ip]
    for cu in curves.values(): cu.update()
    return act


# 접지 보정용 대리점: 정점을 주 뼈의 휴식 공간 좌표로 저장
import numpy as np
_vg = {g.index: g.name for g in me.vertex_groups}
_rng = np.random.default_rng(0)
PROXY = {}
for v in me.data.vertices:
    if not v.groups: continue
    g = max(v.groups, key=lambda x: x.weight); bn = _vg[g.group]
    if bn.startswith(('Stair', 'Cape', 'Loin', 'Drape', 'Sleeve')): continue
    PROXY.setdefault(bn, []).append(v.co.copy())
for bn in list(PROXY):
    inv = ao.data.bones[bn].matrix_local.inverted()
    PROXY[bn] = np.array([tuple(inv @ p) + (1.0,) for p in PROXY[bn]])
LIMB = {'Hand.L': 'IK_Hand.L', 'Hand.R': 'IK_Hand.R', 'Foot.L': 'IK_Foot.L', 'Foot.R': 'IK_Foot.R'}


def lowest(names):
    m = 9
    for bn in names:
        if bn not in PROXY: continue
        M = ao.pose.bones[bn].matrix
        z = PROXY[bn] @ np.array(M[2])
        m = min(m, float(z.min()))
    return m


def ground_fix():
    # 주먹·발이 바닥 아래면 IK 목표를, 몸통·다리·팔뚝이면 골반을 올림
    for _ in range(3):
        moved = False
        for bn, ik in LIMB.items():
            z = lowest([bn])
            if z < -0.01:
                pb = ao.pose.bones[ik]; pb.location = pb.location + lw(ao, ik, (0, 0, -z)); moved = True
        if moved: bpy.context.view_layer.update()
        z = lowest([n for n in PROXY if n not in LIMB])
        if z < -0.01:
            pb = ao.pose.bones['Hips']
            up = (ao.pose.bones['Root'].matrix @ (ao.data.bones['Root'].matrix_local.inverted() @ ao.data.bones['Hips'].matrix_local)).to_3x3().inverted() @ Vector((0, 0, -z))
            pb.location = pb.location + up; bpy.context.view_layer.update(); moved = True
        if not moved: break


def bake(name, c):
    L = c['length']
    out = {n: [] for n in DEF}
    err = []
    for f in range(0, L + 1):
        sc.frame_set(f)
        ground_fix()
        for n in DEF:
            pb = ao.pose.bones[n]
            m = ao.convert_space(pose_bone=pb, matrix=pb.matrix, from_space='POSE', to_space='LOCAL')
            if n == 'Root':
                out[n].append((tuple(m.to_translation()), tuple(m.to_euler('XYZ', Euler(out[n][-1][1]) if out[n] else Euler()))))
            else:
                q = m.to_quaternion()
                if out[n] and Quaternion(out[n][-1][1]).dot(q) < 0: q = -q
                out[n].append((tuple(m.to_translation()), tuple(q)))
        # 도달 오차와 주먹·발 높이
        for s in 'LR':
            fa = ao.pose.bones[f'Forearm.{s}']; ik = ao.pose.bones[f'IK_Hand.{s}']
            sh = ao.pose.bones[f'Shin.{s}']; ikf = ao.pose.bones[f'IK_Foot.{s}']
            hand = ao.pose.bones[f'Hand.{s}']; foot = ao.pose.bones[f'Foot.{s}']
            err.append((f, s, (fa.tail - ik.head).length, (sh.tail - ikf.head).length, hand.tail.z, foot.head.z))
    return out, err


DATA = {}
try:
    DATA = pickle.load(open('D:/AW_ClaudeBoss/baked.pkl', 'rb')) if ONLY else {}
except Exception:
    DATA = {}
for name, c in poses.CLIPS.items():
    if ONLY and name not in ONLY: continue
    author(name, c)
    out, err = bake(name, c)
    DATA[name] = dict(frames=out, length=c['length'], loop=c['loop'], noise=c['noise'], p2=c['p2'], desc=c['desc'])
    wa = max(err, key=lambda e: e[2]); wf = max(err, key=lambda e: e[3]); lo = min(err, key=lambda e: e[4])
    print(f'{name:22s} 손 도달오차 {wa[2]:.2f}(f{wa[0]}{wa[1]}) 발 {wf[3]:.2f}(f{wf[0]}{wf[1]}) 주먹최저 {lo[4]:.2f}(f{lo[0]}{lo[1]})')
pickle.dump(DATA, open('D:/AW_ClaudeBoss/baked.pkl', 'wb'))
bpy.ops.wm.save_as_mainfile(filepath='D:/AW_ClaudeBoss/Ctrl.blend')
