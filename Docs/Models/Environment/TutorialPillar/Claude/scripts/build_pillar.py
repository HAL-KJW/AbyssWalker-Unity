# 망각의 심연 석조 기둥 (Claude 버전) 생성 스크립트
# 사용: blender -b -P build_pillar.py -- <저장할 .blend 경로>
import bpy, bmesh, math, random, sys
from mathutils import Vector, Matrix

OUT = sys.argv[sys.argv.index("--") + 1]
rng = random.Random(7)

# ---------- 장면 초기화 ----------
bpy.ops.wm.read_factory_settings(use_empty=True)
scene = bpy.context.scene
col = scene.collection

# ---------- 치수 (m) ----------
H_TIER1, W_TIER1 = 0.44, 1.24
H_TIER2, W_TIER2 = 0.22, 0.92
W_SHAFT = 0.61
Z_SHAFT0 = H_TIER1 + H_TIER2
COURSES = [0.98, 0.84, 0.66]                # 기둥 몸통 단 높이 (긴 석판)
Z_CAP0 = Z_SHAFT0 + sum(COURSES)             # 3.12
H_CAP, W_CAP = 0.17, 0.69
TOTAL_H = 3.5
GAP = 0.007


# ---------- 블록 생성 ----------
def make_block(name, center, size, chips=3, chip_depth=(0.02, 0.06), big=(), jitter=0.008, seed=None):
    """마모된 석재 블록. big: [(법선, 깊이)] 지정 파손"""
    r = random.Random(seed if seed is not None else rng.random())
    bm = bmesh.new()
    bmesh.ops.create_cube(bm, size=1.0)
    for v in bm.verts:
        v.co = Vector((v.co.x * size[0], v.co.y * size[1], v.co.z * size[2]))
    half = Vector(size) * 0.5

    # 긴 면은 잘게 나눠 표면 울퉁불퉁
    for axis in range(3):
        cuts = int(size[axis] / 0.24)
        if cuts > 0:
            edges = [e for e in bm.edges
                     if abs((e.verts[0].co - e.verts[1].co)[axis]) > size[axis] * 0.9]
            bmesh.ops.subdivide_edges(bm, edges=edges, cuts=cuts, use_grid_fill=True)

    # 안쪽으로만 흔들기 (외곽 실루엣 유지)
    for v in bm.verts:
        co = v.co.copy()
        for a in range(3):
            if abs(abs(co[a]) - half[a]) < 1e-4:
                co[a] -= math.copysign(r.uniform(0, jitter), co[a])
        v.co = co

    def cut(n, depth):
        n = n.normalized()
        support = max(v.co.dot(n) for v in bm.verts)
        ret = bmesh.ops.bisect_plane(bm, geom=bm.verts[:] + bm.edges[:] + bm.faces[:], dist=1e-5,
                                     plane_co=n * (support - depth), plane_no=n, clear_outer=True)
        edges = [e for e in ret["geom_cut"] if isinstance(e, bmesh.types.BMEdge)]
        if edges:
            try:
                bmesh.ops.contextual_create(bm, geom=edges)
            except Exception:
                bmesh.ops.holes_fill(bm, edges=edges)

    for _ in range(chips):
        axes = r.sample([0, 1, 2], r.choice([2, 3, 3]))
        n = Vector((0, 0, 0))
        for a in axes:
            n[a] = r.choice([-1, 1]) * r.uniform(0.35, 1.0)
        cut(n, r.uniform(*chip_depth))
    for n, d in big:
        cut(Vector(n), d)

    bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=1e-4)
    bmesh.ops.dissolve_degenerate(bm, edges=bm.edges, dist=1e-4)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    try:
        bmesh.ops.bevel(bm, geom=bm.edges[:], offset=0.006, segments=1, profile=0.5,
                        affect='EDGES', clamp_overlap=True)
    except Exception:
        pass
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)

    me = bpy.data.meshes.new(name)
    bm.to_mesh(me)
    bm.free()
    ob = bpy.data.objects.new(name, me)
    ob.location = center
    col.objects.link(ob)
    return ob


def irregular_splits(total, count, var):
    """구간을 불규칙하게 나눔"""
    w = [1 + rng.uniform(-var, var) for _ in range(count)]
    s = sum(w)
    pos, out = -total / 2, []
    for x in w:
        seg = total * x / s
        out.append((pos + seg / 2, seg))
        pos += seg
    return out


