parent=None
A=b.data.armatures.new(name);rig=b.data.objects.new(name+' Performance',A);s.collection.objects.link(rig)
b.context.view_layer.objects.active=rig;rig.select_set(True);b.ops.object.mode_set(mode='EDIT')
def bone(n,a,c,p=None):
 d=A.edit_bones.new(n);d.head=a;d.tail=c
 if p:d.parent=A.edit_bones[p]
bone('Root',(0,0,.78),(0,0,.9))
bone('Chest',(0,0,.9),(0,0,1.46),'Root')
bone('Look',(0,0,1.46),(0,0,1.82),'Chest')
W=.209 if H else .249
for i in [-1,1]:
 k=str(i);x=i*.104;u=i*W
 bone('Hip'+k,(x,0,.88),(x,-.021,.49),'Root')
 bone('Knee'+k,(x,-.021,.49),(x,0,.11),'Hip'+k)
 bone('Foot'+k,(x,0,.11),(x,-.16,.06),'Knee'+k)
 bone('Arm'+k,(u,0,1.37),(u*1.36,0,1.11),'Chest')
 bone('Elbow'+k,(u*1.36,0,1.11),(u*1.36,-.044,.84),'Arm'+k)
b.ops.object.mode_set(mode='OBJECT')
def bind(n,o=None):
 o=o or empty(n+' wardrobe');b.context.view_layer.update();w=o.matrix_world.copy();o.parent=rig;o.parent_type='BONE';o.parent_bone=n;o.matrix_world=w;return o
bind('Look',head)
def tube(n,R,m,start=0,pleat=.002):
 def pt(u,v):
  z=R[0][0]+v*(R[-1][0]-R[0][0]);x,y,r,d=interp(R,z);a=start+u*(tau-2*start);f=pleat*sin(76*z+2*sin(a*2))*sin(pi*v)**.6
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
T=[(.891,0,0,W*.98,.15),(.924,0,0,W,.152),(1.05,0,0,W*.957,.149),(1.267,0,0,W,.158),(1.375,0,0,W,.14),(1.421,0,0,W*.845,.119),(1.461,0,0,.085,.085),(1.466,0,0,.015,.015)]
tube('Undershirt' if H else 'Shirt',T,tee if H else base)
if H:
 tube('Zip jacket',[(z,x,y,r+.018,d+.018) for z,x,y,r,d in T],base,.373,.005)
 box('Day pack',(0,.188,1.16),(.405,.203,.538),bag,.078)
 box('Outer pouch',(0,.285,1.092),(.338,.089,.249),cloth,.038)
 line('Hood',[(-.09,-.133,1.36),(-.149,-.05,1.447),(0,.142,1.439),(.149,-.05,1.447),(.09,-.133,1.36)],.067,base,[.15,.91,1,.91,.15])
else:
 def apron(u,v):
  z=.679+.636*v;x=(2*u-1)*(.276-.119*clamp((z-1.062)*4))
  return x,-.184+.062*(x/.277)**2+.004*sin(21*x+5*v),z
 grid('Apron',apron,44,34,dark,1).modifiers.new('Hide','SOLIDIFY').thickness=.009
 box('Pen pocket',(.065,-.186,1.197),(.12,.012,.11),dark)
 line('Pen',[(.066,-.199,1.225),(.066,-.199,1.274)],.007,gold)
 for j in range(15):
  z=.873+j*.039;_,_,r,d=interp(T,z)
  line('Plaid weft',[(r*1.012*sin(a*.17),-d*1.024*cos(a*.17),z) for a in range(37)],.002,check)
 for j in range(32):
  a=tau*j/32
  line('Plaid warp',[(r*1.015*sin(a),-d*1.03*cos(a),z) for z,_,_,r,d in T],.002,check)
