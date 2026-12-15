# 2단계: 떨림·천/계단 관성·사망 시 계단 분리 → 최종 FK 액션 + 미리보기 연결 액션
import sys, math, pickle, random
sys.path.insert(0, 'D:/AW_ClaudeBoss')
import bpy
from mathutils import Matrix, Vector, Quaternion, Euler

bpy.ops.wm.open_mainfile(filepath='D:/AW_ClaudeBoss/Rig.blend')
ao = bpy.data.objects['AW_TutorialBoss_Claude_Rig']
me = bpy.data.objects['TutorialBoss_Skin']
DATA = pickle.load(open('D:/AW_ClaudeBoss/baked.pkl', 'rb'))
FPS = 60
DT = 1.0 / FPS

# ---- 조작 뼈·제약 제거 → 내보내기용 순수 FK 리그
for pb in ao.pose.bones:
    for c in list(pb.constraints): pb.constraints.remove(c)
bpy.context.view_layer.objects.active = ao
bpy.ops.object.mode_set(mode='EDIT')
for e in list(ao.data.edit_bones):
    if e.name.startswith(('IK_', 'Pole_')): ao.data.edit_bones.remove(e)
bpy.ops.object.mode_set(mode='OBJECT')
for a in list(bpy.data.actions): bpy.data.actions.remove(a)
BONES = [b.name for b in ao.data.bones]
PAR = {b.name: (b.parent.name if b.parent else None) for b in ao.data.bones}
MR = {b.name: b.matrix_local.copy() for b in ao.data.bones}
REL = {n: (MR[PAR[n]].inverted() @ MR[n] if PAR[n] else MR[n]) for n in BONES}
LEN = {b.name: b.length for b in ao.data.bones}
ORDER = []
def _add(n):
    if n in ORDER: return
    if PAR[n]: _add(PAR[n])
    ORDER.append(n)
for n in BONES: _add(n)


def basis(n, fr):
    loc, rot = fr
    r = Euler(rot).to_matrix() if n == 'Root' else Quaternion(rot).to_matrix()
    return Matrix.Translation(loc) @ r.to_4x4()


def fk(frame, only=None):
    M = {}
    for n in ORDER:
        b = REL[n] @ basis(n, frame[n])
        M[n] = (M[PAR[n]] @ b) if PAR[n] else b
    return M


def frames_of(clipdata):
    # clip['frames'] = {bone: [(loc,rot)...]} → 프레임 리스트 [{bone:(loc,rot)}]
    fr = clipdata['frames']; L = len(next(iter(fr.values())))
    out = []
    for i in range(L):
        d = {}
        for n in BONES:
            d[n] = fr[n][i] if n in fr else ((0, 0, 0), (1, 0, 0, 0))
        out.append(d)
    return out


# ---- 떨림(억눌린 분노): 국소 회전 잡음
def add_noise(frames, specs, loop, seed):
    L = len(frames) - 1
    rnd = random.Random(seed)
    for (f0, f1, bones, amp, hz) in specs:
        amp, hz = amp * 0.45, min(hz * 0.5, 5.5)  # 돌덩이: 잘게 떨지 않고 힘주며 버티는 정도
        if loop:
            cyc = max(1, round(hz * L / FPS)); hz = cyc * FPS / L
        for bn in bones:
            n = {'IK_Hand.L': 'Hand.L', 'IK_Hand.R': 'Hand.R'}.get(bn, bn)
            if n not in BONES or n.startswith('Stair'): continue
            ph = [rnd.random() * 6.283 for _ in range(6)]
            sc = 0.35 if n == 'Hips' else 1.0
            for f in range(max(0, f0), min(L, f1) + 1):
                if loop and f0 <= 0 and f1 >= L: env = 1
                else:
                    a = min(1, (f - f0) / 6.0, (f1 - f) / 6.0); env = max(0, a) ** 2 * (3 - 2 * max(0, a))
                t = f / FPS
                e = [math.radians(amp * sc * env * (0.7 * math.sin(2 * math.pi * hz * t + ph[i]) +
                                                    0.3 * math.sin(2 * math.pi * hz * 2.13 * t + ph[i + 3]))) for i in range(3)]
                loc, rot = frames[f][n]
                if n == 'Root': continue
                q = Quaternion(rot) @ Euler(e).to_quaternion()
                frames[f][n] = (loc, tuple(q))


