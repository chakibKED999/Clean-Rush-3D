"""Six editable dioramas and their playable layouts. Angles in radians."""
from meshkit import *
from random import uniform as U,choice as pick
white='fff9e1';navy='244161';wood='a06041';light='efad5b'
red='ff5048';leaf='69be38';lime='b9e54d';sea='20bfd1';gold='ffcf41'
grounds=['ffda8a','a3d64c','64c653','9edd58','9cde70','c7d2d8']
shade=['dea669','65ae44','389a4a','67b951','6abd63','96a9bc']
def place(m,name,x,z,col=None,y=0,a=0,s=1):
    ob=m.object(name,col or decor,(x,y,z))
    ob.rotation_euler[2]=-a;ob.scale=(s,s,s)
    return ob
def part(kind,x,z,r=0,h=0):return marker(game,kind,x,z,r,h)
def patch(x,z,w,l,c,height=.008,j=.18):
    base.disc(x,z,height,w,l,c,11,j)
def shadow(x,z,r):
    patch(x+r*.41,z+r*.39,r*1.16,r*.88,shade[level],.016,.105)
def block(x,z,r,cast=True):
    part("block",x,z,r)
    if cast:shadow(x,z,r+.17)
def rock(x,z,s,c=None,solid=True,y=0):
    m=Mesh();c=c or pick(['91a1ab','7f909a','798797','9da9a1'])
    m.ball((0,s*.34,0),(s,s*U(.65,1.04),s*.847),c,7,4,rot(U(-.39,.39),'Z'))
    if level in (1,2,3,4) and y>=0:m.ball((0,s*.919,0),(s*.77,s*.245,s*.765),'71b043',7,4)
    place(m,'Boulder',x,z,y=y,a=U(-1,1))
    if solid:block(x,z,s*.88)
def palm(x,z,s=1,solid=True,y=0):
    m=Mesh();v=V((0,0,0))
    for i in range(8):
        p=V((.55*sin(i*.32),.49*(i+1),0))
        m.tube(v,p,.266-i*.011,'b8753f' if i%2==0 else 'cb8946',8,.214-i*.011)
        v=p
    for j in range(10):
        a=j*tau/10;u=V((sin(a),0,cos(a)));b=u.cross(Y)
        c=pick(['a4dc35','54c342','2ab666','75d134','40c94a'])
        def t(f):return v+u*f*2.84+Y*(sin(f*2.77)*(.72+j%2*.53)-f*f*.93)
        for i in range(5):
            f=i/5;g=f+.2
            for d in [1,-1]:
                def edge(k,offset):
                    w=sin(pi*k)**.7
                    return t(k)+(b*d*.59-Y*.246)*w+u*offset*w
                m.face([t(f),t(g),edge(g,-.12),edge(f,.08)],tint(c,1 if d>0 else .86))
    for j in range(3):m.ball(v+V((.21*cos(j*2),-.21,.25*sin(j*2))),.21,'7e4331',8,5)
    place(m,'Coconut palm',x,z,y=y,a=U(0,tau),s=s)
    if solid:
        part('canopy',x,z,2.4*s,3.22*s)
        block(x,z,.36*s,False);shadow(x+s,z+s,1.46*s)
        for i in range(6):
            a=i*tau/6;patch(x+s*(1.6+1.276*cos(a)),z+s*(1.6+.943*sin(a)),.57*s,.43*s,shade[level],.017,.22)
def tree(x,z,s=1,solid=True,y=0):
    m=Mesh()
    m.tube((0,0,0),(0,4.38,0),.421,'905334',8,.194)
    pine=level in [1,4] and random.random()<.7
    clearance=max(2.56/s,1.84)
    if pine:
        c=pick([['197f62','249a55','5ac145'],['328b48','5eba38','9bda34'],['218175','22a478','55cc78']])
        for i in range(3):
            m.tube((0,clearance+i*1.17,0),(0,clearance+3.63+i*1.124,0),2.047-i*.36,c[i],9,.05)
    else:
        col=pick(['3bbc51','66c83a','98cf35','ff9940' if level==1 else '26ac67','89d546'])
        for j in range(4):
            a=j*tau/3;v=V((1.197*sin(a),clearance+1.643+j*.41,1.197*cos(a))) if j<3 else V((0,clearance+3.25,0))
            m.tube((0,1.643,0),v,.212,wood,7,.1)
            m.ball(v,(1.786,1.682,1.871),tint(col,.938+j*.04),8,5)
            if level==2:
                for k in range(2):
                    u=v+V((U(-1,1),-.6,U(-1,1)));m.tube(u,u-Y*U(1,2.9),.064,'438c46',6)
    place(m,'Tree',x,z,a=U(-.8,.8),s=s,y=y)
    if solid:
        block(x,z,s*.465,False);shadow(x+s*.5,z+s*.75,s*2.09)
        part('canopy',x,z,s*(2.04 if pine else 2.73),clearance*s)