stones = []

# 1단 받침
for cx, sx in irregular_splits(W_TIER1, 4, 0.3):
    for cy, sy in irregular_splits(W_TIER1, 4, 0.3):
        hz = H_TIER1 + rng.uniform(-0.015, 0.005)
        stones.append(make_block("t1", (cx, cy, hz / 2), (sx - GAP * 0.6, sy - GAP * 0.6, hz), chips=rng.randint(2, 3), chip_depth=(0.015, 0.035)))

# 2단 받침
for cx, sx in irregular_splits(W_TIER2, 3, 0.25):
    for cy, sy in irregular_splits(W_TIER2, 3, 0.25):
        hz = H_TIER2 + rng.uniform(-0.01, 0.0)
        stones.append(make_block("t2", (cx, cy, H_TIER1 + hz / 2), (sx - GAP, sy - GAP, hz),
                                 chips=rng.randint(2, 3), chip_depth=(0.015, 0.045)))

# 몸통: 단마다 좌우/앞뒤 번갈아 2분할
z = Z_SHAFT0
def halves(split):
    a = W_SHAFT / 2 + split
    return [(-W_SHAFT / 2 + a / 2, a), (W_SHAFT / 2 - (W_SHAFT - a) / 2, W_SHAFT - a)]


# 단마다 2x2 석판, 지정 파손 위치: (단, x칸, y칸) -> [(법선, 깊이)]
BIG = {(1, 0, 0): [((-1, -0.6, 0.9), 0.09)], (0, 0, 0): [((-1, -0.4, 1.0), 0.07)],
       (2, 1, 0): [((0.8, -0.7, 1.0), 0.07)], (1, 1, 1): [((1, 0.6, -0.8), 0.08)]}
for i, h in enumerate(COURSES):
    xs = halves(rng.uniform(0.02, 0.07) * (1 if i % 2 == 0 else -1))
    ys = halves(rng.uniform(-0.06, 0.06))
    for jx, (cx, wx) in enumerate(xs):
        for jy, (cy, wy) in enumerate(ys):
            stones.append(make_block("shaft", (cx, cy, z + h / 2), (wx - GAP, wy - GAP, h - GAP),
                                     chips=rng.randint(1, 3), chip_depth=(0.02, 0.05),
                                     big=BIG.get((i, jx, jy), ())))
    z += h

# 머리 받침돌 (2x2)
for cx, sx in irregular_splits(W_CAP, 2, 0.2):
    for cy, sy in irregular_splits(W_CAP, 2, 0.2):
        stones.append(make_block("cap", (cx, cy, Z_CAP0 + H_CAP / 2), (sx - GAP, sy - GAP, H_CAP - GAP),
                                 chips=3, chip_depth=(0.02, 0.05)))

# 꼭대기 부서진 돌 무더기
Z_TOP0 = Z_CAP0 + H_CAP
top = [((-0.15, -0.12), (0.27, 0.30, 0.15)), ((0.13, -0.13), (0.25, 0.26, 0.11)),
       ((-0.04, 0.15), (0.48, 0.27, 0.13)), ((0.16, 0.12), (0.21, 0.22, TOTAL_H - Z_TOP0))]
for (cx, cy), s in top:
    stones.append(make_block("top", (cx, cy, Z_TOP0 + s[2] / 2), s, chips=3, chip_depth=(0.02, 0.05)))

# ---------- 푸른 균열 (앞면 -Y) ----------
def crack_strip(points, width, y, name):
    bm = bmesh.new()
    rows = []
    for k, p in enumerate(points):
        t = (points[min(k + 1, len(points) - 1)] - points[max(k - 1, 0)]).normalized()
        side = Vector((-t.y, t.x)) * (width(k) * 0.5)
        rows.append((bm.verts.new((p.x - side.x, y, p.y - side.y)),
                     bm.verts.new((p.x + side.x, y, p.y + side.y))))
    for a, b in zip(rows, rows[1:]):
        bm.faces.new((a[0], a[1], b[1], b[0]))
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    for f in bm.faces:  # 앞(-Y)을 보게
        if f.normal.y > 0:
            f.normal_flip()
    me = bpy.data.meshes.new(name)
    bm.to_mesh(me)
    bm.free()
    ob = bpy.data.objects.new(name, me)
    col.objects.link(ob)
    return ob


