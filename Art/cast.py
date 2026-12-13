from meshkit import *
reset()
cast=group('01  |  Pip & the Duck-O-Matic')
foes=group('02  |  The litter league')
props=group('03  |  Finds, hazards & effects')
ink='182944';black='0c1c36';milk='fff8e8';aqua='57f7ed';teal='0eabac'
sun='ffcc29';orange='ff8124';red='f54738';pink='ff7898';clay='9c543c'
def add(m,key,col=props):
    i=len(col.objects)
    m.object(key,col,((i%6-2.5)*3,0,(1-[cast,foes,props].index(col))*5-(i//6)*2.3),key)
def eyes(m,x,y,z,r,look=0):
    for s in (-1,1):
        m.ball((x*s,y,z),(r*.88,r*1.12,r*.8),milk,12,7)
        m.ball((x*s+look*r,y,z+r*.54),(r*.56,r*.76,r*.47),black)
        m.ball((x*s+(look-.16)*r,y+.25*r,z+.98*r),r*.19,'ffffff',8,5)
def smile(m,p,r,c=ink):
    a,b,d=p
    for i in range(6):
        def pt(t):return (a+r*sin(t),b+r*(.7-cos(t)),d-.12*r*(sin(t)**2))
        m.tube(pt(-1+i/3),pt(-1+(i+1)/3),.115*r,c,7)
def duck(m,p,s=1):
    d=Mesh();d.ball((0,0,0),(.25,.18,.32),sun)
    d.ball((0,.19,.12),.192,sun);d.ball((0,.155,.3),(.132,.052,.108),orange)
    d.tube((0,0,-.2),(0,.16,-.34),.116,sun,8,.008)
    for i in [-1,1]:
        d.ball((i*.213,.034,0),(.068,.105,.195),'ffac19')
        d.ball((i*.085,.23,.28),.031,black,8,5)
        d.ball((i*.08,.24,.305),.009,milk,6,4)
    m.join(d,p,s)
# The hero is a built-up, jointed park robot. Separate origins for walk cycles.
m=Mesh()
m.box((0,.94,0),(.65,.71,.48),ink,bevel=.1)
m.box((0,1.04,.01),(.72,.51,.52),sun,bevel=.1)
m.box((0,.82,.05),(.61,.14,.46),orange,bevel=.045)
m.box((0,1.05,.28),(.37,.18,.05),milk,bevel=.02)
m.box((0,1.05,.312),(.24,.065,.02),teal)
m.box((0,.996,-.325),(.64,.67,.38),teal,bevel=.09)
m.box((0,1.245,-.32),(.67,.14,.41),aqua,bevel=.05)
m.box((0,1.006,-.525),(.27,.08,.03),milk)
m.box((0,1.006,-.526),(.08,.27,.03),milk)
for s in [-1,1]:
    m.ball((s*.376,1.16,0),.134,ink)
    m.tube((s*.4,1.15,0),(s*.45,.88,.205),.112,teal)
    m.ball((s*.445,.87,.227),(.138,.137,.162),milk)
m.tube((0,1.29,0),(0,1.43,0),.19,ink)
add(m,'pip',cast)
m=Mesh()
m.box((0,.035,0),(.94,.747,.755),sun,bevel=.195)
m.box((0,.008,.228),(.884,.573,.39),'fbf2d1',bevel=.136)
m.box((0,.005,.354),(.78,.465,.24),black,bevel=.099)
for s in (-1,1):
    m.ball((.275*s,-.065,.478),(.045,.022,.022),pink)
    m.tube((.402*s,.021,-.01),(.514*s,.021,-.01),.179,ink,14)
    m.tube((.516*s,.021,-.01),(.55*s,.021,-.01),.113,orange,14)
smile(m,(0,-.034,.486),.086,aqua)
m.tube((0,.38,0),(.024,.6,0),.027,teal)
for s in (-1,1):m.ball((.106*s,.612,.01),(.162,.072,.075),'75dc43' if s>0 else '35c68b',10,5,rot(s*.54,'Z'))
add(m,'head',cast)
m=Mesh()
for s in (-1,1):m.ball((.172*s,0,0),(.053,.105,.024),aqua)
add(m,'leds',cast)
m=Mesh()
m.tube((0,.02,0),(0,-.357,0),.102,ink)
m.box((0,-.321,0),(.256,.24,.28),teal,bevel=.057)
m.box((0,-.476,.05),(.316,.24,.446),sun,bevel=.064)
m.box((0,-.559,.046),(.333,.08,.45),black,bevel=.024)
add(m,'boot',cast)
# Hand-held vacuum, duck hood ornament and triple hose rings
m=Mesh()
m.tube((0,0,-.26),(0,0,.29),.175,teal,16)
m.tube((0,0,-.22),(0,0,.12),.19,sun,16)
m.tube((0,0,-.245),(0,0,-.214),.186,orange,16)
m.tube((0,0,-.25),(0,0,-.246),.14,ink,16)
for i in range(3):m.box(((i-1)*.065,0,-.257),(.04,.063,.01),aqua,bevel=.004)
m.tube((0,0,.135),(0,0,.24),.196,milk,16)
m.tube((0,0,.25),(0,0,.445),.147,ink,16)
for i in range(3):m.tube((0,0,.27+i*.056),(0,0,.301+i*.056),.158,aqua,16)
m.tube((0,0,.422),(0,0,.577),.162,orange,16,.229)
m.tube((0,0,.534),(0,0,.603),.226,sun,16,.25)
m.tube((0,0,.604),(0,0,.61),.196,black,16)
m.tube((0,-.34,-.14),(0,-.14,-.11),.08,ink)
m.ball((0,-.238,-.142),(.114,.116,.13),milk)
m.tube((0,-.29,-.45),(0,-.25,-.183),.097,teal)
duck(m,(0,.26,-.064),.5)
add(m,'hoover',cast)
# Red beach crab, claws up, surprised eyebrows
m=Mesh()
m.ball((0,.457,0),(.67,.424,.512),red,14,8)
m.ball((0,.362,.175),(.532,.302,.367),'ff9562')
for s in (-1,1):
    for j in range(3):
        x=.77+.112*(j==1)
        z=(j-1)*.377
        m.tube((s*.368,.37,z*.5),(s*x,.285,z),.096,'eb3c33',7,.073)
        m.tube((s*x,.289,z),(s*(x+.055),.025,z*1.245),.078,'ce253a',7,.023)
    claw=Mesh()
    claw.tube((0,0,0),(s*.394,.243,.103),.112,'cc2939',8)
    claw.ball((s*.439,.326,.147),(.26,.238,.22),'ff4235')
    for a in (-1,1):
        claw.ball((s*.447+a*.135,.483,.169),(.124,.205,.146),'ff543a',9,6,rot(-a*.36,'Z'))
    add(claw,'clawL' if s<0 else 'clawR',foes)
    m.tube((s*.207,.75,.14),(s*.242,1.016,.213),.071,'cc2939')
eyes(m,.246,1.012,.226,.222,-.12)
smile(m,(0,.522,.548),.14)
for s in (-1,1):m.tube((s*.14,1.193,.334),(s*.35,1.252,.298),.038,ink)
add(m,'crab',foes)
# Walking acorn
m=Mesh();m.ball((0,.601,0),(.489,.589,.467),'dc8645')
m.ball((0,1.008,0),(.583,.283,.56),'85432b')
m.torus((0,.954,0),.5,.093,'67382a')
m.tube((0,1.18,0),(.152,1.48,0),.085,clay)
m.ball((-.076,1.37,0),(.215,.08,.086),'77d436',r=rot(-.46,'Z'))
for s in (-1,1):
    m.ball((s*.26,.132,.107),(.19,.14,.247),clay)
    m.ball((s*.505,.45,0),(.132,.225,.154),clay,r=rot(s*.82,'Z'))
eyes(m,.166,.668,.419,.161);smile(m,(0,.47,.458),.083)
add(m,'nut',foes)
# Jumping tree frog
m=Mesh();m.ball((0,.529,0),(.63,.451,.499),'76dc30')
m.ball((0,.35,.198),(.499,.319,.341),'efff89')
for s in (-1,1):
    m.ball((s*.323,.826,.123),.283,'74d72e')
    m.ball((s*.609,.263,-.139),(.267,.275,.387),'35bf58')
    for j in range(3):
        m.ball((s*(.427+j*.12),.069,.217),(.071,.062,.215),orange)
eyes(m,.325,.86,.278,.218);smile(m,(0,.511,.546),.185)
m.ball((0,.341,.534),(.109,.125,.043),pink)
add(m,'frog',foes)
m=Mesh();duck(m,(0,.519,-.098),2.025)
for s in (-1,1):
    m.ball((s*.19,.971,.47),(.204,.143,.095),black)
    m.tube((s*.19,.996,.451),(s*.374,.992,.183),.032,ink)
    m.ball((s*.19-.062,1.026,.552),.027,milk)
    m.ball((s*.231,.115,.04),(.217,.095,.297),orange)
m.tube((-.15,.979,.475),(.15,.979,.475),.034,black)
add(m,'quack',foes)
# Floating grumpy rain cloud
m=Mesh()
for x,y,s in [(-.43,.52,.396),(.423,.513,.41),(-.115,.742,.523),(.227,.773,.383),(0,.42,.45)]:
    m.ball((x,y,0),s,'9993f1')
eyes(m,.205,.586,.416,.18)
for s in [-1,1]:
    m.tube((s*.07,.7,.55),(s*.37,.839,.494),.043,ink)
    m.ball((s*.46,.043,0),(.067,.135,.069),'3cb6ff')
m.ball((0,.352,.458),.069,black)
add(m,'puff',foes)
m=Mesh()
m.ball((0,.533,0),(.842,.257,.842),'964bea')
m.torus((0,.543,0),.782,.062,ink)
for i in range(12):
    a=i*tau/12;m.ball((.813*cos(a),.536,.813*sin(a)),.068,aqua if i%2 else sun,7,5)
m.ball((0,.995,0),(.49,.466,.452),'74ec59')
for s in [-1,1]:
    m.tube((s*.25,1.23,0),(s*.46,1.617,0),.033,'39c65c')
    m.ball((s*.46,1.617,0),.098,pink)
eyes(m,.198,1.1,.336,.205);smile(m,(0,.9,.46),.113)
m.ball((0,.258,0),(.387,.19,.387),aqua)
add(m,'alien',foes)

# Beach finds
m=Mesh()
m.tube((0,.035,0),(0,.648,0),.204,red,14)
for y in [.038,.643]:
    m.tube((0,y-.026,0),(0,y+.026,0),.208,'e2eaf1',14)
m.tube((0,.15,0),(0,.32,0),.208,milk,14)
m.ball((0,.67,0),(.087,.01,.065),ink)
add(m,'can')
m=Mesh()
m.tube((0,.015,0),(0,.561,0),.186,'2eb6eb',12)
m.tube((0,.56,0),(0,.705,0),.186,'71ecff',12,.088)
m.tube((0,.705,0),(0,.81,0),.088,'198ccd',12)
m.tube((0,.79,0),(0,.861,0),.105,orange,12)
m.tube((0,.198,0),(0,.475,0),.191,milk,12)
m.tube((0,.285,0),(0,.414,0),.193,'51cb83',12)
add(m,'bottle')
m=Mesh()
m.box((0,.173,0),(.428,.346,.327),red,bevel=.025)
for i in range(5):
    m.box(((i-2)*.077,.412,.05*(i%2)),(.066,.31+i%3*.081,.062),sun,rot((2-i)*.12,'Z'))
for s in [-1,1]:m.ball((0,.187,.165*s),(.116,.105,.013),sun)
add(m,'fries')
m=Mesh()
m.ball((0,.335,0),(.346,.356,.313),'45406c')
m.tube((0,.576,0),(0,.817,0),.05,'45406c',7,.168)
m.tube((0,.611,0),(0,.678,0),.124,'ff6d56',8)
m.ball((-.094,.418,.279),(.039,.085,.025),'8582aa')
add(m,'bag')
m=Mesh()
m.tube((0,.025,0),(0,.476,0),.154,'fd6998',14,.226)
m.tube((0,.238,0),(0,.345,0),.192,milk,14,.212)
m.tube((0,.471,0),(0,.531,0),.244,milk,14)
m.tube((0,.497,0),(.098,.824,0),.033,teal,8)
add(m,'cup')
m=Mesh()
for s in [-1,1]:m.ball((s*.111,.351,0),(.161,.177,.123),'ff465a')
m.tube((0,.421,0),(0,.053,0),.21,'ff465a',12,.008)
add(m,'heart')
m=Mesh()
m.torus((0,0,0),.596,.026,'ffec66',28,5)
for i in range(4):
    a=pi*.5*i
    m.ball((.595*sin(a),.014,.595*cos(a)),(.046,.065,.047),'ffffcd',6,4)
add(m,'ring')
m=Mesh()
m.tube((0,.008,0),(0,.033,0),1.18,'8a3052',18)
m.tube((0,.035,0),(0,.052,0),1.035,'dd3654',18)
for i in range(10):
    a=i*tau/10
    m.box((1.095*sin(a),.036,1.095*cos(a)),(.342,.024,.143),'ffbe39',rot(a))
for j in range(7):
    x,z=(0,0) if j==6 else (.677*sin(j*tau/6),.677*cos(j*tau/6))
    m.tube((x,.053,z),(x,.289,z),.185,'ff7357',7,.018)
add(m,'trap')
for name,c in [('splash','66eeff'),('foam','ffffff'),('gold','ffe243'),('goo','b159f7'),('petal','ff7193')]:
    m=Mesh();m.ball((0,0,0),1,c,8,5);add(m,name)
m=Mesh();m.disc(0,0,0,1,1,'21233b',18);add(m,'shadow')
m=Mesh()
m.box((0,.227,0),(.121,.462,.132),sun,bevel=.034)
m.ball((0,-.135,0),.082,sun)
add(m,'alert')
m=Mesh()
for s in (-1,1):
    m.tube((0,0,0),(.385*s,.243,0),.059,'fffaf0',5,.11)
    m.tube((.385*s,.243,0),(.913*s,.194,0),.11,'fffaf0',5,.002)
add(m,'gull')
# Litter stains and restored habitat decorations
m=Mesh()
random.seed(67)
m.disc(0,0,0,.92,.72,'756568',16,.228)
for j in range(6):
    a=j*tau/6
    m.disc(.97*cos(a),.767*sin(a),.003,.169,.129,'83716c',7,.19)
    m.box((.708*cos(a),.016,.486*sin(a)),(.147,.033,.091),['e1bea0','a1b7b8','ceb7b4'][j%3],rot(a+.621))
add(m,'grime')
m=Mesh()
for j in range(5):
    a=j*tau/5;d=V((sin(a),0,cos(a)))
    m.tube((0,.061,0),d*.478+Y*.035,.146,'ff8050',7,.021)
    for l in range(2):m.ball(d*(.197+l*.1)+Y*(.155-l*.032),.028,'ffe295',6,3)
m.ball((0,.103,0),(.192,.142,.192),'ff7650')
for s in [-1,1]:
    m.ball((.059*s,.239,0),.026,ink,6,4)
add(m,'starfish')
m=Mesh()
for i in range(3):
    a=i*tau/3;b=V((.186*sin(a),0,.186*cos(a)));h=.279+.127*i;v=b+Y*h
    m.tube(b,v,.023,'279952',6)
    m.ball(b+Y*.127,(.164,.059,.074),'62ce47',8,4,rot(a)@rot(.46,'Z'))
    for j in range(5):
        t=tau*j/5
        m.ball(v+V((.113*cos(t),.022,.113*sin(t))),(.096,.058,.094),[milk,pink,'fff097'][i],6,3)
    m.ball(v+Y*.04,.085,orange,6,4)
add(m,'garden')
m=Mesh()
m.torus((0,.01,0),.446,.042,aqua,22,5)
for s in [-1,1]:m.disc(s*.132,.087,.028,.042,.074,'fff9e1')
for j in range(7):
    a=-1+j/3
    m.disc(.226*sin(a),-.214*cos(a),.028,.041,.04,sun)
add(m,'chalk')
m=Mesh()
m.disc(0,0,0,1,.101,'fefff3',9)
add(m,'glint')
finish('Cast',14,(0,0,.4))

