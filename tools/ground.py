"""Heights of the ground for spawn areas, read from the maps of a High Five client. The client is only read, never changed.
The server's data gives an area only its lowest and highest height, and the original server finds the ground with geodata.
Run: python -X utf8 tools/ground.py <client folder>      (needs numpy; about half a minute)
Writes Data/ground.tsv:
  area  <low,high,corners>  x,y,z x,y,z ...     points on the ground inside a spawn area
  spot  x,y,z               z                   the floor under fixed spawns that do not stand on it
All of these are bare floors. The place of a creature is the middle of its body, half its size higher.
and Data/terrain.gz: for each map its two numbers (bytes) and 256 x 256 heights of the open land, 128 apart, as 16-bit numbers;
-32768 where the land has a hole."""
import gzip,struct,os,sys,functools,collections,random
import xml.etree.ElementTree as ET
from concurrent.futures import ProcessPoolExecutor
from pathlib import Path
import numpy as np
np.seterr(all='ignore')
C=os.environ.get('HF_CLIENT') or sys.argv[1].replace('\\','/').rstrip('/')+'/'
os.environ['HF_CLIENT']=C
DATA=Path(__file__).resolve().parents[1]/'Data'
H=str(DATA)+'/'
def raw(path):
    b=open(path,'rb').read()
    if b[:22]=='Lineage2Ver'.encode('utf-16le'):
        v=b[22:28].decode('utf-16le');b=b[28:]
        k=0xAC if v=='111' else sum(ord(c) for c in os.path.basename(path).lower())&255
        k=k if (b[0]^k)==0xC1 else b[0]^0xC1
        b=b.translate(bytes(i^k for i in range(256)))
    return b
class P:
    def __init__(s,path):
        s.path=path;b=s.b=raw(path);assert b[:4]==b'\xc1\x83\x2a\x9e',path
        s.ver,s.lic,fl,nc,no,ec,eo,ic,io=struct.unpack_from('<HHIIIIIII',b,4)
        s.names=[];p=no
        for _ in range(nc):
            n,p=s.ci(p)
            if n<0:t=b[p:p-2*n].decode('utf-16le');p+=-2*n
            else:t=b[p:p+n].decode('latin1');p+=n
            s.names.append(t.rstrip('\0'));p+=4
        s.imp=[];p=io
        for _ in range(ic):
            a,p=s.ci(p);c,p=s.ci(p);o,=struct.unpack_from('<i',b,p);p+=4;n,p=s.ci(p);s.imp.append((s.names[c],o,s.names[n]))
        s.exp=[];p=eo
        for _ in range(ec):
            c,p=s.ci(p);u,p=s.ci(p);o,=struct.unpack_from('<i',b,p);p+=4;n,p=s.ci(p);f,=struct.unpack_from('<I',b,p);p+=4;z,p=s.ci(p);q=0
            if z:q,p=s.ci(p)
            s.exp.append((c,o,s.names[n],f,z,q))
    def ci(s,p):
        b=s.b;x=b[p];p+=1;neg=x&128;v=x&63
        if x&64:
            sh=6
            while True:
                x=b[p];p+=1;v|=(x&127)<<sh;sh+=7
                if not x&128:break
        return (-v if neg else v),p
    def name(s,r):return None if r==0 else s.exp[r-1][2] if r>0 else s.imp[-r-1][2]
    def cls(s,e):return s.name(e[0]) or 'Class'
    def full(s,r):
        o=[]
        while r:
            if r>0:o.append(s.exp[r-1][2]);r=s.exp[r-1][1]
            else:o.append(s.imp[-r-1][2]);r=s.imp[-r-1][1]
        return '.'.join(o[::-1])
    def props(s,e):
        p=e[5];b=s.b;d={}
        if e[3]&0x02000000:
            n,p=s.ci(p);n2,p=s.ci(p);p+=12
            if n:_,p=s.ci(p)
        while True:
            n,p=s.ci(p);n=s.names[n]
            if n=='None':return d,p
            i=b[p];p+=1;t=i&15;sz=(i>>4)&7;st=None
            if t==10:st,p=s.ci(p);st=s.names[st]
            if sz<5:sz=(1,2,4,12,16)[sz]
            elif sz==5:sz=b[p];p+=1
            elif sz==6:sz,=struct.unpack_from('<H',b,p);p+=2
            else:sz,=struct.unpack_from('<I',b,p);p+=4
            ix=0
            if t==3:v=bool(i&128)
            else:
                if i&128:
                    ix=b[p];p+=1
                    if ix&128:
                        if ix&64:ix=(ix&63)<<24|b[p]<<16|b[p+1]<<8|b[p+2];p+=3
                        else:ix=(ix&127)<<8|b[p];p+=1
                x=b[p:p+sz]
                v=x[0] if t==1 else struct.unpack('<i',x)[0] if t==2 else struct.unpack('<f',x)[0] if t==4 else s.ci(p)[0] if t in(5,6) else struct.unpack('<3f',x) if st=='Vector' else struct.unpack('<3i',x) if st=='Rotator' else (st,x)
                p+=sz
            d[n if not ix else f'{n}[{ix}]']=v
