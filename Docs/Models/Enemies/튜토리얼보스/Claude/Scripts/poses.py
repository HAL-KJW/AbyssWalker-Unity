# 튜토리얼 보스(Claude) 자세·클립 정의
# 회전 r=(x,y,z)도: 아마추어 축 기준(+X 앞으로 숙임, +Z 위에서 반시계). 손·발은 절대 위치(손목·발목).
import math, copy

REST = {  # 휴식 자세 손목·발목·극 위치 (L 기준, R은 x 반전)
    'IK_Hand': (-1.13, -0.7, 0.6), 'IK_Foot': (-0.47, 0.33, 0.25),
    'Pole_Elbow': (-1.6, 1.3, 1.3), 'Pole_Knee': (-0.5, -1.6, 0.8)}
SIDE = {'L': 1, 'R': -1}


def mir_r(r): return (r[0], -r[1], -r[2])
def mir_p(p): return (-p[0], p[1], p[2])


def P(**kw):
    """간단 자세: 몸통 뼈 회전/위치 + 좌우 대칭 손발. L 값만 주면 R 자동 대칭."""
    d = {}
    for k in ('Hips', 'Spine', 'Chest', 'Mask'):
        if k in kw: d[k] = dict(kw[k])
    if 'root' in kw: d['Root'] = {'e': (0, 0, kw['root'])}
    for k in ('Shoulder', 'Stair1', 'Stair2'):
        if k in kw:
            n1 = {'Shoulder': 'Shoulder', 'Stair1': 'Stair', 'Stair2': 'Stair'}[k]
            idx = {'Shoulder': '', 'Stair1': '1', 'Stair2': '2'}[k]
            d[f'{n1}.L{idx}'] = {'r': kw[k]}
            d[f'{n1}.R{idx}'] = {'r': mir_r(kw[k])}
    for k, bone in (('hand', 'IK_Hand'), ('foot', 'IK_Foot'), ('elbow', 'Pole_Elbow'), ('knee', 'Pole_Knee')):
        if k in kw:
            v = kw[k]  # (pos, rot) 또는 pos
            pos, rot = (v if isinstance(v[0], tuple) else (v, None))
            d[f'{bone}.L'] = {'p': pos}; d[f'{bone}.R'] = {'p': mir_p(pos)}
            if rot: d[f'{bone}.L']['r'] = rot; d[f'{bone}.R']['r'] = mir_r(rot)
    return d


def ov(base, **kw):
    """base 자세 위에 덮어쓰기. 뼈 이름 직접 지정(언더바 대신 점은 __로)."""
    d = copy.deepcopy(base)
    for k, v in kw.items():
        n = k.replace('__', '.')
        if n[:6] in ('Stair1', 'Stair2'): n = 'Stair.' + n[-1] + n[5]
        d.setdefault(n, {}).update(v)
    return d


def side(base, s, **kw):
    """한쪽만 덮어쓰기: side(p,'R',hand=(pos,rot))"""
    d = copy.deepcopy(base)
    m = {'hand': 'IK_Hand', 'foot': 'IK_Foot', 'elbow': 'Pole_Elbow', 'knee': 'Pole_Knee',
         'Shoulder': 'Shoulder', 'Stair1': 'Stair', 'Stair2': 'Stair'}
    for k, v in kw.items():
        if k in ('Stair1', 'Stair2'):
            d[f'Stair.{s}{k[-1]}'] = {'r': v}
        elif k == 'Shoulder':
            d[f'Shoulder.{s}'] = {'r': v}
        else:
            pos, rot = (v if isinstance(v[0], tuple) else (v, None))
            e = {'p': pos}
            if rot: e['r'] = rot
            d[f'{m[k]}.{s}'] = e
    return d


def mirror(pose):
    d = {}
    for n, v in pose.items():
        m = n.replace('.L', '.#').replace('.R', '.L').replace('.#', '.R')
        e = {}
        if 'r' in v: e['r'] = mir_r(v['r'])
        if 'l' in v: e['l'] = (-v['l'][0], v['l'][1], v['l'][2])
        if 'p' in v: e['p'] = mir_p(v['p'])
        if 'e' in v: e['e'] = (v['e'][0], -v['e'][1], -v['e'][2])
        d[m] = e
    return d


def lerp_pose(a, b, t):
    """두 자세 사이 (간단 선형) - 중간 키 생성용"""
    d = {}
    for n in set(a) | set(b):
        va, vb = a.get(n, {}), b.get(n, {}); e = {}
        for k in set(va) | set(vb):
            z = (0, 0, 0)
            if k == 'p':
                z = None
            x = va.get(k, vb.get(k) if k == 'p' else z); y = vb.get(k, va.get(k) if k == 'p' else z)
            e[k] = tuple(x[i] + (y[i] - x[i]) * t for i in range(3))
        d[n] = e
    return d


# ---------------- 기본 자세 ----------------
HAND_S = ((-1.10, -0.95, 0.56), (-8, 0, 0))
S = P(Hips={'l': (0, -0.05, -0.10), 'r': (10, 0, 0)}, Spine={'r': (8, 0, 0)}, Chest={'r': (10, 0, 0)},
      Mask={'r': (-14, 0, 0)}, Shoulder=(0, 8, 0), hand=HAND_S)
STAIR_P2 = dict(Stair1=(0, -7, 0), Stair2=(0, -24, 0))
S2 = ov(P(Hips={'l': (0, -0.07, -0.15), 'r': (13, 0, 0)}, Spine={'r': (9, 0, 0)}, Chest={'r': (13, 0, 0)},
          Mask={'r': (-20, 0, 0)}, Shoulder=(0, 13, 4), hand=((-1.16, -1.0, 0.56), (-12, 0, 0)), **STAIR_P2))

# 내려찍기
SL_UP = P(Hips={'l': (0, 0.08, -0.02), 'r': (-6, 0, 0)}, Spine={'r': (-10, 0, 0)}, Chest={'r': (-18, 0, 0)},
          Mask={'r': (8, 0, 0)}, Shoulder=(0, 26, -8), hand=((-0.42, 0.25, 3.95), (-170, 0, 0)),
          elbow=(-2.2, 0.4, 3.0), Stair1=(0, -4, 0), Stair2=(0, -9, 0))