parent=bind('Root')
ball('Seat',(0,0,.866),(.216,.145,.124),cloth)
for i in [-1,1]:
 k=str(i);x=i*.104;u=i*W
 parent=None
 L=[(.085,.066),(.129,.091),(.187,.076),(.364,.088),(.485,.082),(.573,.095),(.789,.109),(.956,.102)]
 bend(tube('Trouser leg',[(z,x,-.021*G(z-.49,.13),r,r*1.19) for z,r in L],cloth,0,.005 if H else .0015),'Hip'+k,'Knee'+k,.49)
 parent=bind('Hip'+k)
 if H:
  box('Cargo pocket',(x*1.82,-.044,.643),(.069,.142,.172),cloth,.018)
  box('Flap',(x*1.92,-.044,.709),(.062,.157,.058),bag)
 parent=bind('Foot'+k)
 box('Outsole',(x,-.049,.034),(.169,.3,.06),sole,.028)
 ball('Toe',(x,-.058,.079),(.089,.151,.064),tee if H else shoe)
 ball('Heel',(x,.005,.101),(.082,.081,.073),shoe)
 for j in range(4):
  y=-.126+.02*j
  line('Lace',[(x-.048,y,.116),(x,y,.137),(x+.048,y,.116)],.004,shoe if H else bag)
 parent=None
 R=[(.858,.046),(.946,.056),(1.069,.072),(1.126,.07),(1.314,.084),(1.377,.075),(1.417,.043),(1.426,.002)]
 bend(tube('Arm',[(z,u*(1.36-.32*clamp((z-1.11)/.26)),min(0,(z-1.11)*.16),r,r*1.09) for z,r in R],skin),'Arm'+k,'Elbow'+k,1.11)
 cut=.991 if H else 1.07
 S=[(cut,.068),(cut+.046,.076),(1.16,.084),(1.36,.094),(1.384,.081),(1.425,.055),(1.44,.002)]
 bend(tube('Sleeve',[(z,u*(1.36-.32*clamp((z-1.11)/.26)),min(0,(z-1.11)*.16),r,r*1.17) for z,r in S],base,0,.004),'Arm'+k,'Elbow'+k,1.11)
 parent=bind('Elbow'+k);h=u*1.36
 ball('Folded cuff',(h,(cut-1.11)*.16,cut),(.079,.089,.047),dark if H else tee)
 ball('Palm',(h,-.047,.833),(.047,.056,.078),skin)
 for j in range(4):
  y=-.084+.024*j
  line('Finger',[(h,y,.824),(h+.008*i,y,.773),(h-.011*i,y,.737+.007*abs(j-1))],.014,skin,[1,1,.74])
  ball('Tip',(h-.011*i,y,.737+.007*abs(j-1)),(.011,.011,.012),skin)
 ball('Thumb',(h-i*.024,-.091,.818),(.022,.022,.043),skin,(0,.44*i,0))
 parent=bind('Chest')
 if H:
  P=[(i*(r+.02)*.362,-(d+.021)*.933,z) for z,_,_,r,d in T]
  line('Zip',P,.004,steel)
  line('Cord',[(i*.101,-.147,1.398),(i*.119,-.158,1.314),(i*.114,-.162,1.223)],.004,tee)
  ball('Stopper',(i*.114,-.162,1.223),(.006,.006,.013),steel)
  line('Pocket opening',[(i*.179,-.117,1.032),(i*.121,-.153,.904)],.008,dark)
 else:
  box('Utility pocket',(i*.114,-.187,.919),(.194,.014,.148),dark)
  line('Pocket piping',[(i*.024,-.197,.992),(i*.024,-.197,.858),(i*.204,-.197,.858),(i*.204,-.197,.992)],.002,seam)
  ball('Rivet',(i*.129,-.197,1.299),(.011,.006,.011),gold)
  parent=bind('Arm'+k)
  for j in range(8):
   z=1.119+.035*j;r=interp(S,z)[0];c=u*(1.36-.32*clamp((z-1.11)/.26))
   line('Sleeve checks',[(c+(r+.004)*sin(a*.2),-(r*1.17+.004)*cos(a*.2),z) for a in range(32)],.002,check)
  for a in range(14):
   line('Sleeve checks',[(u*(1.36-.32*clamp((z-1.11)/.26))+(r+.005)*sin(a*.45),-(r*1.17+.006)*cos(a*.45),z) for z,r in S[1:]],.002,check)
  parent=bind('Chest')
 line('Shoulder strap',[(i*.175,.163,1.045),(i*.179,.113,1.418),(i*.152,0,1.444),(i*.151,-.185,1.37),(i*(.153 if H else .129),-.187,1.3)]+([(i*.18,-.139,1.174),(i*.22,.078,1.052)] if H else []),.026 if H else .019,bag if H else dark)
for i in [-1,1]:
 if H:
  box('Strap buckle',(i*.155,-.212,1.305),(.054,.012,.034),steel,.005)
  box('Webbing',(i*.155,-.22,1.305),(.045,.01,.017),bag,.003)
  line('Hem',[(i*.081,-.165,.91),(i*.173,-.12,.91),(i*.223,0,.91)],.012,dark)
  line('Hood binding',[(i*.094,-.176,1.305),(i*.132,-.152,1.411),(i*.126,-.076,1.486),(i*.097,.069,1.48)],.017,dark)
 else:
  mesh('Collar',[(i*x,y,z) for x,y,z in [(.002,-.174,1.375),(.082,-.152,1.43),(.119,-.157,1.381),(.105,-.064,1.48),(.065,-.051,1.505)]],[(0,1,4),(1,2,3,4)],tee).modifiers.new('Fold','SOLIDIFY').thickness=.009
  line('Binding',[(i*.071,-.064,1.5),(i*.044,-.123,1.44),(0,-.174,1.374)],.006,tee)
  line('Trim',[(i*.008,-.19,.698),(i*.13,-.172,.698),(i*.265,-.13,.698)],.002,seam)
parent=None
def pose(n,x=0,y=0,z=0):
 p=rig.pose.bones[n];p.rotation_mode='XYZ';p.rotation_euler=(x,y,z);p.keyframe_insert(data_path='rotation_euler',frame=f)
for f in range(1,97):
 a=(f-1)*tau/24;w=clamp((49-f)/6)*clamp((f-1)/5);g=G(f-68,11)
 root=rig.pose.bones['Root'];root.location=(.023*sin(a)*w,-.051*(cos(a)*w)**2-.005*w-.004,0);root.keyframe_insert(data_path='location',frame=f)
 pose('Chest',.04*w+.044*g,.085*w*cos(a)+.121*g,.023*w*sin(a))
 pose('Look',.035*w*sin(2*a)+.125*G(f-58,3)-.041*g,-.09*w*cos(a)-.19*g,.063*g)
 for i in [-1,1]:
  k=str(i);c=i*cos(a)*w;l=max(0,-i*sin(a))*w;d=g if i==1 else 0
  pose('Hip'+k,-.36*c-.34*l)
  pose('Knee'+k,.73*l+.07*w)
  pose('Foot'+k,.36*c-.39*l-.07*w)
  pose('Arm'+k,.27*c-.17*d,0,-i*.143*d)
  pose('Elbow'+k,-.07-.16*w-.08*c-1.49*d)
s.timeline_markers.new('Walk in place',frame=1);s.timeline_markers.new('Greeting',frame=49)