def jag(pts, amp, seed):
    r = random.Random(seed)
    out = [pts[0]]
    for a, b in zip(pts, pts[1:]):
        for t in (0.33, 0.66, 1.0):
            p = a.lerp(b, t)
            if t < 1.0:
                p += Vector((r.uniform(-amp, amp), r.uniform(-amp * 0.4, amp * 0.4)))
            out.append(p)
    return out


main = jag([Vector(v) for v in [(-0.02, Z_SHAFT0 - 0.02), (-0.03, 0.90), (-0.02, 1.22),
                                 (0.10, 1.40), (0.31, 1.66)]], 0.01, 3)
branch = jag([Vector(v) for v in [(0.10, 1.40), (0.13, 1.50)]], 0.006, 5)
YF = -W_SHAFT / 2 - 0.0015
glow_objs = []
for pts, w0, nm in [(main, 0.014, "m")]:
    n = len(pts)
    g = crack_strip(pts, lambda k, n=n, w0=w0: w0 * (0.45 + 0.55 * math.sin(math.pi * (k + 0.5) / n)) ** 0.5,
                    YF - 0.001, "crack_glow_" + nm)
    d = crack_strip(pts, lambda k, n=n, w0=w0: w0 * 2.6, YF, "crack_dark_" + nm)
    glow_objs.append(g)
    stones.append(d)

# 받침 윗면 빛 번짐 자국
bm = bmesh.new()
cx, cy, zz = -0.02,-W_SHAFT / 2 - 0.05, Z_SHAFT0 + 0.002
ring = [bm.verts.new((cx + math.cos(a) * 0.05 * (1 + 0.3 * math.sin(3 * a)),
                      cy + math.sin(a) * 0.035, zz)) for a in [i * math.tau / 10 for i in range(10)]]
bm.faces.new(ring)
me = bpy.data.meshes.new("crack_pool")
bm.to_mesh(me)
bm.free()
pool = bpy.data.objects.new("crack_dark_pool", me)
col.objects.link(pool)
pass  # 웅덩이 자국 사용 안 함
bpy.data.objects.remove(pool)

# ---------- 천 ----------
def superellipse(theta, r, n=16):
    c, s = math.cos(theta), math.sin(theta)
    return Vector((r * math.copysign(abs(c) ** (2 / n), c), r * math.copysign(abs(s) ** (2 / n), s), 0))


def ribbon(bm, uvl, centers, ups, widths, normals, serr=0.0, seed=0, cup=0.012, fold=0.0):
    """중심선·폭 방향·폭으로 천 띠 생성. 가장자리를 톱니 모양으로 찢음"""
    r = random.Random(seed)
    rows = []
    n = len(centers)
    for i in range(n):
        c, up, w, nm = centers[i], ups[i], widths[i], normals[i]
        tg = (centers[min(i + 1, n - 1)] - centers[max(i - 1, 0)]).normalized()
        bl = br = Vector((0, 0, 0))
        if serr > 0:
            # 뿌리 쪽으로 기운 톱니 (깃털처럼 찢긴 가장자리)
            tl = i % 3 == 0 and r.random() > 0.2
            tr = (i + 1) % 3 == 0 and r.random() > 0.2
            ml = r.uniform(1.0, 1.15) if tl else r.uniform(0.82, 0.94)
            mr = r.uniform(1.0, 1.15) if tr else r.uniform(0.82, 0.94)
            if r.random() < 0.06:
                ml *= 0.45
            if r.random() < 0.06:
                mr *= 0.45
            step = (centers[min(i + 1, n - 1)] - centers[max(i - 1, 0)]).length * 0.5
            bl = -tg * step * 1.2 if tl else Vector((0, 0, 0))
            br = -tg * step * 1.2 if tr else Vector((0, 0, 0))
        else:
            ml = mr = 1.0 + r.uniform(-0.06, 0.06)
        rows.append((bm.verts.new(c - up * (w * 0.5 * ml) + bl),
                     bm.verts.new(c + nm * cup * (1 + fold * math.sin(i * 0.45 + seed)) + up * r.uniform(-0.1, 0.1) * w * 0.2),
                     bm.verts.new(c + up * (w * 0.5 * mr) + br)))
    for i in range(n - 1):
        a, b = rows[i], rows[i + 1]
        for k in range(2):
            f = bm.faces.new((a[k], a[k + 1], b[k + 1], b[k]))
            for loop, (u, v) in zip(f.loops, [(i / (n - 1), k / 2), (i / (n - 1), (k + 1) / 2),
                                               ((i + 1) / (n - 1), (k + 1) / 2), ((i + 1) / (n - 1), k / 2)]):
                loop[uvl].uv = (u, v)