SL_HOLD = ov(SL_UP, Chest={'r': (-22, 0, 0)}, Spine={'r': (-12, 0, 0)},
             IK_Hand__L={'p': (-0.38, 0.38, 4.0)}, IK_Hand__R={'p': (0.38, 0.38, 4.0)})
SL_DOWN = P(Hips={'l': (0, -0.12, -0.18), 'r': (14, 0, 0)}, Spine={'r': (6, 0, 0)}, Chest={'r': (2, 0, 0)},
            Mask={'r': (-14, 0, 0)}, Shoulder=(0, 12, 8), hand=((-0.45, -1.6, 2.6), (-95, 0, 0)),
            elbow=(-2.0, 0.6, 2.4))
SL_HIT = P(Hips={'l': (0, -0.32, -0.36), 'r': (30, 0, 0)}, Spine={'r': (14, 0, 0)}, Chest={'r': (14, 0, 0)},
           Mask={'r': (-36, 0, 0)}, Shoulder=(0, -4, 16), hand=((-0.40, -2.15, 0.50), (-38, 0, 0)),
           elbow=(-1.9, 0.3, 1.9), Stair1=(0, 3, 0), Stair2=(0, 6, 0))
SL_DEEP = ov(SL_HIT, Hips={'l': (0, -0.34, -0.44), 'r': (33, 0, 0)}, Chest={'r': (18, 0, 0)},
             Shoulder__L={'r': (0, -8, 18)}, Shoulder__R={'r': (0, 8, -18)})
SL_END = ov(SL_HIT, Hips={'l': (0, -0.3, -0.38), 'r': (30, 0, 0)})
SL_DRAG = P(Hips={'l': (0, -0.15, -0.28), 'r': (20, 0, 0)}, Spine={'r': (6, 0, 0)}, Chest={'r': (2, 0, 0)},
            Mask={'r': (-20, 0, 0)}, Shoulder=(0, 14, 6), hand=((-0.55, -1.5, 1.4), (-60, 0, 0)), elbow=(-2.1, 0.6, 2.2))
SL_UP2 = ov(SL_UP, IK_Hand__L={'p': (-0.45, 0.12, 3.75)}, IK_Hand__R={'p': (0.45, 0.12, 3.75)})
# 2페이즈 3타: 계단이 크게 갈라지고 오른발 내딛기
SLH_UP = ov(P(Hips={'l': (0, 0.12, 0.04), 'r': (-10, 0, 0)}, Spine={'r': (-12, 0, 0)}, Chest={'r': (-25, 0, 0)},
              Mask={'r': (16, 0, 0)}, Shoulder=(0, 32, -14), hand=((-0.36, 0.45, 4.05), (-172, 0, 0)),
              elbow=(-2.3, 0.3, 3.2), Stair1=(0, -16, 0), Stair2=(0, -48, 0),
              foot=((-0.47, 0.33, 0.30), (14, 0, 0))))
SLH_UP = side(SLH_UP, 'R', foot=((0.47, 0.45, 0.33), (18, 0, 0)))
SLH_STEP = side(ov(SL_DOWN, Stair1__L={'r': (0, -16, 0)}, Stair1__R={'r': (0, 16, 0)},
                   Stair2__L={'r': (0, -50, 0)}, Stair2__R={'r': (0, 50, 0)}), 'R', foot=((0.47, -0.2, 0.55), (-10, 0, 0)))
SLH_HIT = side(P(Hips={'l': (0, -0.62, -0.42), 'r': (30, 0, 0)}, Spine={'r': (14, 0, 0)}, Chest={'r': (16, 0, 0)},
                 Mask={'r': (-38, 0, 0)}, Shoulder=(0, -6, 18), hand=((-0.42, -2.6, 0.50), (-40, 0, 0)),
                 elbow=(-1.9, 0.0, 1.9), Stair1=(0, 6, 0), Stair2=(0, 12, 0)),
               'R', foot=((0.47, -0.45, 0.25), (0, 0, 0)))
SLH_DEEP = ov(SLH_HIT, Hips={'l': (0, -0.66, -0.52), 'r': (33, 0, 0)}, Chest={'r': (20, 0, 0)})
SLH_END = ov(SLH_HIT, Hips={'l': (0, -0.62, -0.46), 'r': (31, 0, 0)}, Stair1__L={'r': (0, 2, 0)}, Stair1__R={'r': (0, -2, 0)},
             Stair2__L={'r': (0, 4, 0)}, Stair2__R={'r': (0, -4, 0)})

# 휩쓸기 (1타: 위에서 시계 방향 = Blender -Z)
SW_WIND = side(P(Hips={'l': (0, 0.02, -0.26), 'r': (10, 0, 24)}, Spine={'r': (8, 0, 22)}, Chest={'r': (8, -6, 28)},
                 Mask={'r': (-16, 0, -44)}, Shoulder=(0, 10, -14), hand=((0.55, -1.45, 0.95), (-30, 0, 30)),
                 elbow=(-1.2, -0.4, 2.2), foot=(-0.62, 0.22, 0.25)),
               'R', hand=((2.0, 1.15, 1.25), (20, 0, -40)), elbow=(2.4, 1.2, 2.2), foot=(0.6, 0.5, 0.25), Shoulder=(0, -4, 18))
SW_WIND2 = ov(SW_WIND, Hips={'l': (0, 0.04, -0.3), 'r': (11, 0, 28)}, Chest={'r': (9, -7, 33)},
              IK_Hand__L={'p': (0.62, -1.4, 0.9)}, IK_Hand__R={'p': (2.05, 1.3, 1.2)})