def plant(x,z,s=1,bloom=False,y=0):
    m=Mesh()
    for i in range(5):
        a=i*tau/5
        d=V((sin(a),0,cos(a)));u=d.cross(Y)
        v=d*.305+Y*.398
        t=d*U(.398,.827)+Y*U(.293,.859)
        c=pick(['46973a','73b92d','b2db29','52bc47','9adf51'])
        m.face([(0,0,0),v+u*.137,t,v-u*.137],c)
        m.face([(0,0,0),v-u*.137,t,v+u*.137],c)
    if bloom:
        c=pick([red,'ff91ad',white,gold,'f16afb'])
        m.tube((0,0,0),(0,.724,0),.038,'49973a',5)
        for i in range(5):
            a=i*tau/5
            m.ball((.151*cos(a),.742+.059*sin(a),.148*sin(a)),(.128,.087,.122),c,6,3)
        m.ball((0,.774,0),.109,gold,6,3)
    place(m,'Bloom' if bloom else 'Grass',x,z,y=y,s=s,a=U(0,6))
def parasol(x,z,s=1):
    m=Mesh()
    m.tube((0,0,0),(0,2.537,0),.051,'fff7dd')
    color=pick(['f44448','00b5bc','ff7445'])
    for i in range(12):
        a=i*tau/12;b=(i+1)*tau/12
        c=color if i%2 else white
        u=V((sin(a),0,cos(a)));v=V((sin(b),0,cos(b)))
        m.face([(0,2.54,0),u+Y*2.307,v+Y*2.307],c)
        m.face([u+Y*2.307,u*1.631+Y*1.977,v*1.631+Y*1.977,v+Y*2.307],c)
        m.face([u*1.631+Y*1.977,(v+u)*.827+Y*1.704,v*1.631+Y*1.977],c)
    m.ball((0,2.556,0),.097,gold)
    place(m,'Parasol',x,z,s=s)
    part('canopy',x,z,1.64*s,1.9*s)
    block(x,z,.212,False);shadow(x+.23,z+.186,1.49)
    base.box((x-.916,.024,z-.462),(.975,.018,2.005),color)
    for d in [-1,1]:base.box((x-.916,.036,z-.462+.83*d),(.975,.01,.129),white)
def lighthouse(x,z):
    m=Mesh();m.ball((0,-.853,0),(7.4,1.917,5.737),'8596a3',11,5)
    m.ball((0,.37,0),(5.4,1.26,4.28),'80c433',10,5)
    for i in range(5):
        y=1+i*1.608
        m.tube((0,y,0),(0,y+1.609,0),2.07-i*.143,white if i%2==0 else red,16,2.07-(i+1)*.143)
        m.box((0,y+.62,-(2.007-i*.143)),(.49,.739,.147),navy,bevel=.058)
    m.tube((0,9.021,0),(0,9.539,0),1.76,navy,16)
    m.tube((0,9.5,0),(0,11.34,0),1.14,'ffcf4d',14)
    for i in range(10):
        a=i*tau/10;d=V((sin(a),0,cos(a)))
        m.tube(d*1.148+Y*9.48,d*1.148+Y*11.34,.062,navy,7)
    m.tube((0,11.33,0),(0,12.938,0),1.73,red,16,.066)
    m.tube((0,12.68,0),(0,14.77,0),.053,navy,7)
    m.face([(0,14.73,0),(2.59,14.29,0),(0,13.76,0)],red)
    place(m,'Beacon • lighthouse',x,z,back)