cloth_bm = bmesh.new()
uvl = cloth_bm.loops.layers.uv.new("UVMap")

# 감싼 띠: 뒤(90도)에서 시작해 앞을 두 번 지나 오른쪽(+X)에서 끝
R_BAND = 0.33
TH0, TH1 = math.radians(90), math.radians(720)
Z0, Z1 = 2.25, 2.55
TILT = 0.50          # 오른쪽(+X)으로 갈수록 올라가는 사선 감기
N = 160


def band_point(t):
    th = TH0 + (TH1 - TH0) * t
    p = superellipse(th, R_BAND + 0.014 * t + 0.005 * math.sin(th * 3.0))
    p.z = Z0 + (Z1 - Z0) * t + TILT * p.x + 0.012 * math.sin(th * 2.3)
    return p, th


cs, us, ws, ns = [], [], [], []
for i in range(N):
    t = i / (N - 1)
    p, th = band_point(t)
    pa, _ = band_point(max(t - 0.004, 0))
    pb, _ = band_point(min(t + 0.004, 1))
    tang = (pb - pa).normalized()
    outward = p.to_2d().to_3d().normalized()
    up = tang.cross(outward).normalized()
    if up.z < 0:
        up = -up
    outward = up.cross(tang).normalized()
    if outward.dot(p.to_2d().to_3d()) < 0:
        outward = -outward
    cs.append(p); us.append(up); ns.append(outward)
    ws.append(0.16 + 0.03 * math.sin(th * 1.7) + 0.03 * t)
ribbon(cloth_bm, uvl, cs, us, ws, ns, serr=0.0, seed=1, cup=0.018, fold=1.2)


def strip(root, length, droop, rise_tip, yspread, wave_amp, wave_fq, phase, width0, twist, seed,
          direction=Vector((1, 0, 0)), rows=36, tail_pow=1.6):
    cs, us, ws, ns = [], [], [], []
    pts = []
    for i in range(rows):
        s = i / (rows - 1)
        p = root + direction * (length * s)
        p.z += -droop * s ** tail_pow + rise_tip * s ** 3 + wave_amp * math.sin(math.tau * wave_fq * s + phase) * s
        p.y += yspread * s + 0.6 * wave_amp * math.sin(math.tau * wave_fq * 0.7 * s + phase * 1.3) * s
        pts.append(p)
    for i, p in enumerate(pts):
        s = i / (rows - 1)
        tng = (pts[min(i + 1, rows - 1)] - pts[max(i - 1, 0)]).normalized()
        up = Vector((0, 0, 1))
        if abs(tng.z) > 0.8:      # 수직으로 늘어진 천은 X축을 폭 방향으로
            up = Vector((1, 0, 0))
        up = (up - tng * up.dot(tng)).normalized()
        ang = twist * math.sin(math.pi * s * 1.3 + phase)
        up = (Matrix.Rotation(ang, 3, tng) @ up).normalized()
        nm = tng.cross(up).normalized()
        w = width0 * max(0.0, 1 - 0.92 * s ** 1.3) + 0.004
        cs.append(p); us.append(up); ws.append(w); ns.append(nm)
    ribbon(cloth_bm, uvl, cs, us, ws, ns, serr=1.0, seed=seed, cup=0.015)


