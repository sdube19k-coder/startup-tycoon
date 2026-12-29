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
b.context.preferences.filepaths.save_version=0
b.ops.wm.save_as_mainfile(filepath=b.data.filepath)
s.render.filepath='//'+n+'-body.png'
b.ops.render.render(write_still=True)
s.cycles.samples=2;s.cycles.max_bounces=1
s.render.resolution_x=384;s.render.resolution_y=640
cam=s.camera
for f in range(1,97,2):
 s.frame_set(f)
 a,h,scale=(-.53,.954,2.04) if f<49 else (-.14,1.255,1.78)
 cam.location=(4*sin(a),-4*cos(a),h+.086)
 cam.rotation_euler=(Vector((0,0,h))-cam.location).to_track_quat('-Z','Y').to_euler()
 cam.data.ortho_scale=scale
 s.render.filepath='//take/'+n+'-%03d.png'%(f//2)
 b.ops.render.render(write_still=True)
