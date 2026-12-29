parent=None
A=b.data.armatures.new(name);rig=b.data.objects.new(name+' Performance',A);s.collection.objects.link(rig)
b.context.view_layer.objects.active=rig;rig.select_set(True);b.ops.object.mode_set(mode='EDIT')
def bone(n,a,c,p=None):
 d=A.edit_bones.new(n);d.head=a;d.tail=c
 if p:d.parent=A.edit_bones[p]
bone('Root',(0,0,.78),(0,0,.9))
bone('Chest',(0,0,.9),(0,0,1.46),'Root')
bone('Look',(0,0,1.46),(0,0,1.82),'Chest')
W=.196 if H else .224
for i in [-1,1]:
 k=str(i);x=i*.104;u=i*W
 bone('Hip'+k,(x,0,.88),(x,-.021,.49),'Root')
 bone('Knee'+k,(x,-.021,.49),(x,0,.11),'Hip'+k)
 bone('Foot'+k,(x,0,.11),(x,-.16,.06),'Knee'+k)
 bone('Arm'+k,(u,0,1.37),(u*1.36,0,1.11),'Chest')
 bone('Elbow'+k,(u*1.36,0,1.11),(u*1.36,-.044,.84),'Arm'+k)
 bone('Wrist'+k,(u*1.36,-.044,.858),(u*1.36,-.047,.743),'Elbow'+k)
b.ops.object.mode_set(mode='OBJECT')
def bind(n,o=None):
 o=o or empty(n+' wardrobe');b.context.view_layer.update();w=o.matrix_world.copy();o.parent=rig;o.parent_type='BONE';o.parent_bone=n;o.matrix_world=w;return o
bind('Look',head)
def tube(n,R,m,start=0,pleat=.002):
 def pt(u,v):
  z=R[0][0]+v*(R[-1][0]-R[0][0]);x,y,r,d=interp(R,z);a=start+u*(tau-2*start);f=pleat*sin(91*z+2.2*sin(a*2+6*z)+1.3*cos(28*z+a))*sin(pi*v)**.44*(.84+.46*sin(z*23+a))
  return x+(r+f)*sin(a),y-(d+f)*cos(a),z
 o=grid(n,pt,48,64,m,1,not start)
 if start:o.modifiers.new('Lining','SOLIDIFY').thickness=.005
 return o
def bend(o,n,m,z):
 a=o.vertex_groups.new(name=n);c=o.vertex_groups.new(name=m)
 for v in o.data.vertices:
  f=clamp(.5+(v.co.z-z)*6);a.add([v.index],f,'REPLACE');c.add([v.index],1-f,'REPLACE')
 o.modifiers.new('Skin','ARMATURE').object=rig
parent=bind('Chest')
ball('Neck',(0,0,1.505),(.072,.077,.12),skin)
T=[(.92,0,0,W*.98,.15),(.948,0,0,W,.152),(1.05,0,0,W*.936,.149),(1.267,0,0,W,.158),(1.375,0,0,W,.14),(1.421,0,0,W*.845,.119),(1.461,0,0,.085,.085),(1.466,0,0,.015,.015)]
tube('Undershirt' if H else 'Shirt',T,tee if H else base)
if H:
 tube('Zip jacket',[(z,x,y,r+.018,d+.018) for z,x,y,r,d in T],base,.373,.005)
 box('Day pack',(0,.188,1.16),(.405,.203,.538),bag,.078)
 box('Outer pouch',(0,.285,1.092),(.338,.089,.249),cloth,.038)
 line('Hood',[(-.09,-.133,1.36),(-.149,-.05,1.447),(0,.142,1.439),(.149,-.05,1.447),(.09,-.133,1.36)],.067,base,[.15,.91,1,.91,.15])
else:
 def apron(u,v):
  z=.679+.636*v;x=(2*u-1)*(.254-.099*clamp((z-1.062)*4))
  return x,-.184+.062*(x/.277)**2+.004*sin(21*x+5*v),z
 grid('Apron',apron,44,34,dark,1).modifiers.new('Hide','SOLIDIFY').thickness=.009
 box('Pen pocket',(.015,-.186,1.193),(.202,.012,.13),dark)
 line('Pen',[(.066,-.199,1.215),(.066,-.199,1.274)],.007,gold)
 nt=base.node_tree
 def node(t):return nt.nodes.new('ShaderNode'+t)
 def mathnode(op,a,b):
  n=node('Math');n.operation=op;nt.links.new(a,n.inputs[0])
  if isinstance(b,float):n.inputs[1].default_value=b
  else:nt.links.new(b,n.inputs[1])
  return n.outputs[0]
 sep=node('SeparateXYZ');nt.links.new(node('TexCoord').outputs['Object'],sep.inputs[0])
 stripes=[]
 for j in (0,2):
  wave=mathnode('MULTIPLY',sep.outputs[j],137.)
  stripes.append(mathnode('GREATER_THAN',mathnode('COSINE',wave,0.),.951))
 mix=node('MixRGB');mix.inputs[1].default_value=col('F3E2D9');mix.inputs[2].default_value=col('946D67')
 nt.links.new(mathnode('MAXIMUM',*stripes),mix.inputs[0]);nt.links.new(mix.outputs[0],nt.nodes['Principled BSDF'].inputs['Base Color'])