# 바람 방향(+X) 줄기
S = [  # root(x,y,z), 길이, 처짐, 끝 들림, y퍼짐, 파도, 주파수, 위상, 폭, 비틀림
    ((0.33, -0.08, 2.74), 2.30, 0.05, 0.32, -0.20, 0.10, 1.3, 0.3, 0.30, 0.45),
    ((0.33, 0.06, 2.68), 2.10, 0.18, 0.24, 0.12, 0.10, 1.2, 1.5, 0.30, 0.55),
    ((0.33, -0.16, 2.60), 2.00, 0.34, 0.18, -0.30, 0.09, 1.1, 2.4, 0.28, 0.45),
    ((0.33, 0.14, 2.54), 1.85, 0.46, 0.10, 0.22, 0.08, 1.4, 0.9, 0.27, 0.6),
    ((0.33, -0.04, 2.48), 1.75, 0.66, 0.05, -0.12, 0.09, 1.0, 3.1, 0.25, 0.5),
    ((0.33, 0.20, 2.42), 1.50, 0.74, 0.00, 0.32, 0.07, 1.2, 4.0, 0.22, 0.45),
    ((0.33, -0.22, 2.38), 1.30, 0.80, 0.00, -0.34, 0.07, 0.9, 5.0, 0.20, 0.6),
]
for k, (root, L, dr, rt, ys, wa, wf, ph, w0, tw) in enumerate(S):
    strip(Vector(root), L, dr, rt, ys, wa, wf, ph, w0, tw, seed=10 + k,
          direction=Vector((1, 0, 0.02)).normalized(), rows=46)

# 왼쪽으로 늘어진 줄기
for k, (root, L, xs, w0, ph) in enumerate([((-0.34, -0.18, 2.30), 1.05, -0.28, 0.20, 0.4),
                                            ((-0.34, 0.02, 2.36), 0.90, -0.20, 0.17, 1.7),
                                            ((-0.22, -0.345, 2.24), 0.60, -0.12, 0.13, 2.6)]):
    strip(Vector(root), L, 0.0, 0.0, 0.0, 0.03, 1.0, ph, w0, 0.35, seed=40 + k,
          direction=Vector((xs, -0.05, -1)).normalized(), rows=30)

cloth_me = bpy.data.meshes.new("TutorialPillar_Cloth")
cloth_bm.to_mesh(cloth_me)
cloth_bm.free()
cloth = bpy.data.objects.new("TutorialPillar_Cloth", cloth_me)
col.objects.link(cloth)
for p in cloth_me.polygons:
    p.use_smooth = True


# ---------- 재질 ----------
def nodes_of(mat):
    nt = mat.node_tree
    nt.nodes.clear()
    return nt, nt.nodes, nt.links


def sock(node, name, typ=None, out=False):
    for s in (node.outputs if out else node.inputs):
        if s.name == name and (typ is None or s.type == typ):
            return s
    raise KeyError(name)


def mix(nodes, links, fac, a, b, blend='MIX'):
    m = nodes.new("ShaderNodeMix")
    m.data_type = 'RGBA'
    m.blend_type = blend
    if isinstance(fac, float):
        m.inputs[0].default_value = fac
    else:
        links.new(fac, m.inputs[0])
    for s, v in ((sock(m, "A", 'RGBA'), a), (sock(m, "B", 'RGBA'), b)):
        if isinstance(v, tuple):
            s.default_value = v + (1,) if len(v) == 3 else v
        else:
            links.new(v, s)
    return sock(m, "Result", 'RGBA', out=True)


def ramp(nodes, links, inp, stops):
    r = nodes.new("ShaderNodeValToRGB")
    links.new(inp, r.inputs[0])
    els = r.color_ramp.elements
    while len(els) < len(stops):
        els.new(0.5)
    for e, (p, c) in zip(els, stops):
        e.position = p
        e.color = c + (1,) if len(c) == 3 else c
    return r.outputs[0]


# 석재: 붓 터치처럼 면 단위 색 얼룩 + 모서리 밝힘 + 틈 어둡게
stone_mat = bpy.data.materials.new("M_Pillar_Stone")
nt, N_, L_ = nodes_of(stone_mat)
out = N_.new("ShaderNodeOutputMaterial")
bsdf = N_.new("ShaderNodeBsdfPrincipled")
L_.new(bsdf.outputs[0], out.inputs[0])
tc = N_.new("ShaderNodeTexCoord")
geo = N_.new("ShaderNodeNewGeometry")

# 셀 좌표: 세로로 늘이고 노이즈로 휘게
mpv = N_.new("ShaderNodeMapping"); mpv.inputs["Scale"].default_value = (1.0, 1.0, 0.6)
L_.new(tc.outputs["Object"], mpv.inputs[0])
nw = N_.new("ShaderNodeTexNoise"); nw.inputs["Scale"].default_value = 5.0
L_.new(tc.outputs["Object"], nw.inputs["Vector"])
nws = N_.new("ShaderNodeVectorMath"); nws.operation = 'SCALE'; nws.inputs["Scale"].default_value = 0.06
L_.new(nw.outputs["Color"], nws.inputs[0])
pw = N_.new("ShaderNodeVectorMath"); pw.operation = 'ADD'
L_.new(mpv.outputs[0], pw.inputs[0]); L_.new(nws.outputs[0], pw.inputs[1])

