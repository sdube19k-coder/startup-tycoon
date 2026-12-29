import bpy as b, math, sys
from mathutils import Vector
from math import sin,cos,copysign
s=b.context.scene
s.frame_set(1)
n=b.path.basename(b.data.filepath).split('.')[0]
H=n=='Sushil'
for o in list(s.objects):
 t=o.name
 if t.startswith('Head • local'):
  o.scale.x*=1.03 if H else 1.065
 if t.startswith('Blink'):
  for f,v in [(1,.90),(22,.90),(23,.74),(25,.045),(26,.11),(29,.92),(46,.88),(53,1),(64,.94),(66,.79),(68,.04),(69,.08),(72,.8),(81,.91),(96,.9)]:
   o.scale.z=v;o.keyframe_insert(data_path='scale',index=2,frame=f)
 if t.startswith('Expressive brow'):
  o.data.bevel_depth*=.82
  for p in o.data.splines[0].bezier_points:
   p.co.z-=.018 if H else .046
 if t.startswith('Barbers curl'):
  for p,(x,y,z,r) in zip(o.data.splines[0].bezier_points,[(.001,-1.117,-.45,.56),(.178,-1.15,-.46,.92),(.35,-1.085,-.456,1.02),(.486,-.998,-.43,.72),(.55,-.949,-.378,.045)]):
   p.co=(copysign(x,p.co.x),y,z);p.radius=r
 if t.startswith('Moustache'):
  for j,p in enumerate(o.data.splines[0].bezier_points):
   p.co.z+=.018+.011*j;p.radius*=.87
 if t.startswith('Swept lock') or t.startswith('Strand'):
  for p in o.data.splines[0].bezier_points:
   x,y,z=p.co
   if z>.46:
    p.co.z+=(z-.46)*(.11 if H else .045)
    p.co.x+=.035*sin(z*9+x*3)*min(1,(z-.46)*3)
  if t.startswith('Strand'):o.data.bevel_depth*=1.65
 if t.startswith('Gaze'):
  for f,x,z in [(1,.001,-.004),(9,.001,-.004),(12,.012,.006),(24,.012,.006),(27,-.007,-.009),(47,-.007,-.009),(50,.006,.004),(72,.006,.004),(75,.014,-.009),(90,.014,-.009),(96,.001,-.004)]:
   o.location=(x,-abs(x)*1.35,z);o.keyframe_insert(data_path='location',frame=f)
 if t.startswith('Upper lip') or t.startswith('Lower lip'):o.data.bevel_depth*=.86
 if t.startswith('Eye catchlight'):o.scale*=.83
s.frame_set(1)
s.cycles.samples=8
s.render.use_persistent_data=True
b.context.preferences.filepaths.save_version=0
b.ops.wm.save_as_mainfile(filepath=b.path.abspath('//../V4/'+n+'.blend'))
cam=s.camera
def render(label,a,h,scale,w,ht):
 cam.location=(4*sin(a),-4*cos(a),h+.06)
 cam.rotation_euler=(Vector((0,0,h))-cam.location).to_track_quat('-Z','Y').to_euler()
 cam.data.ortho_scale=scale
 s.render.resolution_x=w;s.render.resolution_y=ht
 s.render.filepath='//'+n+'-'+label+'.png'
 b.ops.render.render(write_still=True)
render('face',-.32 if H else -.295,1.612,.49 if H else .547,560,560)
render('body',-.36 if H else -.03,.939,2.01,480,960)
s.frame_set(72)
render('expression',-.16 if H else .16,1.61,.545,480,480)