# ---- 2차 움직임: 꼬리 점 스프링 (월드 기준)
CH = [  # 사슬, 강성, 감쇠비, 중력쪽 매달림, 충돌 대상
    (['Stair.L1', 'Stair.L2'], 2600, 1.1, 0.0, []),
    (['Stair.R1', 'Stair.R2'], 2600, 1.1, 0.0, []),
    (['Cape.L1', 'Cape.L2', 'Cape.L3'], 95, 0.42, 0.3, ['torso', 'thigh']),
    (['Cape.R1', 'Cape.R2', 'Cape.R3'], 95, 0.42, 0.3, ['torso', 'thigh']),
    (['Loin.F1', 'Loin.F2'], 130, 0.45, 0.25, ['thigh', 'shin']),
    (['Loin.B1', 'Loin.B2'], 120, 0.45, 0.25, ['thigh', 'shin']),
    (['Drape.L1', 'Drape.L2'], 110, 0.45, 0.25, ['torso', 'arm']),
    (['Drape.R1', 'Drape.R2'], 110, 0.45, 0.25, ['torso', 'arm']),
    (['Sleeve.L'], 150, 0.4, 0.1, []),
    (['Sleeve.R'], 150, 0.4, 0.1, []),
]
CAPS = {'torso': [('Hips', 0.55), ('Spine', 0.6), ('Chest', 0.62)],
        'thigh': [('Thigh.L', 0.34), ('Thigh.R', 0.34)], 'shin': [('Shin.L', 0.30), ('Shin.R', 0.30)],
        'arm': [('UpperArm.L', 0.33), ('UpperArm.R', 0.33), ('Forearm.L', 0.33), ('Forearm.R', 0.33)]}
MAXDEV = {'Stair': math.radians(3)}


def seg_push(p, a, b, r):
    ab = b - a; t = max(0, min(1, (p - a).dot(ab) / max(ab.length_squared, 1e-9))); c = a + ab * t
    d = p - c
    if d.length < r:
        return c + (d.normalized() if d.length > 1e-6 else Vector((0, -1, 0))) * r
    return p


def simulate(frames, objm=None, loop=False, skip=None):
    """frames: [{bone:(loc,rot)}] 목표(작성된) 값. 사슬 뼈 로컬 회전을 덮어씀."""
    L = len(frames)
    state = {}
    passes = 2 if loop else 1
    down = Vector((0, 0, -1))
    for ps in range(passes):
        for f in range(L):
            O = objm[f] if objm else Matrix()
            M = fk(frames[f])
            W = {n: O @ m for n, m in M.items()}
            Wfix = dict(W)
            for chain, k, zeta, hang, coll in CH:
                c = 2 * zeta * math.sqrt(k)
                for n in chain:
                    if skip and skip(n, f):
                        continue
                    par = PAR[n]
                    PW = Wfix[par]
                    goal = PW @ REL[n] @ basis(n, frames[f][n])
                    head = goal.translation.copy(); tg = goal @ Vector((0, LEN[n], 0))
                    dirg = (tg - head).normalized()
                    if hang > 0:
                        dirg = (dirg * (1 - hang) + down * hang).normalized()
                    tgt = head + dirg * LEN[n]
                    if n not in state or (f == 0 and ps == 0):
                        state[n] = [tgt.copy(), Vector((0, 0, 0))]
                    p, v = state[n]
                    for _ in range(4):
                        h = DT / 4
                        acc = (tgt - p) * k - v * c
                        v = v + acc * h; p = p + v * h
                        d = p - head
                        p = head + d.normalized() * LEN[n]
                        v = v - d.normalized() * v.dot(d.normalized())
                    for cn in coll:
                        for bn, r in CAPS[cn]:
                            p = seg_push(p, W[bn].translation, W[bn] @ Vector((0, LEN[bn], 0)), r)
                    if p.z < 0.04: p.z = 0.04  # 바닥 충돌
                    p = head + (p - head).normalized() * LEN[n]
                    # 최대 편차 제한(계단)
                    cur = (tg - head).normalized(); nd = (p - head).normalized()
                    lim = MAXDEV.get(n.split('.')[0])
                    if lim and cur.angle(nd) > lim:
                        ax = cur.cross(nd).normalized(); nd = Quaternion(ax, lim) @ cur; p = head + nd * LEN[n]
                    state[n] = [p, v]
                    dq = cur.rotation_difference((p - head).normalized())
                    newW = Matrix.Translation(head) @ dq.to_matrix().to_4x4() @ Matrix.Translation(-head) @ goal
                    Wfix[n] = newW
                    if ps == passes - 1:
                        loc = (PW @ REL[n]).inverted() @ newW
                        frames[f][n] = (tuple(loc.to_translation()), tuple(loc.to_quaternion()))
    return frames


