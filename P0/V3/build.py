import bpy as b,math,random,os,sys
from math import *
from mathutils import Vector as V
args=sys.argv[sys.argv.index('--')+1:]
H=args[0]=='Sushil'; name=args[0]; random.seed(47 if H else 87)
out='E:/Startup Tycoon/P0/V3/'
b.ops.wm.read_factory_settings(use_empty=True)
s=b.context.scene
s.render.engine='CYCLES';s.cycles.samples=6;s.cycles.use_denoising=True;s.cycles.max_bounces=3
s.render.resolution_percentage=100;s.render.image_settings.file_format='PNG'
s.view_settings.view_transform='AgX';s.view_settings.look='AgX - Medium High Contrast'
s.world=b.data.worlds.new('Pearl studio');s.world.use_nodes=True
s.world.node_tree.nodes['Background'].inputs[0].default_value=(.57,.64,.83,1)
s.world.node_tree.nodes['Background'].inputs[1].default_value= .31
s.render.fps=24;s.frame_start=1;s.frame_end=96
def col(hex):
 return tuple((int(hex[i:i+2],16)/255)**2.2 for i in (0,2,4))+(1,)
def mat(n,h,r=.48,m=0,fiber=0):
 a=b.data.materials.new(n);a.diffuse_color=col(h);a.use_nodes=True;T=a.node_tree;bs=T.nodes['Principled BSDF']
 for k,v in [('Base Color',col(h)),('Roughness',r),('Metallic',m)]:bs.inputs[k].default_value=v
 if fiber:
  tex=T.nodes.new('ShaderNodeTexNoise');tex.inputs['Scale'].default_value=fiber;tex.inputs['Detail'].default_value=2
  bump=T.nodes.new('ShaderNodeBump');bump.inputs['Strength'].default_value=.22;bump.inputs['Distance'].default_value=.0018
  T.links.new(tex.outputs['Fac'],bump.inputs['Height']);T.links.new(bump.outputs[0],bs.inputs['Normal'])
 return a
skin=mat('Warm skin','D7834B' if H else 'EA8C42',.52)
cheek=mat('Ear folds','A74D31');lip=mat('Lip rose','AC482B');shadow=mat('Lip line','481619')
hair=mat('Espresso','0D0909',.53);lock=mat('Chestnut','181012',.49);glint=mat('Hair glints','301E17',.43)
black=mat('Pupil','100B0A',.26);frame=mat('Acetate','25191B',.23);white=mat('Ivory','FFF0D9',.26);iris=mat('Amber iris','552710',.31)
gold=mat('Antique brass','DF9F4E',.23,.64);steel=mat('Brushed hardware','B2ADA3',.31,.62)
base=mat('Red fleece' if H else 'Check cotton','921413' if H else 'F2E0CC',.68,0,170)
dark=mat('Ribbing' if H else 'Worn leather','741819' if H else '64331F',.58,0,100)
seam=mat('Topstitch','CF5141' if H else 'DC9F68',.66)
tee=mat('Jersey','F8F0DE',.72,0,160)
cloth=mat('Cargo twill' if H else 'Indigo trousers','332E28' if H else '232941',.7,0,124)
bag=mat('Canvas','2D2426',.6,0,120);sole=mat('Rubber','FAEDE3' if H else '211D1F');shoe=mat('Shoe leather','A0291D' if H else '382520',.41)
check=mat('Walnut plaid','A27662',.71)
def empty(n):
 o=b.data.objects.new(n,None);s.collection.objects.link(o);o.empty_display_size=.03;return o
parent=None
def attach(o,n,m):
 o.name=n;o.parent=parent
 if m:o.data.materials.append(m)
 return o
def mesh(n,vs,fs,m,sub=0):
 d=b.data.meshes.new(n);d.from_pydata(vs,[],fs);d.update();o=b.data.objects.new(n,d);s.collection.objects.link(o);attach(o,n,m)
 for p in d.polygons:p.use_smooth=True
 if sub:
  md=o.modifiers.new('Silhouette','SUBSURF');md.levels=sub;md.render_levels=sub
 return o
def ball(n,p,scale,m,rot=(0,0,0)):
 b.ops.mesh.primitive_uv_sphere_add(segments=32,ring_count=20);o=attach(b.context.object,n,m);o.location=p;o.scale=scale;o.rotation_euler=rot
 for f in o.data.polygons:f.use_smooth=True
 return o