parent=bind('Root')
ball('Seat',(0,0,.866),(.218,.145,.12),cloth)
for i in [-1,1]:
 k=str(i);x=i*.104;u=i*W
 parent=None
 L=[(.084,.074),(.114,.08),(.146,.096),(.19,.084),(.364,.088),(.485,.082),(.573,.095),(.789,.109),(.956,.102)]
 bend(tube('Trouser leg',[(z,x,-.021*G(z-.49,.13),r,r*1.19) for z,r in L],cloth,0,.005 if H else .0015),'Hip'+k,'Knee'+k,.49)
 parent=bind('Hip'+k)
 if H:
  box('Cargo pocket',(x*1.82,-.044,.643),(.069,.142,.172),cloth,.018)
  box('Flap',(x*1.92,-.044,.709),(.062,.157,.058),bag)
 parent=bind('Foot'+k)
 box('Outsole',(x,-.049,.034),(.181,.318,.055),sole,.028)
 ball('Toe',(x,-.058,.079),(.091,.152,.071),tee if H else shoe)
 ball('Heel',(x,.005,.101),(.082,.081,.073),shoe)
 if H:
  for side in [-1,1]:
   line('Red panel',[(x+side*.065,-.152,.076),(x+side*.087,-.103,.083),(x+side*.092,-.038,.087),(x+side*.078,.031,.115)],.018,shoe,[.04,.76,1,.34])
   for j in range(3):
    y=-.101+j*.024
    line('Leather stripes',[(x+side*.09,y,.069),(x+side*.084,y-.019,.112),(x+side*.06,y-.025,.135)],.006,tee)
  ball('Tongue',(x,-.078,.135),(.051,.061,.032),shoe)
 for j in range(4):
  y=-.126+.02*j
  line('Lace',[(x-.048,y,.137),(x,y,.165),(x+.048,y,.137)],.005,tee if H else bag)
 parent=None
 R=[(.853,.041),(.946,.05),(1.069,.067),(1.126,.07),(1.314,.084),(1.377,.075),(1.417,.043),(1.426,.002)]
 bend(tube('Arm',[(z,u*(1.36-.32*clamp((z-1.11)/.26)),min(0,(z-1.11)*.16),r,r*1.09) for z,r in R],skin),'Arm'+k,'Elbow'+k,1.11)
 cut=1.055 if H else 1.084
 S=[(cut,.073),(cut+.032,.082),(1.16,.084),(1.304,.087),(1.384,.081),(1.425,.055),(1.44,.002)]
 bend(tube('Sleeve',[(z,u*(1.36-.32*clamp((z-1.11)/.26)),min(0,(z-1.11)*.16),r,r*1.17) for z,r in S],base,0,.008 if H else .002),'Arm'+k,'Elbow'+k,1.11)
 parent=bind('Elbow'+k);h=u*1.36
 ball('Folded cuff',(h,(cut-1.11)*.16,cut),(.079,.089,.047),dark if H else tee)
 parent=bind('Wrist'+k)
 ball('Palm',(h,-.047,.833),(.045,.057,.069),skin)
 for j in range(4):
  y=-.084+.024*j
  basehand=parent
  knuckle=empty('Finger control');knuckle.parent=basehand;knuckle.location=(h,y,.805)
  parent=knuckle
  keys(knuckle,'rotation_euler',[(1,.11*i),(22,.24*i),(46,.13*i),(61,-.119*i),(73,-.21*i),(86,.15*i),(96,.11*i)],1)
  keys(knuckle,'rotation_euler',[(1,0),(49,0),(65,(j-1.5)*.116),(84,0)],0)
  line('Finger',[(0,0,.013),(.004*i,0,-.034),(-.017*i,0,-.077+.007*abs(j-1))],.014,skin,[1,1,.74])
  ball('Tip',(-.017*i,0,-.077+.007*abs(j-1)),(.011,.011,.012),skin)
  parent=basehand
 ball('Thumb',(h-i*.024,-.095,.814),(.021,.021,.05),skin,(0,.44*i,0))
 parent=bind('Chest')
 if H:
  P=[(i*(r+.02)*.362,-(d+.021)*.933,z) for z,_,_,r,d in T]
  line('Zip',P,.004,steel)
  line('Cord',[(i*.101,-.147,1.398),(i*.119,-.158,1.314),(i*.114,-.162,1.223)],.004,tee)
  ball('Stopper',(i*.114,-.162,1.223),(.006,.006,.013),steel)
  for j in range(31):
   z=.925+.014*j
   _,_,r,d0=interp(T,z)
   box('Teeth',(i*(r+.02)*.362,-(d0+.025)*.933,z),(.01,.004,.006),steel,.001)
  for j in range(2):
   line('Pocket welt',[(i*(.179-.012*j),-.126,1.032),(i*(.121-.012*j),-.167,.943)],.003,seam)
  line('Pocket opening',[(i*.179,-.117,1.032),(i*.121,-.156,.937)],.008,dark)
 else:
  line('Apron stitch',[(i*.148,-.176,1.299),(i*.191,-.16,1.197),(i*.242,-.139,1.063),(i*.245,-.145,.711)],.0015,seam)
  line('Welt',[(i*.028,-.197,.987),(i*.117,-.2,.984),(i*.2,-.197,.987)],.009,bag)
  box('Utility pocket',(i*.114,-.187,.919),(.194,.014,.148),dark)
  line('Pocket piping',[(i*.024,-.197,.992),(i*.024,-.197,.875),(i*.043,-.197,.852),(i*.18,-.197,.852),(i*.204,-.197,.875),(i*.204,-.197,.992)],.002,seam)
  ball('Rivet',(i*.129,-.197,1.299),(.011,.006,.011),gold)

 line('Shoulder strap',[(i*.175,.163,1.045),(i*.179,.113,1.418),(i*.152,0,1.444),(i*.151,-.185,1.37),(i*(.153 if H else .129),-.187,1.3)]+([(i*.18,-.139,1.174),(i*.22,.078,1.052)] if H else []),.026 if H else .019,bag if H else dark)