def hut(x,z):
    m=Mesh()
    for dx in [-1.57,1.57]:
        for dz in [-1,1]:m.tube((dx,0,dz),(dx,2,dz),.137,wood)
    m.box((0,1.48,0),(3.969,.32,3.168),wood)
    m.box((0,2.589,0),(3.604,2.16,2.916),'39c2c6')
    for i in range(6):m.box((0,1.89+i*.32,-1.478),(3.597,.047,.043),'77efe2')
    m.box((0,2.839,-1.528),(2.71,1.104,.204),white)
    m.box((0,2.839,-1.649),(2.43,.933,.046),navy)
    m.box((0,3.806,0),(4.407,.348,3.795),red)
    for i in range(10):
        m.box((-1.948+.433*i,3.558,-1.828),(.431,.503,.668),red if i%2 else white,rot(-.23,'X'))
    m.torus((1.397,1.921,-1.765),.411,.095,red,r=rot(pi*.5,'X'))
    for s in [-1,1]:m.box((1.397+s*.411,1.921,-1.765),(.184,.199,.191),white)
    place(m,'Lifeguard hut',x,z,a=.185)
    block(x,z,2.24)
def mushrooms(x,z):
    m=Mesh()
    for i in range(3):
        b=V((i*.479,0,.363*(i%2)));h=[.576,1.37,.751][i];d=b+Y*h
        m.tube(b,d,.155,white,8,.121)
        m.ball(d,(.507,.362,.487),red)
        for j in range(5):m.ball(d+V((.325*cos(j*1.256),.252,.325*sin(j*1.256))),.076,white,6,4)
    place(m,'Toadstools',x-.5,z);block(x,z,.727)
def arch(x,z):
    m=Mesh()
    for s in [-1,1]:
        for i in range(4):
            m.box((s*2.5,.547+i*1.077,0),(1.374,1.106,1.526),'b1af7c' if i%2 else '999f6b',bevel=.093)
        m.box((s*2.5,4.466,0),(1.94,.5,1.87),'718b49',bevel=.08)
        block(x+2.5*s,z,.93)
    part('canopy',x,z,1.28,4.55)
    m.box((0,5.142,0),(7.979,1.01,1.91),'b5b883',bevel=.153)
    m.box((0,5.714,0),(8.169,.298,2.047),'62b537',bevel=.097)
    for i in range(13):
        x1=U(-3.727,3.727)
        m.tube((x1,5.829,-1.056),(x1,U(2.986,5.418),-1.056),.058,'278a40',6)
    for d in [-1,1]:
        m.box((0,5.098,d*1.075),(1.164,1.163,.283),gold,rot(pi/4,'Z'),.064)
        m.box((0,5.098,d*1.232),(.59,.59,.065),teal,rot(pi/4,'Z'),.029)
    place(m,'Sun gate',x,z)
teal='11a899'

def bridge(z):
    m=Mesh()
    for j in range(13):
        m.box(((j-6)*.494,.01,0),(.489,.088,4.535),light if j%2 else 'd98442',bevel=.028)
    for d in [-1,1]:
        for j in [-1,0,1]:
            m.tube((j*2.889,-.41,d*2.231),(j*2.889,1.016,d*2.231),.124,wood,8)
            m.tube((j*2.889,.931,d*2.231),(j*2.889,1.054,d*2.231),.138,white,8)
        m.box((0,.71,d*2.231),(6.013,.127,.146),light)
    place(m,'Cedar bridge',0,z)
def cascade(x,z,w,h):
    m=Mesh()
    m.box((0,h*.47,1.899),(w+1.632,h*1.046,3.889),'627990',bevel=.18)
    for i in range(12):
        x1=(i/12-.46)*w;c=pick(['6eeafd','38d6f8','9ef8ff','5bdafa'])
        m.tube((x1,h,-.12),(x1,h+.077,-1),w*.062,c,7)
        m.box((x1,h*.486,-.956),(w*.089,h*.995,.521),c,rot(.036,'X'))
        m.ball((x1,h,-.989),(w*.067,.261,.347),c,8,5)
        m.ball((x1,.025,-1.182),(.827,U(.406,.799),.803),'dbffff',8,5)
    place(m,'Cascade',x,z,back)
    part('mist',x,z-1.626,w,h)
def building(x,z,w,h,a=0):
    m=Mesh();c=pick(['ff8153','2bbeb8','f0b635','8892d8','e86d80','3c91d2','6f72b9'])
    m.box((0,h*.5,0),(w,h,5.858),c,bevel=.184)
    m.box((0,h,0),(w+.315,.62,6.114),white)
    m.box((0,h+.531,.74),(w*.619,1.128,3.136),tint(c,.84))
    for j in range(1,int((h-1)/2.763)):
        for i in range(4):
            v=(i-1.5)*w*.239
            m.box((v,j*2.74+1.31,-2.968),(w*.16,1.768,.181),white)
            m.box((v,j*2.74+1.31,-3.087),(w*.127,1.533,.067),pick(['295175','346a8b','9debeb','ffeb7f']))
    m.box((0,1.327,-2.964),(w*.817,2.789,.158),navy)
    for i in range(9):
        m.box(((i-4)*w/9,3.023,-3.424),(w/9,.359,1.239),white if i%2 else red,rot(-.153,'X'))
    place(m,'Shop & flats',x,z,back,a=a)