SW_OUT = side(P(Hips={'l': (0, 0, -0.3), 'r': (4, 0, -6)}, Spine={'r': (-2, 0, -6)}, Chest={'r': (-8, 0, -8)},
                Mask={'r': (-6, 0, 8)}, Shoulder=(0, 16, 4), hand=((-2.45, -0.55, 1.55), (0, 90, 0)),
                elbow=(-1.9, 1.2, 2.6), foot=(-0.62, 0.22, 0.25)),
              'R', hand=((2.35, 0.55, 1.45), (0, -90, 0)), foot=(0.6, 0.5, 0.25))
SW_SPIN = ov(SW_OUT, IK_Foot__L={'p': (-0.62, 0.22, 0.42)}, IK_Foot__R={'p': (0.6, 0.5, 0.40)},
             Hips={'l': (0, 0, -0.14), 'r': (2, 0, -8)})
SW_OVER = side(P(Hips={'l': (0, 0.0, -0.34), 'r': (14, 4, -14)}, Spine={'r': (8, 4, -12)}, Chest={'r': (8, 6, -14)},
                 Mask={'r': (-16, 0, 18)}, Shoulder=(0, 6, 6), hand=((-1.9, -0.95, 0.56), (-25, 30, 0)),
                 elbow=(-1.9, 1.0, 1.5), foot=(-0.66, 0.12, 0.25)),
               'R', hand=((1.55, 0.1, 0.62), (10, -20, 0)), foot=(0.62, 0.6, 0.25))

# 돌진
CH_LOW = side(P(Hips={'l': (0, 0.12, -0.40), 'r': (30, 0, 0)}, Spine={'r': (18, 0, 0)}, Chest={'r': (18, 0, 0)},
                Mask={'r': (-34, 0, 0)}, Shoulder=(0, -4, 18), hand=((-0.95, -1.55, 0.56), (-20, 0, 0)),
                elbow=(-1.9, 0.6, 1.6), Stair1=(16, -2, 0), Stair2=(10, 0, 0)),
              'R', foot=((0.5, 0.95, 0.3), (24, 0, 0)))
CH_COIL = ov(CH_LOW, Hips={'l': (0, 0.18, -0.46), 'r': (32, 0, 0)}, Chest={'r': (21, 0, 0)},
             Stair1__L={'r': (20, -2, 0)}, Stair1__R={'r': (20, 2, 0)})
CH_BURST = ov(CH_LOW, Hips={'l': (0, -0.22, -0.32), 'r': (34, 0, 0)}, Chest={'r': (22, 0, 0)},
              IK_Hand__L={'p': (-0.95, -1.25, 0.62)}, IK_Hand__R={'p': (0.95, -1.05, 0.75)})
CH_STOP = side(P(Hips={'l': (0, 0.10, -0.42), 'r': (6, 0, 0)}, Spine={'r': (8, 0, 0)}, Chest={'r': (10, 0, 0)},
                 Mask={'r': (-20, 0, 0)}, Shoulder=(0, 4, 14), hand=((-1.0, -1.9, 0.56), (-35, 0, 0)),
                 elbow=(-2.0, 0.6, 1.8), foot=((-0.5, -0.35, 0.25), (0, 0, 0)), Stair1=(-6, 0, 0)),
               'R', foot=((0.5, 0.2, 0.25), (0, 0, 0)))
CH_LURCH = ov(CH_STOP, Hips={'l': (0, -0.05, -0.46), 'r': (22, 0, 0)}, Chest={'r': (22, 0, 0)}, Spine={'r': (14, 0, 0)},
              Stair1__L={'r': (22, 0, 0)}, Stair1__R={'r': (22, 0, 0)})
# 벽 충돌 → 엎어짐
CR_HIT = P(Hips={'l': (0, 0.25, -0.15), 'r': (-12, 0, 0)}, Spine={'r': (-10, 0, 0)}, Chest={'r': (-24, 0, 4)},
           Mask={'r': (16, 0, 10)}, Shoulder=(0, 24, -6), hand=((-1.5, -0.6, 1.4), (-40, 0, 0)),
           elbow=(-2.2, 0.8, 2.0), Stair1=(32, 0, 0), Stair2=(20, -6, 0))
CR_FALL = P(Hips={'l': (0, -0.40, -0.50), 'r': (55, 0, -6)}, Spine={'r': (12, 0, 0)}, Chest={'r': (10, 0, 6)},
            Mask={'r': (-30, 0, 10)}, Shoulder=(0, 10, 10), hand=((-1.45, -1.9, 0.9), (-60, 0, 0)),
            elbow=(-2.1, 0.6, 2.0), foot=((-0.47, 0.45, 0.30), (20, 0, 0)), Stair1=(12, 0, 0), Stair2=(8, 0, 0))
CR_DOWN = side(P(Hips={'l': (0, -0.55, -0.42), 'r': (78, 0, -8)}, Spine={'r': (6, 0, 0)}, Chest={'r': (6, 0, 6)},
                 Mask={'r': (-55, 0, 14)}, Shoulder=(0, 6, 4), hand=((-1.75, -2.3, 0.56), (-80, 0, 0)),
                 elbow=(-2.3, 0.4, 1.8), knee=(-0.6, -1.0, -0.4), foot=((-0.47, 0.75, 0.32), (70, 0, 0)),
                 Stair1=(-4, 0, 0), Stair2=(-4, 4, 0)),
               'R', hand=((1.45, -2.15, 0.6), (-70, 0, -20)))
CR_POUND = side(CR_DOWN, 'R', hand=((1.25, -1.7, 1.55), (-120, 0, 0)))
CR_PUSH = side(P(Hips={'l': (0, -0.35, -0.55), 'r': (50, 0, 0)}, Spine={'r': (14, 0, 0)}, Chest={'r': (10, 0, 0)},
                 Mask={'r': (-40, 0, 0)}, Shoulder=(0, 2, 12), hand=((-1.2, -1.75, 0.56), (-20, 0, 0)),
                 elbow=(-2.0, 0.6, 1.6), foot=((-0.47, 0.5, 0.26), (24, 0, 0))),
                'R', foot=((0.47, 0.1, 0.25), (0, 0, 0)))

