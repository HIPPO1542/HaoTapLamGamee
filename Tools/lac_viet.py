"""Draw the title layers on a 640 x 360 grid. Run from the Unity project root."""
import math as m
from pathlib import Path
import random
import uuid
from PIL import Image, ImageDraw, ImageFont, ImageColor, ImageFilter

out = Path("Assets/_Project/Data/Resources/assets/ui/menu")
out.mkdir(parents=True, exist_ok=True)
rng = random.Random(32)
r, pick = rng.randint, rng.choice


def meta(p, config):
    file = Path(str(p)+".meta")
    if not file.exists():
        file.write_text(f"fileFormatVersion: 2\nguid: {uuid.uuid4().hex}\n"+config)


for folder in (out.parent, out):
    meta(folder, "folderAsset: yes\nDefaultImporter:\n  externalObjects: {}\n")


def start(w=640, h=360):
    global im, d, line, box, oval, poly
    im = Image.new("RGBA", (w, h))
    d = ImageDraw.Draw(im)
    line, box, oval, poly = d.line, d.rectangle, d.ellipse, d.polygon


def save(name, edge=0):
    p = out/(name+".png")
    im.save(p)
    meta(p, f"""TextureImporter:
  serializedVersion: 13
  mipmaps:
    enableMipMap: 0
  textureSettings:
    serializedVersion: 2
    filterMode: 0
    wrapU: 1
    wrapV: 1
    wrapW: 1
  nPOTScale: 0
  spriteMode: 1
  spriteMeshType: 0
  spritePixelsToUnits: 32
  spriteBorder: {{x: {edge}, y: {min(18 if name.startswith("menu_frame") else 12,edge)}, z: {edge}, w: {min(18 if name.startswith("menu_frame") else 12,edge)}}}
  alphaIsTransparency: 1
  textureType: 8
  platformSettings:
  - serializedVersion: 4
    buildTarget: DefaultTexturePlatform
    textureCompression: 0
""")


def mix(a, b, t):
    return tuple(round(x+(y-x)*min(1,max(0,t))) for x,y in zip(ImageColor.getrgb(a),ImageColor.getrgb(b)))


def disc(x,y,s,c):
    oval((x-s,y-s,x+s,y+s),c)


def star(x,y,s):
    line((x-s,y,x+s,y),"#ffbe55")
    line((x,y-s,x,y+s),"#fff9ac")
    disc(x,y,1,"#fffcda")


def radial(x,y,rad,n,i):
    a = 2*m.pi*i/n
    return round(x+rad*m.cos(a)),round(y+rad*m.sin(a))


ink, wood, bronze, gold = "#2A1812","#4A261B","#C89B3C","#F2D07B"
gems = ["#ffce59","#88dc90","#72ceef","#ff6847","#df9757"]
for state in ("normal","hover","pressed","frame"):
    frame = state=="frame"
    hot = state=="hover"
    down = state=="pressed"
    w,h = (55,55) if frame else (95,31)
    start(w+1,h+1)
    for j,col in enumerate(("#1A100B",bronze if not hot else "#ffeda2",ink,wood,gold if hot else bronze,ink)):
        t = j+(2 if down else 0)
        k = 8-j
        poly([(j,t+k),(j+k,t),(w-j-k,t),(w-j,t+k),(w-j,h-j-k),(w-j-k,h-j),(j+k,h-j),(j,h-j-k)],col)
    for y in range(t+1,h-5):
        c = mix("#397b68" if hot else "#54241c" if down else "#93432a" if not frame else wood, "#12303a" if hot else ink,(y-t)/(h-5-t))
        line((9,y,w-9,y),c)
        for x in (9, w-18):
            line((x,y,x+r(1,8),y),tuple(i+8 for i in c))
    line((9,2,w-9,2),gold)
    for s in (1,-1):
        x = 0 if s==1 else w
        for v in (1,-1):
            y = 0 if v==1 else h
            line([(x+s*a,y+v*b) for a,b in [(3,11),(11,3),(14,3),(14,6),(10,6),(8,8)]],gold)
        if frame:
            for y in (10,h-10):
                disc(x+s*10,y,5,ink)
                for i in range(8):
                    line((x+s*10,y,*radial(x+s*10,y,5,8,i)),bronze)
                disc(x+s*10,y,2,gold)
    if not frame:
        y=11+int(down)
        box((11,y,21,y+10),"#B8292F",gold)
        for a,b in [(13,13),(16,16),(19,19)]:
            line((a,y+2,b,y+8),gold)
        line((14,y+4,18,y+4),gold)
        line((14,y+7,18,y+7),gold)
        if hot:
            star(79,15,5)
        else:
            poly([(76,15),(80,11),(84,15),(80,19)],bronze)
            disc(80,15,1,ink)
    save("menu_frame_lac_viet" if frame else "menu_btn_"+state,18 if frame else 24)