FACET = 9.5   # 정 자국 조각 크기
vor = N_.new("ShaderNodeTexVoronoi"); vor.inputs["Scale"].default_value = FACET
L_.new(pw.outputs[0], vor.inputs["Vector"])
vl = N_.new("ShaderNodeTexVoronoi"); vl.feature = 'DISTANCE_TO_EDGE'; vl.inputs["Scale"].default_value = FACET
L_.new(pw.outputs[0], vl.inputs["Vector"])
vor2 = N_.new("ShaderNodeTexVoronoi"); vor2.inputs["Scale"].default_value = 22.0
L_.new(tc.outputs["Object"], vor2.inputs["Vector"])
noi = N_.new("ShaderNodeTexNoise"); noi.inputs["Scale"].default_value = 2.2; noi.inputs["Detail"].default_value = 3
L_.new(tc.outputs["Object"], noi.inputs["Vector"])

# 조각마다 다른 톤 (붓 터치)
cell = N_.new("ShaderNodeSeparateColor"); L_.new(sock(vor, "Color", out=True), cell.inputs[0])
mixv = N_.new("ShaderNodeMath"); mixv.operation = 'MULTIPLY_ADD'
L_.new(cell.outputs[0], mixv.inputs[0]); mixv.inputs[1].default_value = 0.65
nsc = N_.new("ShaderNodeMath"); nsc.operation = 'MULTIPLY'
L_.new(noi.outputs[0], nsc.inputs[0]); nsc.inputs[1].default_value = 0.45
L_.new(nsc.outputs[0], mixv.inputs[2])
base0 = ramp(N_, L_, mixv.outputs[0], [(0.20, (0.060, 0.050, 0.064)), (0.45, (0.086, 0.072, 0.088)),
                                        (0.66, (0.120, 0.096, 0.108)), (0.84, (0.170, 0.128, 0.130))])
base0.node.color_ramp.interpolation = 'CONSTANT'
# 조각 경계: 어두운 금 + 옆의 밝은 테
line = N_.new("ShaderNodeMapRange"); L_.new(vl.outputs["Distance"], line.inputs[0])
line.inputs[1].default_value = 0.014; line.inputs[2].default_value = 0.004
halo = N_.new("ShaderNodeMapRange"); L_.new(vl.outputs["Distance"], halo.inputs[0])
halo.inputs[1].default_value = 0.05; halo.inputs[2].default_value = 0.016
lmask = N_.new("ShaderNodeMapRange"); L_.new(noi.outputs[0], lmask.inputs[0])
lmask.inputs[1].default_value = 0.38; lmask.inputs[2].default_value = 0.5
lm = N_.new("ShaderNodeMath"); lm.operation = 'MULTIPLY'
L_.new(line.outputs[0], lm.inputs[0]); L_.new(lmask.outputs[0], lm.inputs[1])
hm = N_.new("ShaderNodeMath"); hm.operation = 'MULTIPLY'
L_.new(halo.outputs[0], hm.inputs[0]); L_.new(lmask.outputs[0], hm.inputs[1])
hm2 = N_.new("ShaderNodeMath"); hm2.operation = 'MULTIPLY'; L_.new(hm.outputs[0], hm2.inputs[0]); hm2.inputs[1].default_value = 0.45
baseh = mix(N_, L_, hm2.outputs[0], base0, (0.22, 0.15, 0.14))
base = mix(N_, L_, lm.outputs[0], baseh, (0.022, 0.018, 0.028))

# 윗면은 조금 밝게
up = N_.new("ShaderNodeSeparateXYZ"); L_.new(geo.outputs["Normal"], up.inputs[0])
upm = N_.new("ShaderNodeMapRange"); L_.new(up.outputs[2], upm.inputs[0])
upm.inputs[1].default_value = 0.3; upm.inputs[2].default_value = 1.0
upm.inputs[3].default_value = 0.0; upm.inputs[4].default_value = 0.35
col1 = mix(N_, L_, upm.outputs[0], base, (0.17, 0.135, 0.14))

