import bpy as b
s=b.context.scene
r=next(o for o in s.objects if o.type=='ARMATURE')
assert r.animation_data.action and len(r.pose.bones)==15
for f in (1,7,13,19,25,31,37,43,49,66,85,96):
 s.frame_set(f)
 h=min(p.head.z for p in r.pose.bones if p.name.startswith('Foot'))
 assert abs(h-.106)<.002,(f,h)
print('Verified',r.name,len(r.pose.bones),s.frame_end)
