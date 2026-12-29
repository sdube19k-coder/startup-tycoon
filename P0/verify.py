import bpy as b
s=b.context.scene
r=next(o for o in s.objects if o.type=='ARMATURE')
assert len(r.pose.bones)==13 and r.animation_data.action
print('Bones',len(r.pose.bones),'Objects',len(s.objects),'Timeline',s.frame_end)
for f in (1,7,13,19,25,31,37,43,49,67):
 s.frame_set(f)
 print(f,[round((r.matrix_world@p.head).z,3) for p in r.pose.bones if p.name.startswith('Foot')])
n=r.name.split()[0]
cam=s.camera
cam.location.z+=.692
cam.location.x*=1.18 if n=='Sushil' else 9.3
cam.rotation_euler=(__import__('mathutils').Vector((0,0,1.609))-cam.location).to_track_quat('-Z','Y').to_euler()
cam.data.ortho_scale=.523
s.render.resolution_x=s.render.resolution_y=560
s.frame_set(1)
s.render.filepath='//'+n+'-face.png'
b.ops.render.render(write_still=True)
