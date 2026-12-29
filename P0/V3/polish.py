import bpy as b
from math import *
from mathutils import Vector
s=b.context.scene
n=b.path.basename(b.data.filepath).split('.')[0]
H=n=='Sushil'
s.frame_set(1)
for o in list(s.objects):
 t=o.name
 if t.startswith('Gaze'):
  o.animation_data_clear()
  for f,x in [(1,0),(9,0),(12,.01),(32,.01),(34,-.005),(45,-.005),(49,.009),(77,.009),(80,-.004),(95,0)]:
   o.location=(x,-abs(x)*1.42,0)
   o.keyframe_insert(data_path='location',frame=f)
 if o.type=='MESH' and t.startswith('Arm') and not t.startswith('Armature'):
  for p in o.data.vertices:
   x,y,z=p.co
   if z>1.088:
    q=1-.47*min(1,(z-1.088)/.044)
    center=(.196 if H else .224)*(1.36-.32*min(1,max(0,(z-1.11)/.26)))*copysign(1,x)
    p.co.x=center+(x-center)*q;p.co.y*=q
 if t.startswith('Trim') and o.type=='CURVE':
  o.scale.x=.94
 if t.startswith('Barbers curl'):
  pts=o.data.splines[0].bezier_points
  for p,(x,y,z,r) in zip(pts,[(.001,-1.108,-.472,.76),(.198,-1.142,-.462,1.04),(.427,-1.058,-.451,1.13),(.535,-.988,-.468,.78),(.583,-.947,-.473,.03)]):
   p.co=(copysign(x,p.co.x),y,z);p.radius=r
 if t.startswith('Apron stitch'):
  o.hide_render=True;o.hide_set(True)
 if t.startswith('Pocket welt'):o.hide_render=True;o.hide_set(True)
 if t.startswith('Toe'):o.location.z-=.004
 if t.startswith('Upper teeth'):o.location.z+=.009
 if t.startswith('Strand'):o.data.bevel_depth*=1.24
 if t.startswith('Swept lock') and not H:
  for p in o.data.splines[0].bezier_points:
   if abs(p.co.x)>.81 and p.co.z>.4:p.co.z-=.045
s.frame_set(1)
cam=s.camera
def render(label,a,h,scale,w,ht):
 cam.location=(4*sin(a),-4*cos(a),h+.06)
 cam.rotation_euler=(Vector((0,0,h))-cam.location).to_track_quat('-Z','Y').to_euler()
 cam.data.ortho_scale=scale
 s.render.resolution_x=w;s.render.resolution_y=ht
 s.render.filepath='//'+n+'-'+label+'.png'
 b.ops.render.render(write_still=True)
b.context.preferences.filepaths.save_version=0
b.ops.wm.save_as_mainfile(filepath=b.data.filepath)
s.frame_set(72)
render('expression',-.16 if H else .16,1.61,.545,480,480)
s.frame_set(1)
render('face',-.32 if H else -.295,1.602,.469 if H else .527,560,560)
render('body',-.36 if H else -.03,.939,2.01,480,960)
s.cycles.samples=2;s.cycles.max_bounces=2
for f in range(1,97,2):
 s.frame_set(f)
 render('v%03d'%(f//2),-.53 if f<49 else (-.14 if H else .14),.954 if f<49 else 1.255,2.04 if f<49 else 1.78,384,640)
