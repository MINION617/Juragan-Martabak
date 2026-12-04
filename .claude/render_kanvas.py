import sys
from PIL import Image
S=sys.argv[1]; root=sys.argv[2]
W,H=1920,1080
c=Image.new('RGBA',(W,H),(40,40,40,255))
for line in open(S+'/images.txt',encoding='utf-8'):
    f=line.strip().split('|')
    if len(f)<8: continue
    name,path,rect,pa=f[0],f[1],f[2],f[3]
    pts=[tuple(map(float,p.split(','))) for p in f[4:8]]
    x,y,w,h=map(float,rect.split(','))
    if path.startswith('#'): im=Image.new('RGBA',(8,8),'#'+path[1:])   # Image tanpa sprite: warna polos (#rrggbbaa)
    else:
        try: im=Image.open(root+'/'+path).convert('RGBA')
        except Exception as e: print('skip',name,e); continue
        im=im.crop((int(x),int(im.height-y-h),int(x+w),int(im.height-y)))
    # corners: bl, tl, tr, br in canvas coords (center origin)
    to=lambda p:(p[0]+W/2,H/2-p[1])
    bl,tl,tr,br=map(to,pts)
    bw=((tr[0]-tl[0])**2+(tr[1]-tl[1])**2)**.5; bh=((bl[0]-tl[0])**2+(bl[1]-tl[1])**2)**.5
    if pa=='1':
        s=min(bw/im.width,bh/im.height); nw,nh=im.width*s,im.height*s
        ox,oy=(bw-nw)/2,(bh-nh)/2
    else: nw,nh,ox,oy=bw,bh,0,0
    if nw<1 or nh<1: continue
    # axis-aligned assumption with rotation via affine
    ux=((tr[0]-tl[0])/bw,(tr[1]-tl[1])/bw); uy=((bl[0]-tl[0])/bh,(bl[1]-tl[1])/bh)
    sx,sy=im.width/nw,im.height/nh
    o=(tl[0]+ux[0]*ox+uy[0]*oy, tl[1]+ux[1]*ox+uy[1]*oy)
    # inverse affine: dest(X,Y) -> src
    a,b,cc,d=ux[0],uy[0],ux[1],uy[1]; det=a*d-b*cc
    ia,ib,ic,id_=d/det,-b/det,-cc/det,a/det
    coeffs=(ia*sx,ib*sx,-(ia*o[0]+ib*o[1])*sx, ic*sy,id_*sy,-(ic*o[0]+id_*o[1])*sy)
    layer=im.transform((W,H),Image.AFFINE,coeffs,resample=Image.BILINEAR)
    c.alpha_composite(layer)
c.convert('RGB').save(S+'/'+sys.argv[3])
