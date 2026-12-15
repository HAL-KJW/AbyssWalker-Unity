# 자세 입력 도우미: 회전은 아마추어 축 기준(도), 위치는 아마추어 축 기준(m)
import bpy, math
from mathutils import Euler, Matrix, Vector, Quaternion
def R(ao,n): return ao.data.bones[n].matrix_local.to_3x3()
def qw(ao,n,deg,order='XYZ'):
    W=Euler([math.radians(a) for a in deg],order).to_matrix()
    r=R(ao,n); return (r.inverted()@W@r).to_quaternion()
def lw(ao,n,off):
    return R(ao,n).inverted()@Vector(off)
def setpose(ao,d):
    for pb in ao.pose.bones: pb.rotation_quaternion=(1,0,0,0); pb.location=(0,0,0)
    for n,v in d.items():
        pb=ao.pose.bones[n]
        if 'r' in v: pb.rotation_quaternion=qw(ao,n,v['r'])
        if 'l' in v: pb.location=lw(ao,n,v['l'])
