import sys; sys.path.insert(0,'D:/AW_ClaudeBoss')
from common import *
o=load(); P=coords(o); C=colors(o); cl,gl,mk=classify(C); lab=islands(o)
print('bbox',P.min(0).round(3),P.max(0).round(3))
print('cloth',cl.sum(),'glow',gl.sum(),'mask',mk.sum(),'n',len(P))
print('mask center',P[mk].mean(0).round(3), P[mk].min(0).round(3),P[mk].max(0).round(3))
n=lab.max()+1
big=[]
for i in range(n):
    m=lab==i; c=m.sum()
    big.append((c,i,cl[m].mean(),P[m].min(0),P[m].max(0)))
big.sort(key=lambda x:-x[0])
for c,i,f,a,b in big[:25]: print(c,i,round(f,2),a.round(2),b.round(2))
import collections
print('cloth-ish islands',sum(1 for x in big if x[2]>0.6),'stone islands',sum(1 for x in big if x[2]<0.2))
np.save('D:/AW_ClaudeBoss/lab.npy',lab)