# 도약
LP_CROUCH = P(Hips={'l': (0, 0.14, -0.50), 'r': (26, 0, 0)}, Spine={'r': (16, 0, 0)}, Chest={'r': (4, 0, 0)},
              Mask={'r': (-38, 0, 0)}, Shoulder=(0, 2, 10), hand=((-1.32, -1.1, 0.56), (-10, 0, 10)),
              elbow=(-2.1, 0.8, 1.4), knee=(-0.75, -1.6, 0.8), Stair1=(0, 8, 0), Stair2=(0, 7, 0))
LP_COIL = ov(LP_CROUCH, Hips={'l': (0, 0.18, -0.56), 'r': (28, 0, 0)}, Stair1__L={'r': (0, 11, 0)}, Stair1__R={'r': (0, -11, 0)})
LP_PUSH = P(Hips={'l': (0, -0.05, -0.18), 'r': (12, 0, 0)}, Spine={'r': (2, 0, 0)}, Chest={'r': (-6, 0, 0)},
            Mask={'r': (-12, 0, 0)}, Shoulder=(0, 16, 4), hand=((-1.15, 0.2, 0.9), (30, 0, 0)),
            elbow=(-2.0, 1.4, 1.6), foot=((-0.47, 0.42, 0.33), (35, 0, 0)), Stair1=(0, 3, 0))
LP_AIR = P(Hips={'l': (0, 0.0, -0.05), 'r': (-4, 0, 0)}, Spine={'r': (-8, 0, 0)}, Chest={'r': (-16, 0, 0)},
           Mask={'r': (0, 0, 0)}, Shoulder=(0, 26, -8), hand=((-0.48, 0.15, 3.85), (-168, 0, 0)),
           elbow=(-2.2, 0.4, 3.0), foot=((-0.5, -0.1, 0.75), (25, 0, 0)), knee=(-0.6, -1.8, 1.4),
           Stair1=(0, -10, 0), Stair2=(0, -12, 0))
LP_FALL = P(Hips={'l': (0, -0.05, -0.05), 'r': (10, 0, 0)}, Spine={'r': (4, 0, 0)}, Chest={'r': (0, 0, 0)},
            Mask={'r': (-18, 0, 0)}, Shoulder=(0, 14, 8), hand=((-0.5, -1.5, 2.3), (-90, 0, 0)),
            elbow=(-2.0, 0.6, 2.4), foot=((-0.5, 0.1, 0.32), (10, 0, 0)), Stair1=(0, -6, 0), Stair2=(0, -8, 0))
LP_LAND = P(Hips={'l': (0, -0.15, -0.55), 'r': (32, 0, 0)}, Spine={'r': (14, 0, 0)}, Chest={'r': (12, 0, 0)},
            Mask={'r': (-38, 0, 0)}, Shoulder=(0, -6, 14), hand=((-0.6, -1.75, 0.50), (-30, 0, 0)),
            elbow=(-1.9, 0.6, 1.8), knee=(-0.75, -1.6, 0.8), foot=(-0.55, 0.33, 0.25), Stair1=(0, 6, 0), Stair2=(0, 8, 0))
LP_SQUASH = ov(LP_LAND, Hips={'l': (0, -0.18, -0.66), 'r': (36, 0, 0)}, Chest={'r': (16, 0, 0)})
LP_END = ov(LP_LAND, Hips={'l': (0, -0.15, -0.58), 'r': (33, 0, 0)}, Stair1__L={'r': (0, 2, 0)}, Stair1__R={'r': (0, -2, 0)},
            Stair2__L={'r': (0, 2, 0)}, Stair2__R={'r': (0, -2, 0)})
# 2페이즈 착지 충격파: 계단 아치가 터지듯 벌어졌다 닫힘
LS_BURST = ov(LP_SQUASH, Stair1__L={'r': (0, -20, 0)}, Stair1__R={'r': (0, 20, 0)},
              Stair2__L={'r': (0, -55, 0)}, Stair2__R={'r': (0, 55, 0)}, Mask={'r': (-20, 0, 0)})
LS_ROAR = ov(LP_LAND, Hips={'l': (0, -0.05, -0.48), 'r': (14, 0, 0)}, Spine={'r': (-4, 0, 0)}, Chest={'r': (-20, 0, 0)},
             Mask={'r': (18, 0, 0)}, Stair1__L={'r': (0, -12, 0)}, Stair1__R={'r': (0, 12, 0)},
             Stair2__L={'r': (0, -34, 0)}, Stair2__R={'r': (0, 34, 0)})

# 피격·광폭화·사망
HIT = ov(S, Hips={'l': (0, 0.06, -0.12), 'r': (4, 0, 3)}, Chest={'r': (-6, 4, 8)}, Spine={'r': (2, 0, 4)},
         Mask={'r': (-2, 0, 14)}, Shoulder__L={'r': (0, 14, -4)})
EN_HUNCH = ov(P(Hips={'l': (0, 0.0, -0.22), 'r': (18, 0, 0)}, Spine={'r': (14, 0, 0)}, Chest={'r': (18, 0, 0)},
                Mask={'r': (-6, 0, 0)}, Shoulder=(0, 20, 10), hand=((-1.0, -0.9, 0.56), (-4, 0, -10)), Stair1=(0, 4, 0), Stair2=(0, 4, 0)))
EN_ROAR = P(Hips={'l': (0, 0.10, -0.06), 'r': (-10, 0, 0)}, Spine={'r': (-12, 0, 0)}, Chest={'r': (-26, 0, 0)},
            Mask={'r': (22, 0, 0)}, Shoulder=(0, 34, -18), hand=((-2.15, 0.2, 2.55), (-40, 70, 0)),
            elbow=(-2.3, 1.2, 2.2), Stair1=(0, -14, 0), Stair2=(0, -42, 0), foot=((-0.47, 0.33, 0.28), (8, 0, 0)))
DE_STAG = ov(S, Hips={'l': (0, 0.2, -0.1), 'r': (-4, 0, 0)}, Chest={'r': (-14, 0, 0)}, Mask={'r': (6, 0, 0)},
             IK_Foot__R={'p': (0.47, 0.75, 0.25)})