@functools.lru_cache(None)
def idx(kind):return {os.path.splitext(f)[0].lower():C+kind+'/'+f for f in os.listdir(C+kind)}
@functools.lru_cache(None)
def pk(kind,n):return P(idx(kind)[n]) if n in idx(kind) else None
@functools.lru_cache(None)
def table(pkg):
    p=pk('StaticMeshes',pkg);return p,({e[2].lower():e for e in p.exp if p.cls(e)=='StaticMesh'} if p else {})
def arr(p,o,size):
    n,o=p.ci(o);return n,o,o+n*size
@functools.lru_cache(None)
def mesh(pkg,name):
    p,t=table(pkg);e=t.get(name)
    if e is None:return None
    d,o=p.props(e);o+=41
    n,a,o=arr(p,o,14);o+=25
    n,a,o=arr(p,o,24);v=np.frombuffer(p.b,'<f4',n*6,a).reshape(n,6)[:,:3].astype(float);o+=4
    for _ in (1,2):n,a,o=arr(p,o,4);o+=4
    k,o=p.ci(o)
    for _ in range(k):n,a,o=arr(p,o,8);o+=8
    n,a,o=arr(p,o,2);i=np.frombuffer(p.b,'<u2',n,a);assert n%3==0 and (n==0 or i.max()<len(v)),(pkg,name)
    return v[i.reshape(-1,3).astype(int)]
def rot(r):
    p,y,q=[x*np.pi/32768 for x in r];sp,cp,sy,cy,sr,cr=np.sin(p),np.cos(p),np.sin(y),np.cos(y),np.sin(q),np.cos(q)
    return np.array([[cp*cy,cp*sy,sp],[sr*sp*cy-cr*sy,sr*sp*sy+cr*cy,-sr*cp],[-(cr*sp*cy+sr*sy),cy*sr-cr*sp*sy,cr*cp]])
def polys(p,e):
    b=p.b;d,o=p.props(e);end=e[5]+e[4];n,=struct.unpack_from('<i',b,o);o+=8;T=[];S=[]
    for k in range(n):
        for z in range(o,min(o+80,end-60)):
            w,y=p.ci(z)
            if 3<=w<=16 and y+48+12*w<=end:
                N=struct.unpack_from('<3f',b,y+12)
                if abs(sum(c*c for c in N)-1)<1e-3:
                    v=np.array(struct.unpack_from(f'<{3*w}f',b,y+48)).reshape(w,3)
                    if np.isfinite(v).all() and abs(v).max()<1e6 and abs((v-v[0])@np.array(N)).max()<4:break
        else:break
        o=y+48+12*w
        for i in range(1,w-1):T.append([v[0],v[i],v[i+1]]);S.append(N)
    return np.array(T).reshape(-1,3,3),np.array(S).reshape(-1,3)