def box(n,p,scale,m,bevel=.009):
 o=mesh(n,[(i*.5,j*.5,k*.5) for i in [-1,1] for j in [-1,1] for k in [-1,1]],[(0,1,3,2),(4,6,7,5),(0,4,5,1),(2,3,7,6),(0,2,6,4),(1,5,7,3)],m);o.location=p
 for v in o.data.vertices:v.co.x*=scale[0];v.co.y*=scale[1];v.co.z*=scale[2]
 d=o.modifiers.new('Piping','BEVEL');d.width=bevel;d.segments=4
 return o
def line(n,pts,r,m,taper=None,cyclic=False):
 d=b.data.curves.new(n,'CURVE');d.dimensions='3D';d.bevel_depth=r;d.bevel_resolution=3;d.resolution_u=6;d.use_fill_caps=True
 q=d.splines.new('BEZIER');q.bezier_points.add(len(pts)-1);q.use_cyclic_u=cyclic
 for i,(p,v) in enumerate(zip(q.bezier_points,pts)):
  p.co=v;p.handle_left_type='AUTO';p.handle_right_type='AUTO';p.radius=taper[i] if taper else 1
 o=b.data.objects.new(n,d);s.collection.objects.link(o);return attach(o,n,m)
def grid(n,fn,N,M,m,sub=0,loop=False):
 K=N if loop else N+1
 vs=[fn(i/N,j/M) for j in range(M+1) for i in range(K)]
 fs=[(j*K+i,j*K+(i+1)%K,(j+1)*K+(i+1)%K,(j+1)*K+i) for j in range(M) for i in range(N)]
 return mesh(n,vs,fs,m,sub)
def interp(rows,x):
 if x<=rows[0][0]:return rows[0][1:]
 if x>=rows[-1][0]:return rows[-1][1:]
 k=next(i for i in range(len(rows)-1) if rows[i+1][0]>=x)
 t=(x-rows[k][0])/(rows[k+1][0]-rows[k][0]);ans=[]
 for i in range(1,len(rows[0])):
  a,c,d,e=[rows[min(len(rows)-1,max(k+j,0))][i] for j in [-1,0,1,2]]
  ans.append(c+.5*t*(d-a+t*(2*a-5*c+4*d-e+t*(3*(c-d)+e-a))))
 return ans
def G(x,w):return exp(-(x/w)**2)
def clamp(x):return min(1,max(0,x))
# Cranial cross sections: height, width, depth, sagittal centre
rows=[(-1.1,.04,.06,-.42),(-1.04,.34,.37,-.38),(-.89,.61,.65,-.21),(-.66,.81,.81,-.064),(-.4,.92,.91,-.004),(-.15,.955,.958,.025),(.12,.957,.969,.044),(.38,.96,.96,.05),(.68,.909,.9,.064),(.94,.72,.739,.07),(1.12,.408,.47,.074),(1.185,.025,.045,.074)]
if not H:rows=[(z,w+.022*G(z+.59,.49),d+.065*G(z+.6,.5),y) for z,w,d,y in rows]
def faceY(x,z):
 w,d,y=interp(rows,z);a=abs(x)
 f=sqrt(max(0,1-(x/max(.01,w))**2))
 relief=.115*G(x,.139)*G(z+.124,.32)+(.246 if H else .29)*G(x,.169 if H else .266)*G(z+.296,.143)
 relief+=.105*G(a-.149,.088)*G(z+.345,.077)+.063*G(a-.51,.242)*G(z+.298,.211)
 relief+=.089*G(a-.39,.32)*G(z-.209,.113)-.063*G(a-.41,.235)*G(z,.125)
 relief+=.086*G(x,.43)*G(z+.574,.161)+.093*G(x,.374)*G(z+.902,.138)
 return y-d*f-relief*clamp(f*2.5)
def sculpt(u,t):
 a=u*tau;z=-1.10+t*2.285;w,d,y=interp(rows,z);x=sin(a)*w
 return (x,faceY(x,z) if cos(a)>0 else y-d*cos(a),z)