def car(x,z,a):
    m=Mesh()
    m.box((0,.621,0),(1.824,.783,3.846),gold,bevel=.15)
    m.box((0,1.172,-.122),(1.573,.773,2.163),navy,bevel=.215)
    m.box((0,1.571,-.124),(1.59,.114,1.975),gold,bevel=.049)
    m.box((0,1.69,-.124),(.647,.223,.325),white,bevel=.044)
    for i in [-1,1]:
        for j in [-1,1]:
            m.tube((i*.818,.369,1.239*j),(i*.998,.369,1.239*j),.361,'273346',12)
            m.tube((i*.997,.369,1.239*j),(i*1.01,.369,1.239*j),.182,'9badb7',10)
            m.box((.574*i,.749,1.917*j),(.351,.239,.059),white if j==1 else red,bevel=.015)
    place(m,'Taxi',x,z,a=a)
    for i in [-1,1]:block(x+i*.906*sin(a),z+i*.906*cos(a),1.033)
def lamp(x,z):
    m=Mesh()
    m.tube((0,0,0),(0,4.36,0),.133,navy,8,.076)
    m.tube((0,3.939,0),(0,4.43,0),.273,white,8,.386)
    m.tube((0,4.444,0),(0,4.871,0),.459,navy,8,.035)
    place(m,'Street light',x,z);block(x,z,.17)
def beach():
    # The tide line follows all four edges of the explorable sand.
    for j in [-1,1]:
        for a in range(-17,18):
            base.ball((a,-.16,j*17.028),(.944,.125,U(.383,.879)),'f2ffff',7,3)
            base.ball((17.028*j,-.16,a),(U(.37,.836),.125,.936),'e8ffff',7,3)
    lighthouse(16.5,37)
    for x,z,s in [(-12,13,1.26),(-9.6,11,.87),(-14,6,1.16),(-9,-7,1.113),(14,1,.978),(13,14,1.453),(11,-12,1.129),(-13,-15,1.325),(14,-8,.867),(7,11,.803)]:palm(x,z,s)
    for x,z in [(-5,5),(11,-4),(-13,-3),(9,6)]:parasol(x,z,1.098)
    hut(-9,-.41)
    for x,z,s in [(-14,-9,1.63),(-5,-5,1.038),(6,-8,1.562),(9,12,1.298),(-14,12,.819),(14,3,1.376)]:rock(x,z,s)
    for i in range(15):
        a=U(0,tau);d=U(40,63)
        x,z=sin(a)*d,cos(a)*d
        if z>0 and abs(x-9)<13:continue
        rock(x,z,U(3.4,6.7),pick(['57b6a4','55a895','66c499']),False,-1.66)
        palm(x,z,U(1,1.538),False,2.4)
    for x,z in [(-7,26),(22,-6),(-31,5),(34,26)]:
        m=Mesh();m.tube((0,-.25,0),(0,.42,0),1.093,red,9,1.522)
        m.tube((0,.22,0),(0,4.82,0),.052,wood)
        m.face([(.06,.939,0),(.06,4.759,0),(2.345,1.256,0)],white)
        m.face([(-.06,.92,0),(-.06,4.279,0),(-2.07,1.067,0)],gold)
        place(m,'Little sailboat',x,z,back)