DE_SCREAM = P(Hips={'l': (0, 0.2, -0.04), 'r': (-12, 0, 0)}, Spine={'r': (-14, 0, 0)}, Chest={'r': (-28, 0, 0)},
              Mask={'r': (34, 0, 0)}, Shoulder=(0, 30, -14), hand=((-2.05, 0.35, 2.2), (-30, 60, 0)),
              elbow=(-2.4, 1.0, 2.2), foot=(-0.47, 0.33, 0.25))
DE_SCREAM = side(DE_SCREAM, 'R', foot=(0.47, 0.75, 0.25))
DE_SAG = side(P(Hips={'l': (0, 0.05, -0.42), 'r': (8, 0, 4)}, Spine={'r': (6, 0, 0)}, Chest={'r': (6, 0, -6)},
                Mask={'r': (-20, 0, -8)}, Shoulder=(0, -6, 4), hand=((-1.35, -0.6, 0.56), (0, 0, 0)),
                elbow=(-1.8, 1.4, 1.2), knee=(-0.7, -1.6, 0.5)), 'R', foot=(0.47, 0.75, 0.25))
DE_KNEEL = side(P(Hips={'l': (0, -0.15, -0.62), 'r': (30, 0, 6)}, Spine={'r': (12, 0, 0)}, Chest={'r': (10, 0, -8)},
                  Mask={'r': (-30, 0, -10)}, Shoulder=(0, -10, 6), hand=((-1.3, -1.25, 0.56), (-10, 0, 0)),
                  elbow=(-1.8, 1.2, 1.2), knee=(-0.7, -1.6, 0.2), foot=((-0.47, 0.6, 0.30), (40, 0, 0))),
                'R', foot=((0.47, 0.85, 0.30), (40, 0, 0)))
DE_DOWN = side(P(Hips={'l': (0, -0.62, -0.46), 'r': (80, 0, 10)}, Spine={'r': (6, 0, 0)}, Chest={'r': (4, 0, -6)},
                 Mask={'r': (-55, 0, -20)}, Shoulder=(0, 2, -6), hand=((-1.8, -1.3, 0.56), (-80, 20, 0)),
                 elbow=(-2.3, 0.8, 1.6), knee=(-0.6, -1.0, -0.4), foot=((-0.47, 0.8, 0.32), (75, 0, 0))),
               'R', hand=((1.6, -2.2, 0.6), (-85, 0, -10)))

# ---------------- 클립 ----------------
# 키: (프레임, 자세, 보간) 보간은 다음 구간에 적용: 'B' 베지어, 'L' 선형, 'I' 가속(ease in), 'O' 감속(ease out)
# noise: (시작, 끝, 뼈목록, 진폭도, 주파수Hz)
TREM_UP = ['Chest', 'Spine', 'Shoulder.L', 'Shoulder.R', 'Mask']
CLIPS = {}


def clip(name, length, keys, loop=False, noise=(), p2=False, desc=''):
    CLIPS[name] = dict(length=length, keys=keys, loop=loop, noise=list(noise), p2=p2, desc=desc)


def breath(base, n, amp, length, extra=()):
    ks = []
    for i in range(n + 1):
        f = round(i * length / n)
        inh = i % 2 == 1
        p = ov(base, Chest={'r': (base['Chest']['r'][0] + (-3 * amp if inh else 0), 0, 0)},
               Hips={'l': (base['Hips']['l'][0], base['Hips']['l'][1], base['Hips']['l'][2] + (0.03 * amp if inh else 0)),
                     'r': base['Hips']['r']},
               Shoulder__L={'r': (0, base['Shoulder.L']['r'][1] + (5 * amp if inh else 0), base['Shoulder.L']['r'][2])},
               Shoulder__R={'r': (0, -(base['Shoulder.L']['r'][1] + (5 * amp if inh else 0)), -base['Shoulder.L']['r'][2])})
        ks.append((f, p, 'B'))
    return ks


clip('Idle', 240, breath(S, 4, 1.0, 240), loop=True, desc='돌덩이 몸의 느리고 무거운 숨 (4초에 2번)')
# 두 번째 숨 끝에 한 번 가면이 비틀리고 주먹을 쥠 (억눌린 분노)
_k = CLIPS['Idle']['keys']
_tw = ov(_k[3][1], Mask={'r': (-9, 0, 10)}, IK_Hand__R={'p': (1.10, -0.95, 0.56), 'r': (-20, 0, -6)})
_k.insert(3, (168, _tw, 'B'))
CLIPS['Idle']['keys'] = sorted(_k, key=lambda a: a[0])
clip('Idle_P2', 240, breath(S2, 6, 1.3, 240), loop=True, p2=True,
     noise=[(0, 240, TREM_UP, 0.8, 2)], desc='2페이즈: 계단 아치 벌어짐, 거칠어진 숨 (4초에 3번)')
# 2페이즈 계단 덮어쓰기용 (Unity 덮어쓰기 레이어)
clip('Stairs_P2', 120, [(0, S2, 'B'), (60, ov(S2, Stair2__L={'r': (0, -27, 0)}, Stair2__R={'r': (0, 27, 0)}), 'B'), (120, S2, 'B')],
     loop=True, p2=True, desc='계단 뼈만 사용. 벌어진 아치가 숨에 맞춰 천천히 들썩임')

# 내려찍기
clip('Slam_Windup', 57, [(0, S, 'B'), (8, ov(S, Hips={'l': (0, -0.02, -0.16), 'r': (14, 0, 0)}), 'B'), (24, SL_UP, 'B'),
                         (46, SL_HOLD, 'I'), (52, SL_DOWN, 'L'), (57, SL_HIT, 'B')],
     noise=[(24, 50, TREM_UP + ['IK_Hand.L', 'IK_Hand.R'], 1.2, 10)], desc='양주먹을 머리 위로 들고 떨며 참다가 내려찍기')