class Map:
    def __init__(s,x,y):
        s.m=m=P(C+f'MAPS/{x}_{y}.unr');s.h=None;T=[];own=[];s.bad={};s.names=[]
        for e in m.exp:
            c=m.cls(e)
            if c=='TerrainInfo':
                d,_=m.props(e)
                if 'TerrainMap' not in d:continue
                pkg,*_,nm=m.full(d['TerrainMap']).split('.');t=pk('Textures',pkg.lower())
                if t is None:continue
                for q in t.exp:
                    if q[2].lower()==nm.lower() and t.cls(q)=='Texture':
                        a,o=t.props(q);n=a['USize'];end=q[5]+q[4];tail=10
                        best=end-tail-2*n*n
                        assert 0<best-o<400
                        s.holes=d.get('QuadVisibilityBitmap')
                        s.h=np.frombuffer(t.b,'<u2',n*n,best).reshape(n,n).astype(float);s.n=n;s.L=d['Location'];s.S=d['TerrainScale']
            elif c in('StaticMeshActor','Mover'):
                d,_=m.props(e);r=d.get('StaticMesh')
                if not r or d.get('bHidden') or d.get('bDeleteMe'):continue
                f=m.full(r).lower().split('.')
                try:g=mesh(f[0],f[-1])
                except Exception as x_:s.bad[f[-1]]=repr(x_)[:80];continue
                if g is None or not len(g):s.bad[f[-1]]='none';continue
                g=g-np.array(d.get('PrePivot',(0,0,0)));g=g*np.array(d.get('DrawScale3D',(1,1,1)))*d.get('DrawScale',1.)
                g=g@rot(d.get('Rotation',(0,0,0)))+np.array(d.get('Location',(0,0,0)))
                T.append(g);own+=[len(s.names)]*len(g);s.names.append('.'.join(f))
        s.brush=0
        for e in m.exp:
            if m.cls(e)!='Brush':continue
            d,_=m.props(e);r=d.get('Brush')
            if not r or r<0:continue
            md=m.exp[r-1];pr=[q for q in m.exp if q[1]==r and m.cls(q)=='Polys'] or [m.exp[i] for i in s.linked(m,md)]
            if not pr:s.bad['brush '+md[2]]='no polys';continue
            g,n=polys(m,pr[0]);s.brush+=1
            # One stands on the top of a solid block, and on the bottom of a room cut out of one.
            up=(n@rot(d.get('Rotation',(0,0,0))))[:,2] if len(g) else np.zeros(0)
            g=g[up<-.5 if d.get('CsgOper')==2 else up>.5]
            if not len(g):continue
            g=(g-np.array(d.get('PrePivot',(0,0,0))))@rot(d.get('Rotation',(0,0,0)))+np.array(d.get('Location',(0,0,0)))
            T.append(g);own+=[len(s.names)]*len(g);s.names.append('BRUSH.'+md[2]+'('+str(d.get('CsgOper',0))+')')
        s.T=np.concatenate(T) if T else np.zeros((0,3,3));s.own=np.array(own,int)
        s.lo=s.T.min(1);s.hi=s.T.max(1)
        nr=np.cross(s.T[:,1]-s.T[:,0],s.T[:,2]-s.T[:,0]);s.flat=abs(nr[:,2])>.5*np.maximum(np.linalg.norm(nr,axis=1),1e-9)
    def linked(s,m,md):
        # The model ends with a reference to its polygons.
        k={i+1 for i,q in enumerate(m.exp) if m.cls(q)=='Polys'};end=md[5]+md[4]
        for z in range(end-40,end):
            v,y=m.ci(z)
            if v in k and v>63:return [v-1]
        return []
    def terrain(s,x,y):
        if s.h is None:return None
        n=s.n;u=(x-s.L[0])/s.S[0]+n/2;v=(y-s.L[1])/s.S[1]+n/2;i,j=int(u),int(v)
        if not(0<=i<n and 0<=j<n):return None
        i2,j2=min(i+1,n-1),min(j+1,n-1);a,b=u-i,v-j;h=s.h
        z=(h[j,i]*(1-a)+h[j,i2]*a)*(1-b)+(h[j2,i]*(1-a)+h[j2,i2]*a)*b
        return s.L[2]+(z-32768)*s.S[2]/256
    def near(s,x0,x1,y0,y1):
        # The same map with only the triangles over a rectangle, to ask about many points in it.
        c=object.__new__(Map);c.__dict__.update(s.__dict__)
        k=(s.hi[:,0]>=x0)&(s.lo[:,0]<=x1)&(s.hi[:,1]>=y0)&(s.lo[:,1]<=y1)&s.flat
        c.T,c.lo,c.hi,c.own=s.T[k],s.lo[k],s.hi[k],s.own[k];return c
    def floors(s,x,y):
        k=np.nonzero((s.lo[:,0]<=x)&(s.hi[:,0]>=x)&(s.lo[:,1]<=y)&(s.hi[:,1]>=y))[0];t=s.T[k];o=[]
        if len(k):
            a,b,c=t[:,0],t[:,1],t[:,2];D=(b[:,1]-c[:,1])*(a[:,0]-c[:,0])+(c[:,0]-b[:,0])*(a[:,1]-c[:,1])
            u=((b[:,1]-c[:,1])*(x-c[:,0])+(c[:,0]-b[:,0])*(y-c[:,1]))/D;v=((c[:,1]-a[:,1])*(x-c[:,0])+(a[:,0]-c[:,0])*(y-c[:,1]))/D
            w=1-u-v;ok=(u>=-1e-6)&(v>=-1e-6)&(w>=-1e-6)&(abs(D)>1e-6)
            nrm=np.cross(b-a,c-a);nz=abs(nrm[:,2])/np.maximum(np.linalg.norm(nrm,axis=1),1e-9)
            for q in np.nonzero(ok&(nz>.5))[0]:o.append((round(float(u[q]*a[q,2]+v[q]*b[q,2]+w[q]*c[q,2]),1),s.names[s.own[k[q]]].split('.')[-1]))
        g=s.terrain(x,y)
        if g is not None:o.append((round(g,1),'TERRAIN'))
        o.sort()
        # Where two rooms cut out of the solid overlap, the bottom of the higher one is only air.
        room=lambda q:q[1].endswith('(2)')
        return [q for i,q in enumerate(o) if not(i and room(q) and room(o[i-1]) and q[0]-o[i-1][0]<60)]