# ---- 사망: 계단이 등에서 떨어져 바닥에 남음
# 계단 조각의 정점(뼈 휴식 공간) - 바닥 높이 계산용
STV = {}
_vg = {g.index: g.name for g in me.vertex_groups}
for v in me.data.vertices:
    for g in v.groups:
        nm = _vg[g.group]
        if nm.startswith('Stair') and g.weight > 0.5:
            STV.setdefault(nm, []).append(MR[nm].inverted() @ v.co)
DETACH = {'Stair.L2': 32, 'Stair.R2': 37, 'Stair.L1': 44, 'Stair.R1': 49}


def death_stairs(frames, objm=None):
    """비명 중 무거운 돌 계단이 등에서 미끄러져 뒤로 넘어지며 떨어진다(튀어 오르지 않음)."""
    G = 9.8
    for n, fd in DETACH.items():
        side = -1 if '.L' in n else 1
        O = lambda f: (objm[f] if objm else Matrix())
        Ma = O(fd) @ fk(frames[fd])[n]; Mb = O(fd - 2) @ fk(frames[fd - 2])[n]
        p0 = Ma.translation.copy(); v0 = (Ma.translation - Mb.translation) / (2 * DT)
        v0.z = min(v0.z, 0.0)  # 위로 튀지 않게
        ox = O(fd).to_3x3() @ Vector((side, 0, 0)); fy = O(fd).to_3x3() @ Vector((0, -1, 0))
        v0 += ox * 0.35 - fy * 1.3  # 등 뒤로 미끄러져 떨어짐
        q0 = Ma.to_quaternion()
        # 눕는 자세: 바깥쪽으로 75도 넘어간 원래 방향
        R1 = O(fd).to_3x3() @ Matrix.Rotation(math.radians(-70), 3, 'X') @ Matrix.Rotation(math.radians(side * 12), 3, 'Y') @ MR[n].to_3x3()
        q1 = R1.to_quaternion()
        if q0.dot(q1) < 0: q1 = -q1
        zmin = min((R1 @ v).z for v in STV[n])
        zg = -zmin + 0.01
        tl = (v0.z + math.sqrt(max(0, v0.z ** 2 + 2 * G * (p0.z - zg)))) / G  # 착지 시간
        fl = fd + max(8, round(tl * FPS))
        pl = p0 + Vector((v0.x, v0.y, 0)) * tl; pl.z = zg
        for f in range(fd, len(frames)):
            if f <= fl:
                t = (f - fd) / FPS; u = min(1, t / tl)
                pos = p0 + Vector((v0.x, v0.y, 0)) * t; pos.z = max(zg, p0.z + v0.z * t - 0.5 * G * t * t)
                rot = q0.slerp(q1, u * u)
            else:
                t = (f - fl) / FPS
                slide = 0.25 * (1 - math.exp(-t * 10))  # 짧게 끌리며 멈춤
                hv = Vector((v0.x, v0.y, 0)); hv = hv.normalized() if hv.length > 1e-4 else Vector()
                pos = pl + hv * slide
                rot = q1 @ Quaternion(Vector((0, 1, 0)), math.radians(-side * 2.5 * math.exp(-t * 12)))
            Wd = Matrix.Translation(pos) @ rot.to_matrix().to_4x4()
            M = fk(frames[f])
            PW = O(f) @ M[PAR[n]]
            loc = (PW @ REL[n]).inverted() @ Wd
            frames[f][n] = (tuple(loc.to_translation()), tuple(loc.to_quaternion()))
    return lambda n, f: n.startswith('Stair') and f >= DETACH.get(n, 9999)