clip('Slam_Strike', 13, [(0, SL_HIT, 'O'), (4, SL_DEEP, 'B'), (13, SL_END, 'B')], desc='타격 0프레임, 계단이 앞으로 쏠림')
clip('Slam_ReWindup', 39, [(0, SL_END, 'B'), (9, SL_DRAG, 'B'), (22, SL_UP2, 'B'), (31, ov(SL_UP2, Chest={'r': (-20, 0, 0)}), 'I'),
                           (35, SL_DOWN, 'L'), (39, SL_HIT, 'B')],
     noise=[(20, 33, TREM_UP, 1.6, 12)], desc='다시 조준해 연타')
clip('Slam_HeavyWindup', 39, [(0, SL_END, 'B'), (8, SL_DRAG, 'B'), (20, SLH_UP, 'B'), (30, ov(SLH_UP, Chest={'r': (-28, 0, 0)}), 'I'),
                              (35, SLH_STEP, 'L'), (39, SLH_HIT, 'B')], p2=True,
     noise=[(16, 32, TREM_UP + ['Stair.L2', 'Stair.R2'], 2.4, 13)], desc='2페이즈 3타: 계단 아치가 벌어지며 크게 들어올림')
clip('Slam_HeavyStrike', 13, [(0, SLH_HIT, 'O'), (4, SLH_DEEP, 'B'), (13, SLH_END, 'B')], p2=True, desc='벌어진 계단이 닫히며 두 번째 쿵')
clip('Slam_Recover', 66, [(0, SL_END, 'B'), (10, ov(SL_END, Hips={'l': (0, -0.28, -0.34), 'r': (28, 0, 0)}), 'B'),
                          (30, SL_DRAG, 'B'), (50, ov(S, Hips={'l': (0, -0.04, -0.13), 'r': (12, 0, 0)}), 'B'), (66, S, 'B')],
     noise=[(4, 40, ['Chest', 'Spine'], 0.8, 3)], desc='주먹을 끌어 올리며 거친 숨')
clip('Slam_HeavyRecover', 66, [(0, SLH_END, 'B'), (12, ov(SLH_END, Hips={'l': (0, -0.58, -0.40), 'r': (28, 0, 0)}), 'B'),
                               (34, ov(side(SL_DRAG, 'R', foot=((0.47, 0.0, 0.42), (0, 0, 0))), Stair1__L={'r': (0, -7, 0)}, Stair1__R={'r': (0, 7, 0)}, Stair2__L={'r': (0, -24, 0)}, Stair2__R={'r': (0, 24, 0)}), 'B'),
                               (52, ov(S2, Hips={'l': (0, -0.07, -0.18), 'r': (15, 0, 0)}), 'B'), (66, S2, 'B')], p2=True,
     noise=[(0, 66, ['Stair.L2', 'Stair.R2'], 1.2, 11)], desc='발을 거두고 2페이즈 자세로')
# 휩쓸기
clip('Sweep_Windup', 57, [(0, S, 'B'), (20, SW_WIND, 'B'), (48, SW_WIND2, 'I'), (57, SW_OUT, 'B')],
     noise=[(18, 50, TREM_UP + ['IK_Hand.R'], 1.1, 9)], desc='상체를 반대로 감아 버팀')
def _rt(p, z): return ov(p, Root={'e': (0, 0, z)})
clip('Sweep_Spin', 13, [(0, _rt(SW_OUT, 0), 'O'), (3, _rt(SW_SPIN, -70), 'L'), (6, _rt(SW_SPIN, -170), 'L'),
                        (10, _rt(SW_SPIN, -300), 'O'), (13, _rt(SW_OUT, -360), 'B')],
     desc='0.22초 1회전 (몸 회전 포함, 시계 방향)')
clip('Sweep_Recover', 66, [(0, ov(SW_OUT, Root={'e': (0, 0, 0)}), 'O'), (10, ov(SW_OVER, Root={'e': (0, 0, -24)}), 'B'),
                           (30, ov(SW_OVER, Root={'e': (0, 0, -8)}, Hips={'l': (0, 0, -0.28), 'r': (12, 2, -6)}), 'B'),
                           (50, ov(S, Root={'e': (0, 0, 0)}, Hips={'l': (0, -0.04, -0.14), 'r': (12, 0, 0)}), 'B'), (66, ov(S, Root={'e': (0, 0, 0)}), 'B')],
     desc='관성으로 더 돌다 버팀')
SW_OUT_M = mirror(SW_OUT)
clip('Sweep_ReverseWindup', 39, [(0, ov(SW_OUT, Root={'e': (0, 0, 0)}), 'B'), (8, ov(SW_OVER, Root={'e': (0, 0, -18)}), 'B'),
                                 (20, ov(mirror(SW_WIND), Root={'e': (0, 0, 0)}), 'B'), (32, ov(mirror(SW_WIND2), Root={'e': (0, 0, 0)}), 'I'),
                                 (39, ov(SW_OUT_M, Root={'e': (0, 0, 0)}), 'B')], p2=True,
     noise=[(18, 33, TREM_UP + ['Stair.L2', 'Stair.R2'], 2.0, 12)], desc='2페이즈: 반대로 다시 감기')
clip('Sweep_ReverseSpin', 13, [(k[0], mirror(k[1]), k[2]) for k in CLIPS['Sweep_Spin']['keys']], p2=True, desc='역방향 1회전')
clip('Sweep_ReverseRecover', 66, [(k[0], mirror(k[1]), k[2]) for k in CLIPS['Sweep_Recover']['keys']], p2=True, desc='역방향 관성 정지')
# 돌진
clip('Charge_Windup', 57, [(0, S, 'B'), (16, CH_LOW, 'B'), (48, CH_COIL, 'I'), (57, CH_BURST, 'B')],
     noise=[(14, 52, TREM_UP + ['Hips', 'Stair.L1', 'Stair.R1'], 1.6, 11)], desc='계단을 숙여 성벽을 박듯 버티다 터짐')
clip('Charge_Stop', 13, [(0, CH_STOP, 'O'), (5, CH_LURCH, 'B'), (13, ov(CH_STOP, Hips={'l': (0, 0.06, -0.44), 'r': (12, 0, 0)}), 'B')],
     desc='급정지 관성으로 상체·계단이 앞으로 쏠림')
