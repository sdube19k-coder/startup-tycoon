import bpy as b
from math import *
s=b.context.scene
s.frame_set(1)
for o in list(s.objects):
 if o.name.startswith('Trim') or o.name=='Apron':
  o.shape_key_add(name='Basis')
  key=o.shape_key_add(name='Stride clearance')
  for p in key.data:
   p.co.y-=.102*max(0,min(1,(.852-p.co.z)/.16))**1.6
  for f in range(1,50):
   key.value=min(1,(f-1)/4,(49-f)/5)*(.72+.28*cos((f-1)*tau/24)**2)
   key.keyframe_insert(data_path='value',frame=f)
s.frame_set(1)
b.context.preferences.filepaths.save_version=0
b.ops.wm.save_as_mainfile(filepath=b.data.filepath)
s.cycles.samples=1;s.cycles.max_bounces=1
cam=s.camera
from mathutils import Vector
cam.location=(4*sin(-.41),-4*cos(-.41),1.05)
cam.rotation_euler=(Vector((0,0,.964))-cam.location).to_track_quat('-Z','Y').to_euler()
cam.data.ortho_scale=2.04
s.render.resolution_x=288;s.render.resolution_y=512
for f in range(1,49,2):
 s.frame_set(f);s.render.filepath='//Shyamlal-%03d.png'%(f//2);b.ops.render.render(write_still=True)