SK=('tree','leaf','grass','flower','plant','bush','lamp','flag','cloth','banner','effect','water','rock','stone')
BELOW=27
def inside(a,x,y):
    r=False;v=len(a)-1
    for u in range(len(a)):
        if (a[u][1]>y)!=(a[v][1]>y) and x<(a[v][0]-a[u][0])*(y-a[u][1])/(a[v][1]-a[u][1])+a[u][0]:r=not r
        v=u
    return r
def load():
    o={}
    for r,_,fs in os.walk(H+'spawns'):
        for f in sorted(fs):
            if f=='FakePlayers.xml' or 'custom' in r:continue
            for sp in ET.parse(r+'/'+f).getroot().iter('spawn'):
                ts=[t for t in sp.iter('territory')]
                need=sum(int(n.get('count') or 1) for n in sp.iter('npc') if n.get('x') is None)
                for t in ts:
                    a=[(int(n.get('x')),int(n.get('y'))) for n in t.iter('node')]
                    if len(a)<3:continue
                    k=f"{t.get('minZ')},{t.get('maxZ')},"+','.join(f'{x},{y}' for x,y in a)
                    o[k]=(max(o.get(k,(0,))[0],need),int(t.get('minZ')),int(t.get('maxZ')),a,f)
    return o
def tile(x,y):return (x>>15)+20,(y>>15)+18
def land(m,t):
    """Heights in the coordinates of the world, None for a map laid out in another way."""
    if m.h is None or m.n!=256 or tuple(m.S[:2])!=(128.,128.) or [int(v) for v in m.L[:2]]!=[(t[0]-20)*32768+16384,(t[1]-18)*32768+16384]:return None
    z=np.clip(np.round(m.L[2]+(m.h-32768)*m.S[2]/256),-32767,32767).astype('<i2')
    if m.holes:z[np.unpackbits(np.frombuffer(m.holes[1][-8192:],np.uint8),bitorder='little').reshape(256,256)==0]=-32768
    return bytes(t)+z.tobytes()