# ---- 액션 쓰기
def write_action(name, frames, objm=None):
    act = bpy.data.actions.new(name); act.use_fake_user = True
    ao.animation_data_create(); ao.animation_data.action = act
    cur = {}
    def fc(path, i, g):
        k = (path, i)
        if k not in cur: cur[k] = act.fcurve_ensure_for_datablock(ao, path, index=i, group_name=g)
        return cur[k]
    L = len(frames)
    for n in BONES:
        pth = f'pose.bones["{n}"]'
        locs = [frames[f][n][0] for f in range(L)]; rots = [frames[f][n][1] for f in range(L)]
        # 쿼터니언 부호 연속
        if n != 'Root':
            for f in range(1, L):
                if Quaternion(rots[f]).dot(Quaternion(rots[f - 1])) < 0: rots[f] = tuple(-x for x in rots[f])
        for path, vals in ((pth + '.location', locs), (pth + ('.rotation_euler' if n == 'Root' else '.rotation_quaternion'), rots)):
            for i in range(len(vals[0])):
                cu = fc(path, i, n); kps = cu.keyframe_points; kps.add(L)
                co = []
                for f in range(L): co += [f, vals[f][i]]
                kps.foreach_set('co', co)
                kps.foreach_set('interpolation', [bpy.types.Keyframe.bl_rna.properties['interpolation'].enum_items['LINEAR'].value] * L)
                cu.update()
    if objm:
        for path, get, cnt in (('location', lambda m: m.to_translation(), 3), ('rotation_euler', None, 3)):
            pass
        eul = None
        locs = []; rots = []
        for m in objm:
            locs.append(m.to_translation()); e = m.to_euler('XYZ', eul) if eul else m.to_euler('XYZ'); eul = e; rots.append(e)
        for path, vals in (('location', locs), ('rotation_euler', rots)):
            for i in range(3):
                cu = fc(path, i, 'Object'); kps = cu.keyframe_points; kps.add(L)
                co = []
                for f in range(L): co += [f, vals[f][i]]
                kps.foreach_set('co', co); cu.update()
    act.frame_range = (0, L - 1); act.use_frame_range = True
    return act


FINAL = {}
for name, cd in DATA.items():
    fr = frames_of(cd)
    add_noise(fr, cd['noise'], cd['loop'], hash(name) % 1000)
    FINAL[name] = [dict(x) for x in fr]  # 미리보기용 (관성 전)
    skip = death_stairs(fr) if name == 'Death' else None
    if name == 'Stairs_P2':
        simulate(fr, loop=True)
    else:
        simulate(fr, loop=cd['loop'], skip=skip)
    write_action(name, fr)
    print('clip', name, len(fr))