def nature():
    for i in range(47):
        d=U(25,46);a=i*tau/47;x,z=sin(a)*d,cos(a)*d
        m=Mesh()
        m.ball((0,0,0),(U(6,11),U(4,14),U(6,10)),pick(['65ae91','459a85','4c998f','75b383']),8,5)
        place(m,'Hills',x,z,back,y=-1)
    for i in range(48):
        x,z=U(-25,25),U(-25,25)
        if abs(x)<18 and abs(z)<18:continue
        if level==3 and abs(x)<4.3 or level==4 and z>15:continue
        tree(x,z,U(1,2.122),False)
    for x,z,s in [(-15,14,1.38),(-13,5,1.03),(-14,-9,1.391),(14,-7,1.229),(15,13,1.435),(12,3,1.201),(-7,15,.895),(7,-15,.978)]:
        tree(x,z,s)
    if level in (1,2):
        for x,z in [(-6,-7),(7,-6),(-9,2),(8,9),(1,13)]:
            if level==2:palm(x,z,1.49)
            else:tree(x,z,1.26)
        for x,z in [(-11,10),(12,-13),(-11,-13),(4,6)]:
            if level==1:mushrooms(x,z)
            else:rock(x,z,1.379)
        if level==2:
            arch(0,3);arch(-6,12)
            for x,z in [(14,8),(-12,-5),(10,0)]:mushrooms(x,z)
        else:
            for x,z in [(-3,6),(5,1),(-11,-5),(11,10)]:rock(x,z,1.277)
    elif level==3:
        for z in [-8,8]:bridge(z)
        for x,z in [(-7,-3),(-10,10),(10,-11),(7,3)]:rock(x,z,1.274)
        for x,z in [(6,10),(-10,-12),(10,-2),(-7,3)]:tree(x,z,1.142)
    else:
        for x,z,h in [(-16,18,9),(-10,19,14),(-3,21,19),(5,21,16),(14,19,11)]:
            rock(x,z+5.5,5.11,'718398',False,-.5)
            cascade(x,z,5.716,h)
        for x,z,s in [(-8,6,2.16),(8,6,2.09),(-9,-6,1.559),(12,-13,1.862),(-4,-1,1.062),(6,-4,1.449)]:
            rock(x,z,s)
        for x,z in [(-10,1),(11,10),(-12,-13)]:mushrooms(x,z)
def city():
    for j in range(4):
        a=j*pi*.5
        for i in range(6):
            v=rot(a)@V(((i-2.5)*7.85,0,21.7))
            building(v.x,v.z,7.79,U(8.536,23.369),a)
    for i in range(2):
        r=rot(i*pi/2)
        base.box((0,.004,0),(7.564,.015,35.85),'637388',r)
        for d in [-1,1]:
            base.box(r@V((3.712*d,.018,0)),(.108,.018,35.89),white,r)
            for j in range(6):
                base.box(r@V((0,.024,d*(6+2*j))),(.157,.014,1.123),gold,r)
                base.box(r@V(((j-2.5)*1.13,.031,d*4.64)),(.691,.012,1.428),white,r)
    for x in [-1,1]:
        for z in [-1,1]:
            base.box((x*11,.006,z*11),(7.374,.017,7.321),'8acf53',bevel=.005)
            lamp(5.883*x,5.934*z)
            tree(11*x,11*z,.97)
            plant(12*x,11*z,1.6,True)
    for x,z,a in [(-2,10,0),(2,-7,pi),(11,2,pi/2),(-9,-2,-pi/2)]:car(x,z,a)
    for x,z in [(-15,6),(7,15),(-15,-6),(14,-6)]:lamp(x,z)

def boundary():
    # The play limit has a physical cue in every direction, except along the tide line.
    if level==0:return
    m=Mesh();a=16.759
    for j in range(4):
        r=rot(pi*j*.5)
        for i in range(12):
            p=r@V((-a+2*a*i/12,0,a));q=r@V((-a+2*a*(i+1)/12,0,a))
            if level in (3,4) and j%2==0 and abs((p.x+q.x)/2)<(3 if level==3 else 6.12):continue
            c=wood if level!=5 else navy
            m.tube(p,p+Y*.998,.1,c,7)
            m.tube(p+Y*.953,p+Y*1.073,.119,light if level!=5 else gold,7)
            for y in [.379,.809]:m.tube(p+Y*y,q+Y*y,.054,c,7)
            if i%4==0:
                for k in range(3):
                    d=lerp(p,q,.25+k*.25)+Y*.839
                    m.face([d-(q-p)*.094,d+(q-p)*.094,d-Y*.356],(red,gold,teal)[k])
    place(m,'Trail rail',0,0,back)