CH_STOP_END = CLIPS['Charge_Stop']['keys'][-1][1]
clip('Charge_ReWindup', 39, [(0, CH_STOP_END, 'B'), (14, CH_LOW, 'B'), (32, CH_COIL, 'I'), (39, CH_BURST, 'B')], p2=True,
     noise=[(10, 34, TREM_UP + ['Hips'], 2.2, 12)], desc='2페이즈: 방향을 다시 잡아 재돌진')
clip('Charge_Recover', 66, [(0, CH_STOP_END, 'B'), (18, ov(CH_STOP_END, Mask={'r': (-18, 0, 16)}, Chest={'r': (8, 0, -6)}), 'B'),
                            (30, ov(CH_STOP_END, Mask={'r': (-18, 0, -14)}, Chest={'r': (10, 0, 6)}), 'B'),
                            (48, ov(S, Hips={'l': (0, -0.02, -0.14), 'r': (10, 0, 0)}), 'B'), (66, S, 'B')], desc='머리를 털며 일어섬')
clip('Charge_Crash', 120, [(0, CH_BURST, 'O'), (4, CR_HIT, 'B'), (16, CR_FALL, 'I'), (26, CR_DOWN, 'O'), (32, ov(CR_DOWN, Hips={'l': (0, -0.55, -0.40)}), 'B'),
                           (52, CR_DOWN, 'B'), (58, CR_POUND, 'I'), (62, CR_DOWN, 'B'), (78, CR_POUND, 'I'), (82, CR_DOWN, 'B'), (120, CR_DOWN, 'B')],
     noise=[(30, 120, ['Chest', 'Spine', 'Mask', 'Shoulder.L', 'Shoulder.R'], 1.0, 4)], desc='벽에 막혀 엎어지고 분에 차 바닥을 내리침 (2초)')
clip('Charge_GetUp', 66, [(0, CR_DOWN, 'B'), (18, CR_PUSH, 'B'), (40, ov(LP_LAND, Hips={'l': (0, -0.05, -0.4), 'r': (24, 0, 0)}), 'B'),
                          (54, ov(S, Hips={'l': (0, -0.04, -0.14), 'r': (12, 0, 0)}), 'B'), (66, S, 'B')], desc='팔로 밀어 일어섬')
# 도약
clip('Leap_Windup', 57, [(0, S, 'B'), (20, LP_CROUCH, 'B'), (50, LP_COIL, 'I'), (57, LP_PUSH, 'B')],
     noise=[(18, 52, TREM_UP + ['Stair.L1', 'Stair.R1'], 1.4, 10)], desc='계단 무게에 눌린 듯 웅크려 모음')
clip('Leap_Air', 36, [(0, LP_PUSH, 'O'), (12, LP_AIR, 'B'), (24, ov(LP_AIR, Chest={'r': (-18, 0, 0)}), 'I'), (31, LP_FALL, 'L'), (36, LP_LAND, 'B')],
     desc='0.6초 공중: 주먹을 들었다 착지와 동시에 내려침')
clip('Leap_Land', 13, [(0, LP_LAND, 'O'), (4, LP_SQUASH, 'B'), (13, LP_END, 'B')], desc='착지 짓눌림')
clip('Leap_LandShock', 60, [(0, LP_LAND, 'O'), (4, LS_BURST, 'B'), (14, ov(LS_BURST, Hips={'l': (0, -0.16, -0.6)}), 'B'),
                            (30, LS_ROAR, 'B'), (46, ov(LS_ROAR, Chest={'r': (-16, 0, 0)}), 'B'), (60, LP_END, 'B')], p2=True,
     noise=[(18, 50, TREM_UP + ['Stair.L2', 'Stair.R2'], 2.2, 12)], desc='2페이즈: 착지 순간 계단 아치가 터지며 충격파, 포효')
clip('Leap_Recover', 66, [(0, LP_END, 'B'), (14, ov(LP_END, Hips={'l': (0, -0.12, -0.52), 'r': (28, 0, 0)}), 'B'),
                          (38, ov(LP_CROUCH, Hips={'l': (0, 0.0, -0.3), 'r': (18, 0, 0)}, Stair1__L={'r': (0, 0, 0)}, Stair1__R={'r': (0, 0, 0)},
                                  Stair2__L={'r': (0, 0, 0)}, Stair2__R={'r': (0, 0, 0)}), 'B'), (54, ov(S, Hips={'l': (0, -0.04, -0.14), 'r': (12, 0, 0)}), 'B'), (66, S, 'B')],
     desc='무릎을 펴며 일어섬')
# 기타
clip('Hit', 24, [(0, S, 'O'), (4, HIT, 'B'), (12, ov(S, Chest={'r': (13, -1, -2)}), 'B'), (24, S, 'B')], desc='짧은 움찔 (공격을 끊지 않는 강도)')
clip('Enrage', 150, [(0, S, 'B'), (20, EN_HUNCH, 'B'), (78, ov(EN_HUNCH, Hips={'l': (0, 0, -0.26), 'r': (20, 0, 0)}, Chest={'r': (22, 0, 0)}), 'I'),
                     (90, EN_ROAR, 'B'), (128, ov(EN_ROAR, Chest={'r': (-22, 0, 0)}, Stair2__L={'r': (0, -38, 0)}, Stair2__R={'r': (0, 38, 0)}), 'B'),
                     (150, S2, 'B')], p2=True,
     noise=[(20, 80, TREM_UP + ['IK_Hand.L', 'IK_Hand.R', 'Stair.L1', 'Stair.R1', 'Stair.L2', 'Stair.R2'], 1.8, 13),
            (88, 130, TREM_UP + ['Stair.L2', 'Stair.R2'], 2.6, 14)], desc='페이즈 전환: 억눌린 떨림 → 계단 아치가 갈라지며 포효')