pickle.dump(FINAL, open('D:/AW_ClaudeBoss/tmp/final_pre.pkl', 'wb'))
# ================= 미리보기: 전체 동작 연결 =================
import json
# (클립, 길이(None=전체), 옵션) 옵션: lab 자막, turn 회전(도), spd 이동(m/s), leap (거리), p2g 2페이즈 계단 덮어쓰기, tel 예고
SEQ = [
    ('Idle', 120, dict(lab='대기 · 억눌린 숨 (1페이즈)')),
    ('Run', 96, dict(lab='추격', spd=4.0, turn=30, xf=8)),
    ('Idle', 30, dict(xf=8)),
    ('Slam_Windup', None, dict(lab='근거리 · 내려찍기 2연타', tel=('rect', 5, 3.5), turn=-10)),
    ('Slam_Strike', None, {}),
    ('Slam_ReWindup', None, dict(turn=25, tel=('rect', 5, 3.5))),
    ('Slam_Strike', None, {}),
    ('Slam_Recover', None, {}),
    ('Sweep_Windup', None, dict(lab='근거리 · 휩쓸기', tel=('circle', 3.8))),
    ('Sweep_Spin', None, {}),
    ('Sweep_Recover', None, {}),
    ('Charge_Windup', None, dict(lab='원거리 · 돌진', turn=55, tel=('rect', 15, 2.6))),
    ('Charge_Run', 47, dict(spd=19.0)),
    ('Charge_Stop', None, {}),
    ('Charge_Recover', None, {}),
    ('Leap_Windup', None, dict(lab='원거리 · 도약', turn=-120, tel=('land', 7, 3.0))),
    ('Leap_Air', None, dict(leap=7.0)),
    ('Leap_Land', None, {}),
    ('Leap_Recover', None, {}),
    ('Hit', None, dict(lab='피격')),
    ('Idle', 24, {}),
    ('Enrage', None, dict(lab='2페이즈 전환 · 계단 아치가 갈라짐')),
    ('Idle_P2', 120, dict(lab='대기 (2페이즈)')),
    ('Slam_Windup', None, dict(lab='2페이즈 · 내려찍기 3연타', p2g=True, tel=('rect', 5, 3.5), xf=10, turn=20)),
    ('Slam_Strike', None, dict(p2g=True)),
    ('Slam_ReWindup', None, dict(p2g=True, turn=-25, tel=('rect', 5, 3.5))),
    ('Slam_Strike', None, dict(p2g=True)),
    ('Slam_HeavyWindup', None, dict(turn=15, tel=('rect', 6.75, 4.725), xf=6)),
    ('Slam_HeavyStrike', None, {}),
    ('Slam_HeavyRecover', None, {}),
    ('Sweep_Windup', None, dict(lab='2페이즈 · 휩쓸기 왕복', p2g=True, tel=('circle', 3.8), xf=10)),
    ('Sweep_Spin', None, dict(p2g=True)),
    ('Sweep_ReverseWindup', None, dict(tel=('circle', 3.8), xf=6)),
    ('Sweep_ReverseSpin', None, {}),
    ('Sweep_ReverseRecover', None, {}),
    ('Charge_Windup', None, dict(lab='2페이즈 · 돌진 → 재돌진 → 벽 충돌', p2g=True, turn=-50, tel=('rect', 15, 2.6), xf=10)),
    ('Charge_Run', 47, dict(spd=19.0, p2g=True)),
    ('Charge_Stop', None, dict(p2g=True)),
    ('Charge_ReWindup', None, dict(turn=150, tel=('rect', 9.5, 2.6), xf=6)),
    ('Charge_Run', 30, dict(spd=19.0, p2g=True, wall=True)),
    ('Charge_Crash', None, dict(p2g=True, xf=2)),
    ('Charge_GetUp', None, dict(p2g=True)),
    ('Leap_Windup', None, dict(lab='2페이즈 · 도약 + 원형 충격파', p2g=True, turn=-150, tel=('land', 7, 3.0), xf=10)),
    ('Leap_Air', None, dict(leap=7.0, p2g=True)),
    ('Leap_LandShock', None, dict(tel=('ring', 1.0, 9.0), xf=2)),
    ('Leap_Recover', None, dict(p2g=True)),
    ('Death', None, dict(lab='사망 · 비명 속에 계단이 떨어지고 힘이 빠짐', xf=8)),
    ('Death', 60, dict(hold=True)),
]
STP2 = FINAL['Stairs_P2']
STB = ['Stair.L1', 'Stair.L2', 'Stair.R1', 'Stair.R2']


def blend(a, b, t):
    d = {}
    for n in BONES:
        la, ra = a[n]; lb, rb = b[n]
        if n == 'Root':
            r = tuple(ra[i] + (rb[i] - ra[i]) * t for i in range(3))
        else:
            qa, qb = Quaternion(ra), Quaternion(rb)
            if qa.dot(qb) < 0: qb = -qb
            r = tuple(qa.slerp(qb, t))
        d[n] = (tuple(la[i] + (lb[i] - la[i]) * t for i in range(3)), r)
    return d