def make(i):
    global game,decor,back,base,level
    reset();level=i;random.seed(332+i)
    game=group('03  |  Gameplay markers')
    decor=group('01  |  Walkable area')
    back=group('02  |  Horizon')
    base=Mesh()
    if i==3:
        for d in [-1,1]:
            base.box((d*13.937,-.401,0),(22.08,.802,48),grounds[i])
    else:
        sz=[34,48,48,48,48,38][i]
        base.box((0,-.365,0),(sz,.73,sz),grounds[i])
    base.box((0,-.413,0),(250,.344,250),sea if i==0 else '1eacdf')
    if i==4:
        base.box((0,.004,12),(12,.014,14.004),'32cbdc')
        for j in range(24):
            x=U(-5.613,5.613);z=U(5.225,17)
            patch(x,z,.721,.128,'68e5e1',.014,.119)
    if i==0:beach()
    elif i<5:nature()
    else:city()
    if i!=5:
        for j in range(399):
            x=U(-16.84,16.84);z=U(-16.84,16.84)
            if i==3 and abs(x)<3.33 or i==4 and z>4.6 and abs(x)<6.35:continue
            c=grounds[i]
            if j<70:
                patch(x,z,U(.364,1.641),U(.279,.939),tint(c,pick([.959,1.055,.927])),U(.003,.006))
            else:
                patch(x,z,U(.061,.237),U(.054,.142),tint(c,pick([.827,1.132,.894])),.0095)
            if (i and j%5==0 or i==0 and j%6==0 and abs(x)>8) and not (abs(x)<.74 and z<-5):
                plant(x,z,U(.368,1.038),i>0 and j%4==0)
    for j in range(380 if i==0 else 80):
        x,z=U(-50,50),U(-50,50)
        if i==3:x=U(-2.847,2.847);z=U(-19,19)
        patch(x,z,U(.49,2.376),U(.053,.307),pick(['4eddde','29c8cd','81ece7','c6f9ee']),U(-.227,-.201))
    boundary()
    # Distinct hand-set routes. Markers sit in open patches within the perimeter.
    spots=[
    [(0,-7.7),(-6,-11),(11,-9),(-3,-1.7),(5,1.4),(-13,3.2),(-6,12),(2,8.4),(13,9.3)],
    [(0,-8.1),(-11,-7),(8,-11),(13,-3),(-4,0),(0,5.3),(11,6.7),(-9,7),(-14,10),(-3,13),(6,13)],
    [(0,-8),(-8,-11),(6,-12),(14,-4),(-12,-2),(2,-2),(8.5,3),(-5,6),(-12,12),(1,10),(12,10),(6,14),(-5,14.7)],
    [(-8,-8),(-13,-13),(-5,-1),(-14,.1),(-10,6),(-4,12),(-12,14),(0,8),(5,5),(10,9),(14,.5),(6,-5),(12,-12),(0,-8)],
    [(0,-8),(-6,-11),(-13,-5),(-6,3),(1,.1),(10,-9),(14,-1),(6,1),(-14,10),(-4,10),(1,13),(4,6),(9,14),(-10,13),(14,6)],
    [(0,-8),(-7,-12),(-14,-14),(-10,-6),(7,-9),(14,-12),(12,-4),(7,1),(-3,0),(-14,1),(-8,7),(-14,13),(2,12),(8,8),(14,14),(0,5)]
    ][i]
    traps=[
    [(-3.6,-6.4),(7.6,-2.4),(-7.6,7.3),(4.7,10.8)],
    [(-5,-3),(5,-7),(9,3),(-6,9),(3,10)],
    [(-3,-6),(10,-8),(-6,1),(4,4),(11,6),(-1,13)],
    [(-10,-3),(-6,7),(-9,12),(7,-10),(11,2),(9,6)],
    [(-6,-6),(-12,3),(3,-5),(10,2),(-7,10),(2,8),(14,11)],
    [(-5,-9),(5,-12),(9,-4),(-6,1),(-10,11),(2,7),(12,6),(6,12)]
    ][i]
    enemies=[
    [(-4,-3.7),(9,4),(-9,10)],[(3,-1),(-9,6),(9,9),(-9,-9)],
    [(-4,-3),(8,6),(-8,9),(4,12)],[(-13,-4),(-5,11),(11,6),(5,-9),(12,-5)],
    [(-9,-1),(8,-8),(-12,12),(2,5),(12,8)],
    [(-8,-7),(9,-7),(-5,5),(13,10),(-11,13),(2,11)]][i]
    part('start',-8 if i==3 else 0,-13.6)
    for x,z in spots:part('trash',x,z)
    for x,z in traps:part('trap',x,z,1.165)
    for x,z in enemies:part('enemy',x,z)
    for x,z in [[(-13,-5.8),(6,6)],[(13,12),(-12,2)],[(13,-10),(-13,8)],[(-12,9),(13,-8)],[(-11,7),(8,-1)],[(14,4),(-6,14) ]][i]:part('heal',x,z)
    place(base,'Ground & tide',0,0)
    finish(['Beach','Forest','Jungle','River','Falls','City'][i],39,(0,0,1))