# 모서리 감지(베벨 법선 vs 실제 법선)
bev = N_.new("ShaderNodeBevel"); bev.inputs["Radius"].default_value = 0.035; bev.samples = 8
dot = N_.new("ShaderNodeVectorMath"); dot.operation = 'DOT_PRODUCT'
L_.new(bev.outputs[0], dot.inputs[0]); L_.new(geo.outputs["True Normal"], dot.inputs[1])
edge = N_.new("ShaderNodeMapRange"); L_.new(dot.outputs["Value"], edge.inputs[0])
edge.inputs[1].default_value = 0.985; edge.inputs[2].default_value = 0.80
edge.inputs[3].default_value = 0.0; edge.inputs[4].default_value = 1.0
# 모서리 마모를 얼룩으로 끊기
en = N_.new("ShaderNodeMath"); en.operation = 'MULTIPLY'
L_.new(edge.outputs[0], en.inputs[0])
en2 = N_.new("ShaderNodeMapRange"); L_.new(noi.outputs[0], en2.inputs[0])
en2.inputs[1].default_value = 0.35; en2.inputs[2].default_value = 0.6
L_.new(en2.outputs[0], en.inputs[1])
col2 = mix(N_, L_, en.outputs[0], col1, (0.46, 0.25, 0.19))

# 틈 어둡게 (AO)
ao = N_.new("ShaderNodeAmbientOcclusion"); ao.inputs["Distance"].default_value = 0.12; ao.samples = 8
aor = ramp(N_, L_, ao.outputs["AO"], [(0.0, (0.25, 0.20, 0.32)), (0.85, (1, 1, 1))])
col3 = mix(N_, L_, 1.0, col2, aor, blend='MULTIPLY')
L_.new(col3, bsdf.inputs["Base Color"])
bsdf.inputs["Roughness"].default_value = 0.88

# 정 자국 같은 면 요철
bmp = N_.new("ShaderNodeBump"); bmp.inputs["Strength"].default_value = 0.35; bmp.inputs["Distance"].default_value = 0.02
bsum = N_.new("ShaderNodeMath"); bsum.operation = 'ADD'
L_.new(vor2.outputs["Distance"], bsum.inputs[0]); L_.new(line.outputs[0], bsum.inputs[1]); bsum.operation = 'SUBTRACT'
L_.new(bsum.outputs[0], bmp.inputs["Height"])
L_.new(bmp.outputs[0], bsdf.inputs["Normal"])

# 균열 자국 (어두운 홈)
crack_dark_mat = bpy.data.materials.new("M_Pillar_CrackDark")
nt, N_, L_ = nodes_of(crack_dark_mat)
out = N_.new("ShaderNodeOutputMaterial")
b2 = N_.new("ShaderNodeBsdfPrincipled")
b2.inputs["Base Color"].default_value = (0.012, 0.012, 0.03, 1)
b2.inputs["Emission Color"].default_value = (0.2, 0.45, 1.0, 1)
b2.inputs["Emission Strength"].default_value = 0.25
L_.new(b2.outputs[0], out.inputs[0])

# 균열 발광
glow_mat = bpy.data.materials.new("M_Pillar_CrackGlow")
nt, N_, L_ = nodes_of(glow_mat)
out = N_.new("ShaderNodeOutputMaterial")
em = N_.new("ShaderNodeEmission")
em.inputs["Color"].default_value = (0.35, 0.62, 1.0, 1)
em.inputs["Strength"].default_value = 5.0
L_.new(em.outputs[0], out.inputs[0])

# 천: 남색, 결 따라 밝은 줄, 찢긴 가장자리 밝게
cloth_mat = bpy.data.materials.new("M_Pillar_Cloth")
nt, N_, L_ = nodes_of(cloth_mat)
out = N_.new("ShaderNodeOutputMaterial")
bsdf = N_.new("ShaderNodeBsdfPrincipled")
L_.new(bsdf.outputs[0], out.inputs[0])
uv = N_.new("ShaderNodeUVMap")
mp = N_.new("ShaderNodeMapping"); mp.inputs["Scale"].default_value = (3.0, 4.0, 1.0)
L_.new(uv.outputs[0], mp.inputs[0])
cn = N_.new("ShaderNodeTexNoise"); cn.inputs["Scale"].default_value = 1.6; cn.inputs["Detail"].default_value = 0.5
L_.new(mp.outputs[0], cn.inputs["Vector"])
cbase = ramp(N_, L_, cn.outputs[0], [(0.38, (0.040, 0.036, 0.095)), (0.55, (0.075, 0.062, 0.160)),
                                     (0.70, (0.150, 0.125, 0.270))])
