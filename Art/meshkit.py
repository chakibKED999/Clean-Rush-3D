"""Blender modelling utilities. Game coordinates use Y up and +Z forward."""
import bpy, math, random, gzip, struct, os
from math import sin,cos,pi,sqrt
from mathutils import Vector, Matrix
from functools import lru_cache
from pathlib import Path
ROOT=Path(__file__).resolve().parents[1]
RES=ROOT/'Assets'/'CleanRush'/'Resources'
RES.mkdir(parents=True,exist_ok=True)
tau=pi*2
V=Vector
Y=V((0,1,0))
X=V((1,0,0))
Z=V((0,0,1))
def rgb(h):return tuple(int(h[i:i+2],16) for i in (0,2,4))
def tint(c,m):return ''.join('%02x'%min(255,round(a*m)) for a in rgb(c))
def lerp(a,b,t):return V(a)*(1-t)+V(b)*t
def rot(a,axis='Y'):return Matrix.Rotation(a,3,axis)
def xyz(p):return (p[0],p[2],p[1])
def reset():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.context.preferences.filepaths.save_version=0
    mat.cache_clear()
    world=bpy.data.worlds.new("Sky")
    world.color=(0.26,.65,.87)
    bpy.context.scene.world=world
    bpy.context.scene.view_settings.view_transform='Standard'
def group(name):
    c=bpy.data.collections.new(name)
    bpy.context.scene.collection.children.link(c)
    return c
@lru_cache(None)
def mat(c):
    m=bpy.data.materials.new('#'+c)
    m.diffuse_color=tuple((x/255)**2.2 for x in rgb(c))+(1,)
    m.roughness=.82
    return m
class Mesh:
    def __init__(self):
        self.v=[];self.f=[];self.c=[]
    def face(self,v,c):
        i=len(self.v);self.v.extend(v);self.f.append(tuple(range(i,i+len(v))));self.c.append(c)
    def join(self,b,pos=(0,0,0),scale=1,rotation=None):
        n=len(self.v);r=rotation if rotation is not None else Matrix.Identity(3)
        p=V(pos);s=V((scale,)*3 if type(scale) in (float,int) else scale)
        self.v.extend(p+r@(V(x)*s) for x in b.v)
        self.f.extend(tuple(n+i for i in f) for f in b.f);self.c.extend(b.c)
    def rings(self,rings,c,caps=True):
        n=len(rings[0])
        if caps:self.face(list(reversed(rings[0])),c)
        for a,b in zip(rings,rings[1:]):
            for i in range(n):
                j=(i+1)%n
                p=[a[i],a[j],b[j],b[i]]
                if (V(p[0])-V(p[1])).length<1e-6:p.pop(0)
                if (V(p[-2])-V(p[-1])).length<1e-6:p.pop()
                self.face(p,c)
        if caps:self.face(rings[-1],c)
    def box(self,p,size,c,r=None,bevel=0):
        a,h,b=V(size)*.5;v=V(p);r=r if r is not None else Matrix.Identity(3)
        e=min(bevel,a*.8,b*.8,h*.8)
        levels=[(-h,0),(h,0)] if not e else [(-h,e*.6),(-h+e,0),(h-e,0),(h,e*.6)]
        rings=[]
        for y,d in levels:
            i=a-d;j=b-d;l=e-d
            xz=[(-i,-j),(-i,j),(i,j),(i,-j)] if not e else [(-i,-j+l),(-i,j-l),(-i+l,j),(i-l,j),(i,j-l),(i,-j+l),(i-l,-j),(-i+l,-j)]
            rings.append([v+r@V((x,y,z)) for x,z in xz])
        self.rings(rings,c)
    def tube(self,a,b,rad,c,n=10,top=None):
        a,b=V(a),V(b);d=(b-a).normalized()
        u=d.cross(X if abs(d.x)<.8 else Z).normalized();w=d.cross(u)
        ring=[u*cos(tau*i/n)+w*sin(tau*i/n) for i in range(n)]
        self.rings([[p+t*r for t in ring] for p,r in [(a,rad),(b,rad if top is None else top)]],c)
    def ball(self,p,s,c,n=10,k=6,r=None):
        s=V((s,)*3 if type(s) in (float,int) else s)
        p=V(p);r=r if r is not None else Matrix.Identity(3)
        rings=[]
        for j in range(k+1):
            el=pi*(j/k-.5)
            rings.append([p+r@(s*V((cos(el)*cos(i*tau/n),sin(el),-cos(el)*sin(i*tau/n)))) for i in range(n)])
        self.rings(rings,c,False)
    def torus(self,p,major,minor,c,n=18,k=6,r=None):
        p=V(p);r=r if r is not None else Matrix.Identity(3)
        rings=[]
        for i in range(n+1):
            u=V((cos(tau*i/n),0,-sin(tau*i/n)))
            rings.append([p+r@(u*(major+minor*cos(tau*j/k))+Y*minor*sin(tau*j/k)) for j in range(k)])
        self.rings(rings,c,False)
    def disc(self,x,z,y,a,b,c,n=12,jitter=0):
        p=[]
        for i in range(n):
            t=tau*i/n;m=1+random.uniform(-jitter,jitter)
            p.append((x+a*m*cos(t),y,z-b*m*sin(t)))
        self.face(p,c)
    def object(self,name,col,p=(0,0,0),model=None):
        mesh=bpy.data.meshes.new(name)
        mesh.from_pydata([xyz(x) for x in self.v],[],[tuple(reversed(f)) for f in self.f])
        keys=list(dict.fromkeys(self.c))
        for c in keys:mesh.materials.append(mat(c))
        ids={c:i for i,c in enumerate(keys)}
        mesh.polygons.foreach_set("material_index",[ids[c] for c in self.c]);mesh.update()
        obj=bpy.data.objects.new(name,mesh);col.objects.link(obj);obj.location=xyz(p)
        if model:obj["rush_model"]=model
        return obj