start(160,160)
for rad in (25,30,48,51,62,66,73,75):
    oval((80-rad,80-rad,80+rad,80+rad),outline=gold)
for i in range(48):
    def pt(radius,j=0):
        return radial(80,80,radius,48,i+j)
    line([pt(61),pt(52,.5),pt(61,1)],bronze)
    line([pt(68),pt(71)],gold)
    if i%3==0:
        poly([pt(23,-1.5),pt(47),pt(23,1.5)],gold)
        poly([pt(23),pt(47),pt(23,1.5)],bronze)
for i,color in enumerate(gems):
    x,y=radial(80,80,71,5,i-1.25)
    disc(x,y,8,gold)
    disc(x,y,6,ink)
    disc(x,y,4,color)
save("title_crest_dong_son")

start(280,112)
for text,y,size in (("MA  PHÁP",4,34),("HUYỄN  GIỚI",47,38)):
    font=ImageFont.truetype("Assets/_Project/Data/Resources/assets/fonts/Philosopher-Bold.ttf",size)
    mask=Image.new("L",im.size)
    pen=ImageDraw.Draw(mask)
    pen.fontmode="1"
    a,b,c,e=pen.textbbox((0,0),text,font)
    assert c-a<274
    pen.text(((280-c-a)//2,y-b),text,255,font)
    wide=mask.filter(ImageFilter.MaxFilter(5))
    for dy,col in ((5,"#140f22"),(3,"#411c1c"),(1,"#743016"),(0,"#341922")):
        im.paste(col,(0,dy,280,112+dy),wide)
    im.paste("#c97321",(0,2,280,114),mask)
    fill=Image.new("RGBA",im.size,"#fff9cd")
    for j in range(1,e-b):
        t=j/(e-b)
        ImageDraw.Draw(fill).line((0,y+j,279,y+j),mix("#fffde2","#ffdb69",t*1.6) if t<.64 else mix("#e99224","#fff197",(t-.64)*3))
    im.paste(fill,mask=mask)
save("title_wordmark")

start()
for y in range(360):
    for a,b,lo,hi in [(0,77,"#26264e","#bc6277"),(77,157,"#bc6277","#ffd08a"),(157,204,"#ffd08a","#ffe4a4"),(204,360,"#cf8e87","#113049")]:
        if a<=y<b:
            line((0,y,639,y),mix(lo,hi,(y-a)//2*2/(b-a)))
for i in range(100):
    d.point((r(0,639),r(0,69)),"#ffc789")
disc(353,92,29,"#ffad68")
disc(353,92,27,"#ffe58a")
disc(353,92,26,"#fff3be")
save("hoang_hon")
start()
for i in range(32):
    x,y=r(0,639),r(18,147)
    for j in range(6):
        u=x+r(-40,40)
        w=r(7,35)
        v=y+r(-3,3)
        oval((u-w,v-r(2,7),u+w,v),("#ef9483aa" if y>66 else "#ad597ca0"))
        line((u-w-7,v,u+w+6,v),"#ffb581a5")
for x,y in [(301,84),(309,79),(315,83),(324,73),(335,77)]:
    line([(x-4,y-2),(x,y),(x+2,y-3)],"#673650")
save("van_may")
start()
for n,(base,lo,hi) in enumerate([(117,"#a35d79","#ffbe92"),(146,"#63496d","#e49380"),(176,"#34365c","#bc7480")]):
    drift=0
    for x in range(640):
        drift=max(-12,min(12,drift+r(-2,2)))
        y=int(base+drift+11*m.sin(.08*x+n)+18*m.sin(.037*x+2*n)+11*m.cos(x*.12)+33*m.cos((x-350)*.024))
        for j in range(y,204,3):
            line((x,j,x,min(203,j+2)),mix(lo,hi,(j-y)/58))
        if n==2:
            line((x,y-r(0,6),x,y+1),lo)
mist = Image.new("RGBA",im.size)
for i in range(42):
    x,y=r(0,639),r(144,198)
    ImageDraw.Draw(mist).ellipse((x-69,y,x+55,y+r(1,4)),"#ffca963e")
im.alpha_composite(mist)
save("non_xa")
start()
for y in range(204,360):
    line((0,y,639,y),mix("#89758d","#143756",(y-204)/57))
    for i in range(10):
        x=r(0,624)
        line((x,y,x+r(2,18),y),pick(["#c9c5b84a","#171e423a","#79dfa733"]))
    x=353+r(-22,22)
    line((x,y,x+r(6,26),y),pick(["#ffaa538d","#ffce8eac","#ffe59c66"]))

def roof(x,y,w,h):
    for i in range(-w,w+1):
        f=abs(i)/w
        e=y-round(h*.75*f**6)
        top=y-h-round(h*.42*f**4)
        u=x+i
        line((u,top,u,e+4),"#391d2d")
        line((u,top,u,e-2),["#263049","#3d4657","#737075","#333751"][i%4])
        for v in range(e-4,top+2,-4):
            d.point((u,v),["#182538","#324058","#545365","#323246"][i%4])
        line((u,top,u,top+2),"#a35236")
        d.point((u,top),gold)
        d.point((u,e-1),"#f7a24e")
        if i%4==0:
            line((u,e+1,u,e+3),bronze)
    for side in (-1,1):
        u=x+side*w
        line([(u-side*13,y-h-2),(u,y-int(1.4*h)),(u+side*3,y-int(1.4*h)-6)],"#492035",3)
        line([(u-side*14,y-h-3),(u,y-int(1.4*h)-1),(u+side*2,y-int(1.4*h)-6)],gold)

for x,y,w in [(238,190,48),(294,184,32),(271,170,34)]:
    box((x-w+8,y,x+w-8,205),"#5d3342")
    for u in range(x-w+11,x+w-8,6):
        box((u,y+4,u+2,201),"#ff9e51")
    roof(x,y,w,11)
for i in range(160):
    disc(r(0,280),r(196,204),r(2,7),pick(["#34304c","#433049","#292d47"]))
save("dam_sen")
start()
# Three arched passages with staggered ashlar joints.
for x,y,w in [(400,187,34),(544,187,34),(472,153,46)]:
    a,b=x-w+7,x+w-7
    for j,v in enumerate(range(y,254,7)):
        for u in range(a-8*(j%2),b,16):
            l,h=max(u,a),min(u+15,b)
            box((l,v,h,v+6),pick(["#766074","#73596a","#655369","#574861"]),"#42364f")
            line((l+1,v+1,h,v+1),"#ac7e72")
    s=w//2
    oval((x-s,y+19,x+s,y+19+2*s),None,"#302539",4)
    disc(x,y+19+s,s-4,(0,0,0,0))
    box((x-s+4,y+19+s,x+s-4,256),(0,0,0,0))
    for u in (a,b-6):
        box((u,y,u+6,253),"#842f2d",ink)
        line((u+2,y,u+2,253),"#f38a46")
        for v in (y+6,y+11,239,243,250):
            box((u-2,v,u+8,v+3),ink)
            line((u-2,v,u+8,v),gold)
    if x==472:
        box((a+8,y-26,b-8,y),"#79323a",ink)
        for u in range(a+10,b-9,5):
            line((u,y-22,u,y),"#ffc468",2)
        roof(x,y-19,w-6,16)
        disc(x,y-39,6,bronze)
        star(x,y-40,4)
    roof(x,y,w,15)
    box((x-17,y+5,x+17,y+15),ink,bronze)
    for i,col in enumerate(gems):
        u=x-12+i*6
        patterns = (("00100","01110","10001","01110","00100","11111"),
                    ("00100","11111","00100","01110","10101","00100"),
                    ("00100","10101","10101","10101","10101","01110"),
                    ("00100","00101","10101","01110","01010","10001"),
                    ("00100","00100","11111","00100","00100","11111"))
        for row,bits in enumerate(patterns[i]):
            for col_index,bit in enumerate(bits):
                if bit=="1":
                    d.point((u+col_index-2,y+7+row),col if row>1 else "#fff5ad")
for i in range(6):
    a=369-5*i
    box((a,252+i*4,590,256+i*4),"#3c3043")
    line((a,252+i*4,590,252+i*4),"#c59a8a")
    line((a,253+i*4,590,253+i*4),"#86738a")
save("tam_quan")

start()
for j in range(9):
    y=271+j*7+j*j//2
    h=7+j
    a=340-j*23
    box((a,y,639,y+h),"#322c42")
    for i in range(12):
        x=a+i*(43+j*5)-j%2*18
        u=max(a,x)
        b=x+41+j*5
        box((u,y,b,y+h-2),mix(pick(["#98777b","#82677b","#927272"]), "#292741",j/8))
        line((u+1,y,b,y),mix("#ecc899","#645065",j/8))
        for k in range(4):
            v=r(u,b-6)
            line((v,y+2+k,v+r(1,5),y+2+k),"#57445e")
for s in (80,77,60):
    oval((488-s,302-s//5,488+s,302+s//5),outline="#f4bc72")
for i in range(16):
    a=i*m.pi/8
    poly([(488+round(m.cos(a+t)*s),302+round(m.sin(a+t)*s/5)) for t,s in [(-.12,61),(0,75),(.12,61)]],"#e6a561")
for i in range(170):
    x=r(0,343)
    y=r(224,364)
    if x>357-(y-270)*1.55:
        continue
    s=r(4,9)+max(0,y-260)//12
    oval((x-s,y-s//3,x+s,y+s//3),pick(["#13525a","#214455","#176463"]),"#459478")
    if i%6==0:
        for a in (-1,1,0):
            u=x+a*s//2
            poly([(x,y),(u-3,y-4),(u,y-s*2//3),(u+3,y-4)],"#fa6996","#ffb4ac")
        line((x-2,y,x+2,y),"#ffe081")
        glow=Image.new("RGBA",(33,33))
        for rad in range(16,0,-1):
            ImageDraw.Draw(glow).ellipse((16-rad,16-rad,16+rad,16+rad),(255,120,109,5*(17-rad)))
        im.alpha_composite(glow,(x-16,y-19))
oval((460,297,516,306),"#443042")
oval((468,299,507,304),"#302236")
save("san_dinh")

start()
for x,y,u,v,w in [(635,300,600,114,34),(601,140,656,-20,36),(614,117,539,63,22),(544,66,417,29,10),(555,73,509,14,14),(595,212,562,294,13),(608,249,525,276,9),(624,262,562,317,9),(630,146,645,268,16)]:
    for j in range(w*2):
        a=j-w
        path=[(round(x+(u-x)*t+a+4*m.sin(t*7+j*.1)),round(y+(v-y)*t+a*.36)) for t in [k/14 for k in range(15)]]
        line(path,pick(["#302035","#402639","#543144","#372238"] if j>w//3 else ["#884238","#633343","#a55339"]),3)
for _ in range(34):
    x=r(410,630)
    y=r(39,102)
    line([(x,y-34),(x+2,y),(x-1,y+r(8,65))],"#422339")
for _ in range(175):
    x=r(336,686)
    y=r(-28,round((x-336)*.34))
    s=r(10,29)
    for i,c in enumerate(["#c16b3e","#874035","#513046","#322441","#282340"]):
        for j in range(12):
            u,v=x+r(-s,s),y+r(-7,6)-5*i
            disc(u,v,r(2,8),c)
for i in range(500):
    x=r(390,640)
    y=r(0,120)
    if im.getpixel((x,y))[3]:
        line((x,y,x+2,y-1),pick(["#f39a48","#ac5132","#65304a"]))
for i in range(1300):
    x,y=r(395,637),r(2,120)
    if im.getpixel((x,y))[3] and not im.getpixel((x,y+6))[3]:
        poly([(x,y),(x-4,y+2),(x-6,y+5),(x-1,y+3)],pick(["#ffac4c","#cd6132","#ffce66"]))
save("cay_da")

start(40,60)
for i in range(19,8,-1):
    disc(20,30,i,(255,127,34,(20-i)*10))
line((20,0,20,57),ink)
for s in range(-2,3):
    line((20+s,44,20+s,54-abs(s)*2),"#da3825")
for x,c in [(11,"#711932"),(9,"#e6341f"),(6,"#ff812b"),(3,"#ffdf66")]:
    oval((20-x,17,20+x,43),c,"#ad231f")
for y in (16,41):
    box((14,y,26,y+3),ink)
    line((14,y+1,26,y+1),gold)
disc(20,46,2,gold)
save("den_long")
start(9,9)
disc(4,4,4,(255,149,17,47))
disc(4,4,2,(255,212,61,132))
disc(4,4,1,"#fff983")
save("dom_dom")