cbase.node.color_ramp.interpolation = 'CONSTANT'
sep = N_.new("ShaderNodeSeparateXYZ"); L_.new(uv.outputs[0], sep.inputs[0])
d5 = N_.new("ShaderNodeMath"); d5.operation = 'SUBTRACT'; L_.new(sep.outputs[1], d5.inputs[0]); d5.inputs[1].default_value = 0.5
ab = N_.new("ShaderNodeMath"); ab.operation = 'ABSOLUTE'; L_.new(d5.outputs[0], ab.inputs[0])
rim = N_.new("ShaderNodeMapRange"); L_.new(ab.outputs[0], rim.inputs[0])
rim.inputs[1].default_value = 0.40; rim.inputs[2].default_value = 0.5
ccol = mix(N_, L_, rim.outputs[0], cbase, (0.24, 0.17, 0.30))
ao2 = N_.new("ShaderNodeAmbientOcclusion"); ao2.inputs["Distance"].default_value = 0.15
aor2 = ramp(N_, L_, ao2.outputs["AO"], [(0.0, (0.35, 0.32, 0.5)), (0.9, (1, 1, 1))])
ccol2 = mix(N_, L_, 1.0, ccol, aor2, blend='MULTIPLY')
L_.new(ccol2, bsdf.inputs["Base Color"])
bsdf.inputs["Roughness"].default_value = 0.8
bsdf.inputs["Sheen Weight"].default_value = 0.15
bsdf.inputs["Sheen Tint"].default_value = (0.5, 0.45, 0.8, 1)
cloth_me.materials.append(cloth_mat)

# ---------- 석재 합치기 ----------
for ob in stones:
    nm = ob.name
    mat = crack_dark_mat if nm.startswith("crack_dark") else stone_mat
    ob.data.materials.append(stone_mat)
    ob.data.materials.append(crack_dark_mat)
    ob.data.materials.append(glow_mat)
    idx = 1 if nm.startswith("crack_dark") else 0
    for p in ob.data.polygons:
        p.material_index = idx
for ob in glow_objs:
    ob.data.materials.append(stone_mat)
    ob.data.materials.append(crack_dark_mat)
    ob.data.materials.append(glow_mat)
    for p in ob.data.polygons:
        p.material_index = 2

for ob in bpy.context.view_layer.objects:
    ob.select_set(False)
allstone = stones + glow_objs
for ob in allstone:
    ob.select_set(True)
bpy.context.view_layer.objects.active = allstone[0]
bpy.ops.object.join()
stone = bpy.context.view_layer.objects.active
stone.name = stone.data.name = "TutorialPillar_Stone"
# 원점을 바닥 중심으로
mw = stone.matrix_world.copy()
stone.data.transform(mw)
stone.matrix_world = Matrix.Identity(4)
# 크기 확인용 표면 정리
for p in stone.data.polygons:
    p.use_smooth = False

# UV (Unity 베이크 대비)
for ob in (stone,):
    bpy.ops.object.select_all(action='DESELECT')
    ob.select_set(True)
    bpy.context.view_layer.objects.active = ob
    bpy.ops.object.mode_set(mode='EDIT')
    bpy.ops.mesh.select_all(action='SELECT')
    bpy.ops.uv.smart_project(angle_limit=math.radians(60), island_margin=0.004)
    bpy.ops.object.mode_set(mode='OBJECT')

# 묶기
root = bpy.data.objects.new("TutorialPillar", None)
col.objects.link(root)
stone.parent = root
cloth.parent = root

# 통계
dg = bpy.context.evaluated_depsgraph_get()
tris = 0
for ob in (stone, cloth):
    me = ob.evaluated_get(dg).to_mesh()
    me.calc_loop_triangles()
    tris += len(me.loop_triangles)
    print("TRIS", ob.name, len(me.loop_triangles))
    ob.evaluated_get(dg).to_mesh_clear()
zmax = max((stone.matrix_world @ v.co).z for v in stone.data.vertices)
print("TOTAL_TRIS", tris, "HEIGHT", round(zmax, 4))

bpy.ops.wm.save_as_mainfile(filepath=OUT)
