"""Motion v1 사본에 등 계단 받침을 더한다."""
from pathlib import Path
import sys

import bpy
import bmesh
from mathutils import Vector


# 정면에서 본 외곽선 (가로 거리, 높이, 앞면 깊이, 뒷면 깊이), m
LEFT = [
    (.17, 2.36, -.04, .21), (.42, 2.17, -.10, .24), (.70, 2.22, -.11, .26),
    (.94, 2.38, -.13, .24), (1.04, 2.50, -.11, .28), (1.07, 2.65, -.07, .24),
    (1.00, 2.72, -.12, .20), (.84, 2.72, -.20, .21), (.80, 2.66, -.19, .24),
    (.66, 2.60, -.11, .25), (.55, 2.58, -.03, .24), (.34, 2.64, -.05, .18), (.23, 2.58, -.05, .18),
]
RIGHT = [
    (-.13, 2.36, -.07, .16), (.18, 2.22, -.08, .21), (.63, 2.20, -.08, .26),
    (.88, 2.33, -.01, .28), (1.02, 2.53, .04, .27), (1.09, 2.68, .12, .31),
    (1.06, 2.74, .13, .32), (1.07, 2.82, .15, .30), (.95, 2.86, .10, .28), (.86, 2.77, .05, .29),
    (.83, 2.65, .01, .32), (.70, 2.59, -.04, .30), (.56, 2.54, -.08, .24),
    (.36, 2.61, -.06, .23), (.23, 2.65, -.09, .21), (.09, 2.64, -.11, .19), (-.10, 2.59, -.08, .19),
]


def support(skin, side, outline):
    mesh = bpy.data.meshes.new("ArchSupport")
    count = len(outline)
    verts = [(side * p[0], p[k], p[1]) for k in (2, 3) for p in outline]
    faces = [list(range(count)), list(reversed(range(count, count * 2)))]
    for i in range(count):
        j = (i + 1) % count
        faces.append([i, i + count, j + count, j])
    if side < 0:
        faces = [f[::-1] for f in faces]
    mesh.from_pydata(verts, [], faces)
    bm = bmesh.new()
    bm.from_mesh(mesh)
    # 모서리를 깎고 기존 돌 무늬를 면 방향에 맞춘다.
    bmesh.ops.bevel(bm, geom=list(bm.edges) + list(bm.verts), offset=.021,
                    segments=1, affect='EDGES', clamp_overlap=True)
    bm.normal_update()
    uv = bm.loops.layers.uv.new(skin.data.uv_layers.active.name)
    for face in bm.faces:
        n = face.normal
        tangent = Vector((1, 0, 0)) if abs(n.x) < .8 else Vector((0, 1, 0))
        up = n.cross(tangent).normalized()
        right = up.cross(n)
        center = face.calc_center_median()
        for loop in face.loops:
            p = loop.vert.co - center
            loop[uv].uv = ((1025 + 89 * p.dot(right)) / 2048,
                           1 - (1458 - 130 * p.dot(up)) / 2048)
    bmesh.ops.triangulate(bm, faces=list(bm.faces))
    assert all(e.is_manifold for e in bm.edges)
    bm.to_mesh(mesh)
    bm.free()
    mesh.materials.append(skin.data.materials[0])
    obj = bpy.data.objects.new(mesh.name, mesh)
    bpy.context.scene.collection.objects.link(obj)
    obj.matrix_world = skin.matrix_world
    obj.vertex_groups.new(name="Chest").add(list(range(len(mesh.vertices))), 1, 'REPLACE')
    obj.select_set(True)


def build():
    src = Path(bpy.data.filepath)
    dest = Path(sys.argv[sys.argv.index("--") + 1]).resolve()
    assert src.name == "Enemy_TutorialBoss_Claude_Motion_v1.blend"
    assert dest.suffix == ".blend" and not dest.exists()
    skin = bpy.data.objects["TutorialBoss_Skin"]
    bpy.ops.object.select_all(action='DESELECT')
    bpy.context.view_layer.objects.active = skin
    skin.select_set(True)
    support(skin, -1, LEFT)
    support(skin, 1, RIGHT)
    bpy.ops.object.join()
    assert len(skin.data.materials) == 1
    bpy.ops.wm.save_as_mainfile(filepath=str(dest), compress=True)


if __name__ == "__main__":
    build()