def work(j):
    t,l,spots=j;out=[];fixed=[]
    try:m=Map(*t)
    except Exception as e:return t,repr(e)[:80],[],[],None
    rng=random.Random(repr(t))
    for k,(need,lo,hi,a,f) in l:
        area=abs(sum(a[i-1][0]*a[i][1]-a[i][0]*a[i-1][1] for i in range(len(a))))/2;want=int(min(max(need*2,12,area/120000),150));pts=[];xs=[p[0] for p in a];ys=[p[1] for p in a];tries=0;near=m.near(min(xs),max(xs),min(ys),max(ys))
        while len(pts)<want and tries<want*6:
            tries+=1;x=rng.randint(min(xs),max(xs));y=rng.randint(min(ys),max(ys))
            if not inside(a,x,y) or tile(x,y)!=t:continue
            fl=[q for q in near.floors(x,y) if not any(w in q[1].lower() for w in SK)]
            zs=[float(q[0]) for q in fl if q[0]>-16000];ok=[z for z in zs if lo-BELOW-20<=z<=hi]
            # A floor needs room above it: of several close together the top one is walked on.
            ok=[z for z in ok if not any(z+2<w<z+60 for w in zs)]
            if ok:pts.append((x,y,ok))
        # Where there are several floors, the one level with the rest of the area; otherwise the highest.
        level=np.median([q[2][0] for q in pts if len(q[2])==1] or [1e9])
        pts=[(x,y,round(min(ok,key=lambda z:abs(z-level)))) for x,y,ok in pts]
        out.append((k,need,want,pts,lo,hi,f))
    for x,y,z,body in spots:
        # The floor nearest to where the feet should be. Being deep under one is less likely than being high above one.
        near=[(2*(q[0]-z+body) if q[0]>z-body else z-body-q[0],q) for q in m.floors(x,y) if z-body-400<q[0]<z+200]
        if not near:continue
        q=min(near,key=lambda n:n[0])[1]
        # Not where it may stand on a rock or the like, whose shape says little about where one can stand.
        if abs(z-q[0]-body)>3 and not any(w in q[1].lower() for w in SK):fixed.append((x,y,z,round(float(q[0]))))
    return t,len(m.bad),out,fixed,land(m,t)
def spots():
    o=set();size={}
    for f in sorted(Path(H+'npcs').rglob('*.xml')):
        for n in ET.parse(f).getroot().iter('npc'):
            h=n.find('collision/height')
            if n.get('level'):size[n.get('id')]=float(h.get('normal') or 20) if h is not None else 20.
    for r,_,fs in os.walk(H+'spawns'):
        for f in fs:
            if f=='FakePlayers.xml' or 'custom' in r:continue
            for n in ET.parse(r+'/'+f).getroot().iter('npc'):
                if n.get('x'):o.add((*(int(n.get(k)) for k in 'xyz'),size.get(n.get('id'),20.)))
    return sorted(o)
if __name__=='__main__':
    g=collections.defaultdict(list);p=collections.defaultdict(list)
    for k,v in load().items():g[tile(*[sum(q[i] for q in v[3])//len(v[3]) for i in(0,1)])].append((k,v))
    for q in spots():p[tile(*q[:2])].append(q)
    maps={tuple(map(int,f[:-4].split('_'))) for f in os.listdir(C+'MAPS') if len(f)==9 and f[:2].isdigit() and f[3:5].isdigit()}
    with ProcessPoolExecutor(min(8,os.cpu_count() or 1)) as pool:
        r=list(pool.map(work,[(t,g[t],p[t]) for t in sorted({*g,*p,*maps},key=lambda t:-len(g[t]))]))
    rows=[];n=0
    for t,bad,out,fixed,_ in r:
        if isinstance(bad,str):print('no map',t,bad)
        for k,need,want,pts,*_ in out:
            if pts:rows.append('area\t'+k+'\t'+' '.join('%d,%d,%d'%q for q in sorted(set(pts))));n+=len(pts)
        rows+=sorted({'spot\t%d,%d,%d\t%d'%q for q in fixed})
    (DATA/'ground.tsv').write_text('\n'.join(sorted(rows))+'\n',encoding='utf-8',newline='\n')
    known=[q[4] for q in sorted(r,key=lambda q:q[0]) if q[4]]
    (DATA/'terrain.gz').write_bytes(gzip.compress(b''.join(known),9,mtime=0));print(len(known),'maps of land')
    print(sum(x.startswith('area') for x in rows),'areas,',n,'points,',sum(x.startswith('spot') for x in rows),'spots')
