"""python Art/atlas.py  (Pillow with FreeType). All sprite artwork is drawn here."""
from pathlib import Path
from PIL import Image, ImageDraw, ImageFont
import math,struct
root=Path(__file__).resolve().parents[1]
res=root/'Assets'/'CleanRush'/'Resources'
fonts=root/'Art'/'Fonts'
atlas=Image.new('RGBA',(2048,2048),(255,255,255,0))
def font(n,body=False):
    if body:
        f=ImageFont.truetype(str(fonts/'nunito-Nunito-wght.ttf'),n)
        f.set_variation_by_axes([900])
        return f
    return ImageFont.truetype(str(fonts/'lilitaone-LilitaOne-Regular.ttf'),n)
def paste(im,x,y):atlas.alpha_composite(im,(x,y))
def blank(w,h):return Image.new('RGBA',(w,h),(255,255,255,0))
data=bytearray()
for face in range(2):
    f=font(55,face>0)
    for j in range(96):
        ch=chr(j+32);width=f.getlength(ch)
        data+=struct.pack('<f',width)
        x=j%24*82;y=(face*4+j//24)*80
        ImageDraw.Draw(atlas).text((x+6,y+56),ch,font=f,fill='white',anchor='ls')
(res/'Metrics.bytes').write_bytes(data)
def icon(i,draw):
    im=blank(512,512);d=ImageDraw.Draw(im)
    def path(points,w=0,c='white'):
        xy=[(round(a*4),round(b*4)) for a,b in points]
        if w:
            d.line(xy,c,round(w*4),joint='curve')
            for x,y in [xy[0],xy[-1]]:d.ellipse((x-2*w,y-2*w,x+2*w,y+2*w),fill=c)
        else:d.polygon(xy,c)
    def circle(x,y,r,c='white',w=0):
        d.ellipse(((x-r)*4,(y-r)*4,(x+r)*4,(y+r)*4),fill=None if w else c,outline=c,width=int(w*4))
    def rect(x,y,w,h,r=1,c='white'):
        d.rounded_rectangle((x*4,y*4,(x+w)*4,(y+h)*4),r*4,c)
    draw(path,circle,rect)
    paste(im.resize((128,128),Image.Resampling.LANCZOS),i%12*132,646+i//12*132)
def star(p,c,r):
    p([(64+math.sin(i*math.pi/5)*(60 if i%2==0 else 31),68-math.cos(i*math.pi/5)*(60 if i%2==0 else 31)) for i in range(10)])
def heart(p,c,r):
    c(39,44,30);c(89,44,30);p([(13,60),(115,60),(64,116)])
def bin(p,c,r):
    r(17,21,94,12,5);r(46,8,36,18,6);p([(25,40),(103,40),(94,115),(34,115)])
    for x in [46,64,82]:r(x-4,51,8,50,4,(255,255,255,0))
def lock(p,c,r):
    c(64,52,36,w=13);r(20,49,88,67,13);r(58,70,12,28,6,(255,255,255,0))
def sound(p,c,r):
    r(9,46,34,38,5);p([(30,48),(65,20),(65,110),(30,82)])
    p([(82,45),(90,58),(90,72),(82,85)],9);p([(96,29),(110,48),(114,67),(109,85),(96,100)],9)
def mute(p,c,r):
    r(9,46,34,38,5);p([(30,48),(65,20),(65,110),(30,82)]);p([(85,50),(113,79)],9);p([(113,50),(85,79)],9)
def clock(p,c,r):
    c(64,67,48,w=10);p([(64,39),(64,68),(82,82)],10)
def location(p,c,r):
    c(64,52,43);p([(26,73),(102,73),(64,123)]);c(64,52,17,(255,255,255,0))
def scan(p,c,r):
    c(64,64,49,w=8);c(64,64,28,w=6);p([(64,64),(99,30)],8);c(64,64,10)
def sparkle(p,c,r):
    p([(64,1),(80,48),(124,64),(80,79),(64,126),(49,79),(4,64),(49,48)])
def mapicon(p,c,r):
    for j in range(3):
        x=10+j*37;h=29 if j%2==0 else 16;dh=16 if j%2 else -16
        p([(x,h),(x+32,h+dh),(x+32,h+dh+84),(x,h+84)])
def quit(p,c,r):
    c(64,70,46,w=11);r(46,18,35,38,2,(255,255,255,0));r(58,10,12,54,6)
for i,fn in enumerate([lambda p,c,r:c(64,64,63),heart,star,bin,lock,sound,mute,clock,location,scan,sparkle,mapicon,
                       lambda p,c,r:p([(35,13),(115,64),(35,115)]),
                       lambda p,c,r:p([(77,24),(38,64),(77,104)],15),
                       lambda p,c,r:p([(48,21),(88,64),(48,107)],15),
                       lambda p,c,r:p([(64,5),(119,118),(64,96),(8,118)]),
                       lambda p,c,r:p([(18,66),(52,98),(111,30)],17),quit,
                       lambda p,c,r:(r(29,20,26,90,5),r(73,20,26,90,5)),
                       lambda p,c,r:c(64,64,59,w=9)]):
    icon(i,fn)
# Stacked enamel lettering with a thick irregular drop shadow.
title=blank(1110,716)
d=ImageDraw.Draw(title)
navy='#10394d';dark='#072e47'
def bubble(x,y,r):
    d.ellipse((x-r,y-r,x+r,y+r),'#43dee8',navy,width=7)
    d.ellipse((x-r*.54,y-r*.54,x-r*.07,y-r*.12),'white')
for x,y,r in [(103,512,42),(912,539,62),(995,455,27),(78,401,22),(202,136,34),(134,98,13),(805,75,22)]:bubble(x,y,r)
for a,b,s,flip in [(807,184,1,1),(160,417,.67,-1)]:
    for pts,color in [([(0,0),(23,-98),(109,-156),(129,-81),(84,-13)],'#98e53a'), ([(34,5),(99,-79),(213,-82),(172,-7),(82,35)],'#39d482')]:
        xy=[(a+int(x*s)*flip,b+int(y*s)) for x,y in pts]
        d.polygon(xy,color);d.line(xy+[xy[0]],navy,width=15,joint='curve')
def word(text,x,y,n,top,shade):
    f=font(n)
    for dx,dy,stroke,c in [(7,32,25,dark),(0,7,22,navy),(0,0,19,navy),(0,12,4,shade),(0,4,3,shade),(0,-3,2,top)]:
        d.text((x+dx,y+dy),text,font=f,fill=c,anchor='mt',stroke_width=stroke,stroke_fill=c)
word('CLEAN',529,127,271,'#fffcec','#79e0df')
word('RUSH',524,319,331,'#ffde38','#ff8a26')
title=title.rotate(6,Image.Resampling.BICUBIC,expand=False)
title=title.crop(title.getbbox())
title.thumbnail((1088,724),Image.Resampling.LANCZOS)
print('Title',title.size)
paste(title,0,924)
# White texel and a transparent-edged, antialiased disc for nine-slice panels.
ImageDraw.Draw(atlas).rectangle((2000,800,2022,822),'white')
for j,name in enumerate(('Beach','Forest','Jungle','River','Falls','City')):
    with Image.open(root/'Art'/'Cards'/(name+'.png')) as card:
        assert card.size==(512,152)
        paste(card.convert('RGBA'),1152,924+j*166)
atlas.save(res/'Atlas.bytes',format='PNG',optimize=True)

# Pip window icon
icon_img=blank(512,512)
d=ImageDraw.Draw(icon_img)
navy='#0b354c'
d.rounded_rectangle((8,4,503,500),123,navy)
d.rounded_rectangle((27,27,485,480),108,'#23b8c1')
d.polygon([(244,172),(139,117),(118,49),(225,70),(267,122),(326,69),(395,63),(362,128),(266,170)],fill='#9ce83d',outline=navy,width=13)
d.rounded_rectangle((54,141,458,450),98,'#ffcd27',navy,15)
d.rounded_rectangle((81,181,431,415),78,'#fff7d7')
d.rounded_rectangle((99,200,413,394),61,'#0b2039')
for x in [186,326]:
    d.ellipse((x-18,243,x+18,316),'#57f7ed')
d.arc((215,278,297,344),19,161,'#57f7ed',12)
icon_img.save(root/'Art'/'Pip.ico',sizes=[(n,n) for n in [16,24,32,48,64,128,256]])