DE_SLUMP = side(P(Hips={'l': (0, -0.02, -0.24), 'r': (15, 0, 3)}, Spine={'r': (14, 0, 0)}, Chest={'r': (20, 0, -3)},
                  Mask={'r': (6, 0, -6)}, Shoulder=(0, -9, 8), hand=((-1.18, -1.05, 0.56), (-4, 0, 6)),
                  elbow=(-1.7, 1.4, 1.2)), 'R', hand=((1.08, -0.9, 0.56), (-6, 0, -4)))
DE_SLUMP2 = ov(DE_SLUMP, Hips={'l': (0, -0.02, -0.27), 'r': (16, 0, 3)}, Chest={'r': (22, 0, -3)}, Mask={'r': (9, 0, -7)})
clip('Death', 180, [(0, S, 'O'), (6, DE_STAG, 'B'), (24, DE_SCREAM, 'B'), (60, ov(DE_SCREAM, Chest={'r': (-30, 0, 0)}), 'B'),
                    (66, ov(DE_SCREAM, Chest={'r': (-29, 0, 0)}), 'B'), (92, ov(DE_SLUMP, Hips={'l': (0, 0.02, -0.18), 'r': (6, 0, 2)}, Chest={'r': (6, 0, -2)}), 'B'),
                    (124, DE_SLUMP2, 'B'), (140, DE_SLUMP, 'B'), (180, DE_SLUMP, 'B')],
     noise=[(20, 62, TREM_UP + ['IK_Hand.L', 'IK_Hand.R'], 3.0, 14)],
     desc='비명 중 계단이 등 뒤로 떨어짐 → 비명이 끊기고 힘 빠진 채 선 자세로 멈춤(쓰러지지 않음)')


# ---------------- 질주 사이클 (절차 생성) ----------------
def gallop(name, N, v, duty_h, duty_f, body, step=2, desc=''):
    T = N / 60.0
    Dh, Df = v * duty_h * T, v * duty_f * T
    ph = {'IK_Hand.L': 0.0, 'IK_Hand.R': 0.14, 'IK_Foot.R': 0.5, 'IK_Foot.L': 0.63}
    keys = []
    for f in range(0, N + 1, step):
        t = (f % N) / N
        d = {}
        for b, phi in ph.items():
            hand = b.startswith('IK_Hand')
            s_ = 1 if b.endswith('.L') else -1
            base = REST['IK_Hand'] if hand else REST['IK_Foot']
            cx = base[0] * (1 if s_ == 1 else -1) + (-0.08 if hand else 0) * s_
            cy = base[1] + (body['hand_y'] if hand else body['foot_y'])
            gz = base[2] - (0.04 if hand else 0)
            D = Dh if hand else Df; du = duty_h if hand else duty_f
            hgt = body['lift_h'] if hand else body['lift_f']
            u = (t - phi) % 1.0
            if u < du:
                s = u / du; y = cy - D / 2 + s * D; z = gz; rot = (-10 + 25 * s, 0, 0) if hand else (30 * max(0, s - 0.6) / 0.4, 0, 0)
                if not hand: z += 0.42 * math.sin(math.radians(rot[0]))  # 뒤꿈치 들 때 발목도 올라감
            else:
                s = (u - du) / (1 - du); e = s * s * (3 - 2 * s)
                y = cy + D / 2 - e * D; z = gz + hgt * math.sin(math.pi * s)
                rot = (15 - 45 * s, 0, 0) if hand else (30 - 40 * s, 0, 0)
                if not hand: z += 0.42 * max(0, math.sin(math.radians(rot[0])))
            d[b] = {'p': (cx, y, z), 'r': rot if s_ == 1 else mir_r(rot)}
        a = 2 * math.pi * t
        bob = body['bob'] * math.cos(a * 2 - 2 * math.pi * 0.15)
        pitch = body['pitch'] + body['pitch_amp'] * math.sin(a - 0.5)
        roll = 3 * math.sin(a)
        d['Hips'] = {'l': (0, body['hips_y'], body['hips_z'] + bob), 'r': (pitch, roll, -4 * math.sin(a))}
        d['Spine'] = {'r': (body['spine'], 0, 3 * math.sin(a))}
        d['Chest'] = {'r': (body['chest'] - 0.6 * body['pitch_amp'] * math.sin(a - 0.5), -roll, 6 * math.sin(a))}
        d['Mask'] = {'r': (-(pitch + body['spine'] + body['chest']) + body['look'], 0, -5 * math.sin(a))}
        d['Shoulder.L'] = {'r': (0, 6 + 6 * math.sin(a), 10 * math.sin(a))}
        d['Shoulder.R'] = {'r': (0, -(6 + 6 * math.sin(a + 0.9)), 10 * math.sin(a + 0.9))}
        d['Pole_Elbow.L'] = {'p': (-1.9, 1.3, 1.3)}; d['Pole_Elbow.R'] = {'p': (1.9, 1.3, 1.3)}
        d['Pole_Knee.L'] = {'p': REST['Pole_Knee']}; d['Pole_Knee.R'] = {'p': mir_p(REST['Pole_Knee'])}
        d['Stair.L1'] = {'r': (body['stair'], 0, 0)}; d['Stair.R1'] = {'r': (body['stair'], 0, 0)}
        keys.append((f, d, 'B'))
    clip(name, N, keys, loop=True, desc=desc)


gallop('Run', 48, 4.0, 0.40, 0.30, dict(hand_y=-0.35, foot_y=0.02, lift_h=0.42, lift_f=0.30, bob=0.05, pitch=16, pitch_amp=4,
                                         hips_y=-0.05, hips_z=-0.14, spine=8, chest=10, look=-12, stair=0), desc='주먹을 짚는 무거운 질주 (4m/s)')
gallop('Charge_Run', 24, 19.0, 0.30, 0.16, dict(hand_y=-0.6, foot_y=0.15, lift_h=0.55, lift_f=0.38, bob=0.06, pitch=26, pitch_amp=6,
                                                 hips_y=-0.1, hips_z=-0.30, spine=14, chest=16, look=-6, stair=18), desc='계단을 앞세운 돌진 질주 (19m/s)')