PF, OM, LABS, TELS = [], [], [], []
pos = Vector((0, 0, 0)); yaw = math.radians(20); rootoff = 0.0
death_at = None; wall = None
for si, (clip, n, o) in enumerate(SEQ):
    F = FINAL[clip]; L = len(F) - 1
    if o.get('hold'):
        n = n; F = [FINAL['Death'][-1]] * 2; L = 1
    cnt = n if n else L
    start = len(PF)
    if o.get('lab'): LABS.append((start, o['lab']))
    if clip == 'Death' and not o.get('hold'): death_at = start
    turn = math.radians(o.get('turn', 0)); y0 = yaw
    xf = o.get('xf', 0); prev = PF[-1] if PF else None
    # 루트 회전 누적 보정
    first = F[1 if PF else 0]
    if prev is not None:
        rootoff = round((prev['Root'][1][2] - (F[0]['Root'][1][2] + rootoff)) / (2 * math.pi)) * 2 * math.pi + rootoff
    lp0 = pos.copy()
    for i in range(1, cnt + 1) if PF else range(0, cnt + 1):
        k = (i % L if (DATA.get(clip, {}).get('loop') and n) else min(i, L)) if not o.get('hold') else 1
        if DATA.get(clip, {}).get('loop') and n and k == 0: k = L
        fr = {b: (v[0], v[1]) for b, v in F[k].items()}
        r = fr['Root']; fr['Root'] = (r[0], (r[1][0], r[1][1], r[1][2] + rootoff))
        if o.get('p2g'):
            j = len(PF) % (len(STP2) - 1)
            for b in STB:
                q = Quaternion(fr[b][1]) @ Quaternion(STP2[j][b][1])
                fr[b] = (fr[b][0], tuple(q))
        if prev is not None and xf and i <= xf:
            t = i / (xf + 1); t = t * t * (3 - 2 * t)
            fr = blend(prev, fr, t)
        PF.append(fr)
        # 오브젝트 이동
        tt = min(1, i / 8.0); yaw = y0 + turn * (tt * tt * (3 - 2 * tt))
        fwd = Vector((math.sin(yaw), -math.cos(yaw), 0))
        h = 0
        if o.get('spd'): pos = pos + fwd * o['spd'] / FPS
        if o.get('leap'):
            t = i / cnt; pos = lp0 + fwd * o['leap'] * t; h = 4 * 4.0 * t * (1 - t)
        OM.append(Matrix.Translation(pos + Vector((0, 0, h))) @ Matrix.Rotation(yaw, 4, 'Z'))
    end = len(PF) - 1
    fwd = Vector((math.sin(yaw), -math.cos(yaw), 0))
    if o.get('tel'):
        t = o['tel']
        if t[0] == 'rect': TELS.append(dict(k='rect', s=start, e=end, p=tuple(pos), yaw=yaw, L=t[1], W=t[2]))
        if t[0] == 'circle': TELS.append(dict(k='circle', s=start, e=end, p=tuple(pos), r=t[1]))
        if t[0] == 'land':
            TELS.append(dict(k='circle', s=start, e=end + 36, p=tuple(pos + fwd * t[1]), r=t[2]))
        if t[0] == 'ring': TELS.append(dict(k='ring', s=start, e=end, p=tuple(pos), r0=t[1], r1=t[2], dur=60))
    if o.get('wall'):
        wall = dict(s=start - 60, p=tuple(pos + fwd * 1.6), yaw=yaw)
print('preview frames', len(PF))
skip = None
DL = len(FINAL['Death'])
if death_at is not None:
    sub = PF[death_at:death_at + DL]
    sk = death_stairs(sub, OM[death_at:death_at + DL])
    PF[death_at:death_at + DL] = sub
    # 사망 이후 정지 구간도 계단은 바닥에 둔다
    for f in range(death_at + DL, len(PF)):
        for b in STB: PF[f][b] = PF[death_at + DL - 1][b]
    skip = lambda nm, f: f >= death_at and sk(nm, f - death_at)
simulate(PF, objm=OM, skip=skip)
write_action('Preview_TutorialBoss_Claude', PF, objm=OM)
json.dump(dict(labels=LABS, tels=TELS, wall=wall, n=len(PF), path=[tuple(m.to_translation()) for m in OM]),
          open('D:/AW_ClaudeBoss/preview.json', 'w', encoding='utf-8'), ensure_ascii=False)

bpy.context.scene.name = 'AW_TutorialBoss_Claude_Motion'
bpy.context.scene.render.fps = 60
bpy.ops.wm.save_as_mainfile(filepath='D:/AW_ClaudeBoss/Motion.blend')
print('saved')