def marker(col,kind,x,z,r=0,h=0):
    obj=bpy.data.objects.new(kind,None);col.objects.link(obj)
    obj.empty_display_type='CIRCLE' if r else 'PLAIN_AXES'
    obj.empty_display_size=r or .42;obj.location=(x,z,h)
    obj['rush_marker']=kind
    return obj
def save(filename,dist,location):
    for screen in bpy.data.screens:
        for area in screen.areas:
            if area.type=='VIEW_3D':
                s=area.spaces.active;s.shading.color_type='MATERIAL'
                s.shading.show_cavity=True;s.overlay.show_floor=False
                s.region_3d.view_distance=dist;s.region_3d.view_location=location
                s.region_3d.view_rotation=rot(math.radians(62),'X').to_quaternion()
                s.region_3d.view_perspective='ORTHO'
    bpy.ops.wm.save_as_mainfile(filepath=str(ROOT/'Art'/filename),compress=True)
def export(path=None):
    """Rebuild a vertex-colour mesh pack and game markers from the active .blend."""
    objects=bpy.context.scene.objects
    groups={};points=[]
    deps=bpy.context.evaluated_depsgraph_get()
    for obj in objects:
        if obj.hide_render:continue
        if obj.get("rush_marker"):
            x,z,y=obj.matrix_world.translation
            points.append((obj["rush_marker"],x,z,obj.empty_display_size*obj.scale.x,y))
        if obj.type!='MESH':continue
        key=obj.get("rush_model","world")
        groups.setdefault(key,[]).append(obj)
    if path is None:path=bpy.context.scene['rush_pack']
    with gzip.open(RES/(path+'.bytes'),'wb',compresslevel=6) as f:
        def w(data,*args):f.write(struct.pack('<'+data,*args))
        def string(s):
            b=s.encode('ascii');w('B',len(b));f.write(b)
        f.write(b'CR03')
        w('i',len(points))
        for name,x,z,r,y in points:
            string(name);w('4f',x,z,r,y)
        w('i',len(groups))
        for name,obs in groups.items():
            string(name);data=bytearray()
            for source in obs:
                obj=source.evaluated_get(deps);m=obj.to_mesh()
                transform=obj.matrix_world.copy()
                # Character sheets are arranged for editing. Their origins are pivots.
                if source.get('rush_model'):transform.translation=(0,0,0)
                m.transform(transform);m.calc_loop_triangles()
                colors=[tuple(round(255*max(0,min(x,1))**(1/2.2)) for x in a.diffuse_color[:3]) if a else (200,200,200) for a in m.materials] or [(200,200,200)]
                verts=[xyz(v.co) for v in m.vertices]
                for tri in m.loop_triangles:
                    if tri.area<.00000005:continue
                    nx,ny,nz=xyz(tri.normal)
                    sun=max(0,ny*.80-nx*.5-nz*.33)
                    sky=max(-.8,ny)
                    lum=.806+.085*sky+.184*sun
                    c=colors[tri.material_index]
                    tone=(lum-.04*(1-sun),lum,lum+.085*(1-sun))
                    color=bytes([min(255,int(.5+a*t)) for a,t in zip(c,tone)]+[255])
                    for i in tri.vertices:data.extend(struct.pack('<3f',*verts[i])+color)
                obj.to_mesh_clear()
            w('i',len(data)//16);f.write(data)
    print("EXPORTED",path,len(groups),"meshes",len(points),"markers")
def finish(name,dist=24,center=(0,0,0)):
    bpy.context.scene["rush_pack"]=name
    save(name+'.blend',dist,center);export(name)