for i in [-1,1]:
 if H:
  box('Strap buckle',(i*.155,-.212,1.305),(.054,.012,.034),steel,.005)
  box('Webbing',(i*.155,-.22,1.305),(.045,.01,.017),bag,.003)
  line('Hem',[(i*.081,-.165,.929),(i*.173,-.12,.929),(i*.213,0,.929)],.012,dark)
  line('Hood binding',[(i*.094,-.176,1.305),(i*.132,-.152,1.411),(i*.126,-.076,1.486),(i*.097,.069,1.48)],.017,dark)
 else:
  mesh('Collar',[(i*x,y,z) for x,y,z in [(.002,-.174,1.375),(.082,-.152,1.43),(.119,-.157,1.381),(.105,-.064,1.48),(.065,-.051,1.505)]],[(0,1,4),(1,2,3,4)],tee).modifiers.new('Fold','SOLIDIFY').thickness=.009
  line('Binding',[(i*.071,-.064,1.5),(i*.044,-.123,1.44),(0,-.174,1.374)],.006,tee)
  line('Trim',[(i*.0,-.197,.698),(i*.13,-.172,.698),(i*.265,-.145,.698)],.002,seam)
parent=None
def pose(n,x=0,y=0,z=0):
 p=rig.pose.bones[n];p.rotation_mode='XYZ';p.rotation_euler=(x,y,z);p.keyframe_insert(data_path='rotation_euler',frame=f)
for f in range(1,97):
 a=(f-1)*tau/24;w=clamp((49-f)/6)*clamp((f-1)/5);g=G(f-(66 if H else 71),11 if H else 13)
 root=rig.pose.bones['Root'];root.location=(.026*sin(a)*w+.013*G(f-73,14),-.051*(cos(a)*w)**2-.005*w-.004,0);root.keyframe_insert(data_path='location',frame=f)
 pose('Chest',.047*w+.051*g+.011*sin(f*.19),.097*w*cos(a-.24)+.121*g,.023*w*sin(a))
 pose('Look',.035*w*sin(2*a)+.104*G(f-58,3)+.062*G(f-80,3)-.041*g,-.09*w*cos(a)-(.16 if H else -.13)*g,.063*g)
 for i in [-1,1]:
  k=str(i);c=i*cos(a)*w;l=max(0,-i*sin(a))*w;d=g if i==(1 if H else -1) else .18*G(f-79,7)
  pose('Hip'+k,-.36*c-.34*l,0,-i*(.122 if H else .028)*(1-w))
  pose('Knee'+k,.73*l+.07*w)
  pose('Foot'+k,.36*c-.39*l-.07*w+.135*l*sin(a*2),i*.055*(1-w),i*(.073 if H else .028)*(1-w))
  pose('Arm'+k,.245*c-.176*d+.04*(1-w),-.18*d*i,-i*(.116*d+.012))
  pose('Elbow'+k,-.127-.15*w-.095*c-1.11*d+.18*G(f-62,5)*d-.12*G(f-79,6))
  pose('Wrist'+k,.084+.124*w*sin(a+.53)*i-.186*d+.174*G(f-74,5),-.29*i-.91*d*i,.12*i*d)
s.timeline_markers.new('Walk in place',frame=1);s.timeline_markers.new('Greeting',frame=49)




if not H:
 for o in list(s.objects):
  if o.name.startswith('Trim') or o.name=='Apron':
   o.shape_key_add(name='Basis')
   key=o.shape_key_add(name='Stride clearance')
   for p in key.data:
    p.co.y-=.102*max(0,min(1,(.852-p.co.z)/.16))**1.6
   for f in range(1,50):
    key.value=min(1,(f-1)/4,(49-f)/5)*(.72+.28*cos((f-1)*tau/24)**2)
    key.keyframe_insert(data_path='value',frame=f)


