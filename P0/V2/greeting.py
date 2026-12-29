import bpy as b
from mathutils import Vector
s=b.context.scene
n=b.path.basename(b.data.filepath).split('.')[0]
if n=='Shyamlal':assert 'Stride clearance' in b.data.objects['Apron'].data.shape_keys.key_blocks
s.cycles.samples=2;s.cycles.max_bounces=2
cam=s.camera
cam.location=(-.75,-3.9,1.373)
cam.rotation_euler=(Vector((.055,0,1.287))-cam.location).to_track_quat('-Z','Y').to_euler()
cam.data.ortho_scale=1.69
s.render.resolution_x=288;s.render.resolution_y=512
for f in range(49,97,2):
 s.frame_set(f);s.render.filepath='//'+n+'-%03d.png'%(f//2);b.ops.render.render(write_still=True)