head=empty('Head • local sculpt space');head.location=(0,-.022,1.652);head.scale=(.114,.128,.133) if H else (.138,.143,.154)
parent=head
face=grid('Head • cheeks, orbital sockets, nasal bridge and jaw',sculpt,136,112,skin,1,True)
tone=skin.copy();tone.name='Complexion'
face.data.materials[0]=tone
att=face.data.color_attributes.new(name='Pigment',type='FLOAT_COLOR',domain='POINT')
for v in face.data.vertices:
 x,y,z=v.co;a=abs(x);f=clamp(-y*3)
 nose=G(x,.25)*G(z+.321,.158)
 blush=G(a-.548,.295)*G(z+.228,.234)
 socket=G(a-.378,.265)*G(z-.069,.151)
 shade=G(a-.17,.129)*G(z+.21,.26)
 beardsoft=clamp((-.42+.69*(a/.94)**3.4-z)*4)*clamp((.972-a)*12) if H else 0
 c=list(col('D87947' if H else 'F69448'))
 for color,strength in [('F75E27',.63*nose+.36*blush),('782815',.62*socket+.32*shade),('241319',.85*beardsoft)]:
  c=[j+(k-j)*strength*f for j,k in zip(c,col(color))]
 att.data[v.index].color=c
nt=tone.node_tree;attr=nt.nodes.new('ShaderNodeAttribute');attr.attribute_name='Pigment'
nt.links.new(attr.outputs[0],nt.nodes['Principled BSDF'].inputs['Base Color'])
face.shape_key_add(name='Basis')
jaw=face.shape_key_add(name='Jaw open')
for p in jaw.data:
 x,y,z=p.co;p.co.z-=.092*clamp((-z-.49)/.21)*clamp(-y*3)
def keys(obj,prop,values,index=-1):
 for f,k in values:
  if index<0:setattr(obj,prop,k)
  else:getattr(obj,prop)[index]=k
  obj.keyframe_insert(data_path=prop,frame=f,index=index)
speech=[(1,0),(49,0),(54,.74),(58,.1),(61,.47),(65,0),(72,.85),(76,.04),(83,.51),(89,0),(96,0)]
keys(jaw,'value',speech)
def trace(n,xz,r,m,depth=.013,taper=None):
 return line(n,[(x,faceY(x,z)-depth,z) for x,z in xz],r,m,taper)
for side in (-1,1):
 x=side*.965
 ball('Ear helix',(x,.002,-.226),(.162,.117,.285),skin)
 ball('Inner ear',(x+side*.05,-.097,-.204),(.085,.032,.17),cheek)
 line('Antihelix',[(x,-.115,-.315),(x+side*.064,-.139,-.172),(x,-.104,-.094)],.028,skin,[.1,.89,.12])
 trace('Nostril',[(side*.08,-.356),(side*.143,-.375),(side*.191,-.358)],.017,shadow,.008,[.1,1,.18])
 # Per-eye lid opening curves and moving iris
 cx=.358*side
 def eyePoint(k,v):
  x=cx+side*k*.198;z=.014*k+v*(max(0,1-k*k)**.68)*(.124 if v>=0 else .078)
  y=faceY(x,z)-.017-.063*(1-k*k)*(1-v*v)
  return (x,y,z)
 eye=grid('Sclera',lambda u,v:eyePoint(side*(2*u-1),2*v-1),32,14,white,1)
 pivot=empty('Blink');pivot.parent=head;eye.parent=pivot
 for j,sign in enumerate([1,-1]):
  pts=[eyePoint(k/6,sign) for k in range(-6,7)]
  line('Eyelid fold',pts,.034 if j==0 else .014,skin,[.2,.65,.9,1,1,1,1,1,1,1,.9,.65,.2]).parent=pivot
  line('Lid margin',[(x,y-.037,z) for x,y,z in pts],.026 if j==0 else .003,hair if j==0 else cheek,[.05,.6,.83,1,1,1,1,1,1,1,.8,.5,.02]).parent=pivot
 aim=empty('Gaze');aim.parent=pivot
 keys(aim,'location',[(1,0),(9,0),(11,.019),(32,.019),(34,-.008),(45,-.008),(48,.029),(77,.029),(80,-.007),(95,0)],0)
 # iris plane follows the local curvature of the sclera
 for size,color,offset in [(.101,hair,.007),(.097,iris,.011),(.078,black,.015)]:
  def disk(u,t):
   dx=cos(u*tau)*size*t-.018*side;z=sin(u*tau)*size*t+.028
   return (cx+dx,faceY(cx+dx,z)-.017-.063*max(0,1-(dx/.198)**2-((z-.014*dx*side/.198)/(.124 if z>0 else .078))**2)-offset,z)
  grid('Iris detail',disk,40,5,color,0,True).parent=aim
 for dx,z,r in [(-.045,.053,.024),(.017,.031,.009)]:
  ball('Eye catchlight',(cx+dx,faceY(cx+dx,z)-.094,z),(r,r*.45,r),white).parent=aim
 keys(pivot,'scale',[(1,1),(23,1),(25,.049),(28,1),(66,1),(68,.044),(71,1),(96,1)],2)
 brow=trace('Expressive brow',[(side*x,z+(.019 if H else .103)) for x,z in [(.131,.184),(.249,.236),(.452,.269),(.608,.232),(.702,.158)]],.07,hair,.043,[.22,1,1,.65,.04])
 keys(brow,'location',[(1,0),(45,0),(55,.065+side*.026),(61,.024),(74,.042-side*.026),(90,0)],2)
# lips and interior
def smile(x):return -.612+.057*(abs(x)/.32)**2
xs=[i*.041 for i in range(-8,9)]
lipcurve=[(x,smile(x)) for x in xs];rad=[max(.01,1-(x/.33)**2) for x in xs]
trace('Upper lip',[(x,z+.024+.01*G(abs(x)-.07,.05)) for x,z in lipcurve],.019,lip,.017,rad)
bottom=trace('Lower lip',[(x,z-.028) for x,z in lipcurve],.029,lip,.017,rad)
keys(bottom,'location',[(f,-v*.087) for f,v in speech],2)
trace('Smile',lipcurve,.014,shadow,.046,rad)
inside=grid('Mouth interior',lambda u,t:((u-.5)*.64,faceY((u-.5)*.64,smile((u-.5)*.64))-.029,smile((u-.5)*.64)-.004*t),32,6,shadow)
inside.shape_key_add(name='Basis');opening=inside.shape_key_add(name='Phoneme')
for k,p in enumerate(opening.data):p.co.z-=.089*(k//33)/6*max(0,1-(p.co.x/.32)**2)
keys(opening,'value',speech)
grin=face.shape_key_add(name='Cheek raise')
for p in grin.data:
 x,y,z=p.co;q=G(abs(x)-.51,.237)*G(z+.314,.152)*clamp(-y*2)
 p.co.z+=q*.052;p.co.y-=q*.059
keys(grin,'value',[(1,.1),(44,0),(54,.72),(62,.35),(73,1),(87,.69),(96,.1)])
teeth=grid('Upper teeth',lambda u,v:((u-.5)*.433,faceY((u-.5)*.433,smile((u-.5)*.433))-.043,smile((u-.5)*.433)-.03*v),28,4,white)
teeth.shape_key_add(name='Basis');closed=teeth.shape_key_add(name='Retract')
for p in closed.data:p.co.y+=.1
keys(closed,'value',[(f,1-clamp(v*2.4)) for f,v in speech])

# Beard contours follow the jaw surface rather than a picture
if H:
 def beard(u,t):
  x=(2*u-1)*.918;a=abs(x)
  hi=-.784+.87*(a/.935)**4+.073*G(a-.346,.124)+.049*G(x,.112)
  lo=-1.074+.73*(a/.926)**2.47
  z=lo+(hi-lo)*t
  return (x,faceY(x,z)-.011-.035*sin(pi*t),z)
 grid('Trimmed beard',beard,112,28,hair,1)
 for i in range(480):
  u=random.uniform(.01,.99);q=random.uniform(.15,1)
  x,y,z=beard(u,q)
  a=beard(u,q+.054);c=beard(u,q-.128)
  line('Beard fibre',[a,(x,y-.007,z),(c[0]*.997,c[1]-.004,c[2])],random.uniform(.0014,.003),random.choice([hair,hair,lock,glint]),[.03,1,.02])
for sign in (-1,1):
 if H:
  trace('Moustache',[(sign*x,z) for x,z in [(.002,-.478),(.122,-.49),(.242,-.516),(.326,-.58),(.351,-.674)]],.058,hair,.04,[.3,1,1,.75,.38])
 else:
  line('Barbers curl',[(sign*.0,-1.099,-.475),(sign*.195,-1.141,-.465),(sign*.439,-1.038,-.473),(sign*.559,-.928,-.493),(sign*.599,-.914,-.521)],.107,hair,[.78,1,1,.92,.17])
  for i in range(0):
   dz=i*.016
   line('Whisker',[(sign*.079,-1.175,-.405-dz),(sign*.266,-1.222,-.425-dz),(sign*.49,-1.073,-.484-dz),(sign*.611,-.944,-.459-dz/2)],.004,lock,[.05,1,.78,.04])
  def glasses(k):
   a=k*tau/32;x=sign*(.358+.31*copysign(abs(cos(a))**.72,cos(a)))
   return (x,-1.114+.113*abs(x)**2,.024+.193*copysign(abs(sin(a))**.76,sin(a)))
  line('Rounded acetate rim',[glasses(k) for k in range(32)],.035,frame,cyclic=True).visible_shadow=False
  line('Hinged temple',[(sign*.725,-1.059,.128),(sign*.888,-.925,.108),(sign*.997,-.274,.021),(sign*1.006,.04,-.069)],.034,frame,[1,1,.75,.55])
  ball('Rivet',(sign*.748,-1.088,.122),(.023,.012,.014),gold)
if not H:line('Bridge',[(-.068,-1.112,.071),(0,-1.14,.103),(.068,-1.112,.071)],.03,frame)
# Scalp with hairline at temples and nape
def scalp(u,v):
 a=u*tau;z0=-.54+1.061*clamp((cos(a)+.42)/1.39)**1.35
 z=z0+(1.186-z0)*v;w,d,y=interp(rows,z)
 return (sin(a)*(w+.027),y-cos(a)*(d+.033),z+.035)
grid('Hairline',scalp,80,32,hair,1,True)
def curl(points,width,color,ru):
 line('Swept lock',points,width,color,ru)
 for i in range(16):
  phi=pi*(i+random.random())/16
  off=V((0,-sin(phi),cos(phi)))
  strand=[V(p)+off*(width*r*1.002) for p,r in zip(points,ru)]
  line('Strand',strand,.0011 if H else .0009,random.choice([glint,lock,lock,hair]),[.05]+[1]*(len(points)-2)+[.02])
for side in [-1,1]:
 for j in range(9):
  t=j/8
  curl([(side*.49,-.65,.78-.22*t),(side*.771,-.59,.784-.511*t),(side*.95,-.32,.702-.63*t),(side*.971,.179,.435-.54*t),(side*.61,.65,.091-.36*t)],(.152 if H else .11),random.choice([lock,hair,hair]),[.08,.73,1,.74,.02])
 line('Sideburn',[(side*.811,-.523,.516),(side*.926,-.304,.105),(side*.912,-.29,-.214)],.074,hair,[1,.9,.08])
for j in range(17):
 t=j/16
 pts=[(.786,-.503+.5*t,.574),(.47,-.76+1.02*t,.914+.18*sin(pi*t)),(-.04,-.887+1.461*t,.863+.324*sin(pi*t)),(-.531,-.825+1.24*t,.747+.287*sin(pi*t)),(-.883,-.39+.71*t,.437)]
 curl(pts,.195 if H else .171,random.choice([hair,hair,lock]),[.08,.94,1,.88,.07])
if H:
 for j in range(9):
  t=j/8
  curl([(.743,-.54,.624),(.331,-.807,.861+.294*t),(-.074,-.951,.762+.395*t),(-.401,-.921,.768+.198*t),(-.681,-.802,.491+.251*t),(-.865,-.561,.401+.012*t)],.128,random.choice([lock,hair]),[.01,.88,1,.88,.63,.03])
 for side in [-1,1]:
  for j in range(4):
   t=j/4
   curl([(side*.28,-.68,.87),(side*.694,-.665,.954-.281*t),(side*.983,-.381,.677-.247*t),(side*.987,-.173,.301-.21*t)],.146,hair,[.17,.97,1,.05])
else:
 curl([(.699,-.57,.66),(.413,-.815,.905),(-.213,-.944,.793),(-.639,-.78,.656),(-.821,-.4,.572)],.151,hair,[.06,.92,1,.9,.03])
for obj in list(s.objects):
 if obj.name.startswith(('Trimmed beard','Beard fibre')):
  keys(obj,'location',[(f,-v*.063) for f,v in speech],2)
 if obj.name.startswith('Barbers curl'):
  keys(obj,'location',[(f,v*.019) for f,v in speech],2)
parent=None
def point(o,target):o.rotation_euler=(V(target)-o.location).to_track_quat('-Z','Y').to_euler()
def light(n,pos,power,size,color):
 d=b.data.lights.new(n,'AREA');d.energy=power;d.shape='DISK';d.size=size;d.color=color
 o=b.data.objects.new(n,d);s.collection.objects.link(o);o.location=pos;point(o,(0,0,1.38))
light('Window',(-2.7,-3.8,4.8),498,2.2,(1,.819,.68))
light('Softbox',(2.8,-2.75,2.4),122,2.7,(.79,.87,1))
light('Hair rim',(1.56,1.5,3.9),720,2,(1,.756,.53))
light('Eye card',(.1,-3,1.8),19,1.83,(1,.856,.741))
back=mat('Studio backdrop','CED1DF',.99)
box('Backdrop',(0,1.1,2),(15,.02,10),back)
box('Ground',(0,0,-.052),(15,15,.1),back)
cam=b.data.objects.new('Portrait camera',b.data.cameras.new('Orthographic'));s.collection.objects.link(cam);s.camera=cam;cam.data.type='ORTHO'
def shot(label,ang,height,scale,w,h):
 cam.location=(sin(ang)*4,-cos(ang)*4,height+.086);point(cam,(0,0,height));cam.data.ortho_scale=scale
 s.render.resolution_x=w;s.render.resolution_y=h;s.render.filepath=out+name+'-'+label+'.png'
 b.ops.render.render(write_still=True)
exec(compile(open(out+'body.py',encoding='utf-8-sig').read(),'body.py','exec'))
import bpy as b
from math import *
from mathutils import Vector,Matrix
s=b.context.scene
r=next(o for o in s.objects if o.type=='ARMATURE')
n=r.name.split()[0]
assert len(r.pose.bones)==15
for o in s.objects:
 if o.name.startswith('Toe'):
  o.location.z-=.009;o.scale.y*=1.046
 if o.name.startswith('Outsole'):
  o.scale.y*=.979;o.scale.z*=.89
 if o.name.startswith('Lace') and n=='Shyamlal':
  o.location.z-=.028
 if o.name.startswith('Pocket piping'):
  for p in o.data.splines[0].bezier_points:p.handle_left_type=p.handle_right_type='VECTOR'
for f in range(1,97):
 s.frame_set(f)
 w=max(0,min(1,(49-f)/6,(f-1)/5))
 a=(f-1)*tau/24
 for i in [-1,1]:
  p=r.pose.bones['Foot'+str(i)]
  R=p.bone.matrix_local.to_3x3()
  rot=p.parent.matrix.to_3x3() @ p.parent.bone.matrix_local.to_3x3().inverted()
  toe=max(0,-i*sin(a))*w
  M=rot.inverted() @ Matrix.Rotation(i*(.15 if n=='Sushil' else .076)*(1-w),3,'Z') @ Matrix.Rotation(.19*toe*cos(a)*i,3,'X')
  p.rotation_euler=(R.inverted()@M@R).to_euler()
  p.keyframe_insert(data_path='rotation_euler',frame=f)
 b.context.view_layer.update()
 root=r.pose.bones['Root']
 root.location.y+=.106-min(p.head.z for p in r.pose.bones if p.name.startswith('Foot'))
 root.keyframe_insert(data_path='location',frame=f)
s.frame_set(1)

shot('face',-.32 if H else -.295,1.625,.503 if H else .527,560,560)


shot('body',-.36 if H else -.03,.939,2.01,480,960)
s.render.filepath='//Preview/'
s.render.use_persistent_data=True;s.render.use_file_extension=True;b.context.preferences.filepaths.save_version=0
b.ops.wm.save_as_mainfile(filepath=out+name+'.blend')
s.cycles.samples=2;s.cycles.max_bounces=2
s.frame_set(72)
shot('expression',-.16 if H else .16,1.61,.545,480,480)
for f in range(1,97,2):
 s.frame_set(f);shot('%03d'%(f//2),-.53 if f<49 else (-.14 if H else .14),.954 if f<49 else 1.255,2.04 if f<49 else 1.78,384,640)







