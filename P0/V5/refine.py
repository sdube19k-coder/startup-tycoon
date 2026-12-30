import bpy as b,math,random
from math import sin,cos,exp,copysign
from mathutils import Vector
s=b.context.scene
n=b.path.basename(b.data.filepath).split('.')[0]
hero=n=='Sushil'
s.frame_set(1)
rng=random.Random(542)
def sat(t):return min(1,max(0,t))
def bell(t):return exp(-t*t)
for o in list(s.objects):
 t=o.name
 if t.startswith('Head • local'):
  o.scale.x*=.956 if hero else .995
  o.scale.z*=1.041 if hero else 1.023
 if t.startswith('Neck') and hero:o.scale.x*=.9
 if t.startswith('Head • cheeks'):
  for p in o.data.color_attributes['Pigment'].data:
   r,g,a,w=p.color;p.color=(r*.96,g*.92,a*.85,w)
  for v in o.data.vertices:
   x,y,z=v.co
   if y<-.25:
    front=sat((-y-.25)*2)
    v.co.y-=(.037 if hero else .083)*bell(x/.205)*bell((z+.31)/.14)*front
    v.co.y-=(.023 if hero else .055)*bell((abs(x)-.57)/.21)*bell((z+.34)/.24)*front
 if t.startswith('Expressive brow'):
  o.data.bevel_depth*=.82 if hero else .93
  for p in o.data.splines[0].bezier_points:p.co.z-=.026 if hero else .01
 if t.startswith('Moustache'):
  o.data.bevel_depth*=.85
  for j,p in enumerate(o.data.splines[0].bezier_points):
   p.co.z+=.014*j;p.co.y-=.017
   if j==4:p.radius=.09
 if t.startswith('Barbers curl'):
  o.data.bevel_depth*=1.07
  for p,(x,y,z,r) in zip(o.data.splines[0].bezier_points,[(.001,-1.144,-.438,.63),(.177,-1.16,-.437,.93),(.36,-1.085,-.434,1.05),(.492,-1.024,-.424,.89),(.558,-.952,-.392,.06)]):
   p.co=(copysign(x,p.co.x),y,z);p.radius=r
 if t.startswith(('Upper lip','Lower lip','Smile')) and hero:o.data.bevel_depth*=.75
 if t.startswith(('Strand','Swept lock')):
  for p in o.data.splines[0].bezier_points:
   x,y,z=p.co
   v=sat((z-.39)*3)
   p.co.z+=v*(.038*sin(8*x+3*y)+.032 if hero else .049-.035*x)
   p.co.x+=v*(.035*sin(4*z+2*x) if hero else -.035)
  if t.startswith('Strand'):o.data.bevel_depth*=rng.uniform(.52,.97)
 if t.startswith(('Arm','Sleeve','Trouser leg','Zip jacket','Shirt','Undershirt','Apron')) and o.type=='MESH':
  for v in o.data.vertices:
   x,y,z=v.co
   if t.startswith(('Arm','Sleeve')):
    c=copysign((.196 if hero else .224)*(1.36-.32*sat((z-1.11)/.26)),x)
    amount=sat((z-1.06)/.12)
    v.co.x-=(x-c)*.12*amount
    v.co.y*=1-.07*amount
    v.co.z-=(.092 if t.startswith("Arm") else .042)*sat((z-1.25)/.16)*sat((abs(x)-.12)/.16)
   if t.startswith(('Shirt','Zip jacket','Undershirt')):
    v.co.z-=.024*sat((z-1.27)/.14)*sat((abs(x)-.09)/.12)
    v.co.x*=1-.025*bell((z-1.085)/.2)
    if hero and t.startswith('Zip jacket'):v.co.x*=1+.18*sat((z-1.17)/.24)*bell(x/.11)
   if t.startswith('Trouser leg'):
    v.co.x-=(x-copysign(.104,x))*(.08 if hero else .03)
    if hero:v.co.y+=.005*sin(78*z+16*x)*bell((z-.23)/.08)
   if t.startswith('Apron'):
    v.co.y+=.005*sin(x*74+z*5)*bell((z-.751)/.13)
    v.co.z+=.02*sat((abs(x)-.194)/.06)**2*sat((.732-z)/.05)
 if t.startswith('Shoulder strap'):
  for p in o.data.splines[0].bezier_points:p.co.z-=.024*sat((p.co.z-1.32)/.1)
 if t.startswith('Hood'):o.data.bevel_depth*=.83
 if t.startswith('Pen.') or t=='Pen':
  for k in range(2):
   pen=o.copy();pen.data=o.data.copy();s.collection.objects.link(pen)
   pen.location.x-=(k+1)*.022;pen.location.z+=.015-.009*k
   pen.data.materials.clear();pen.data.materials.append(b.data.materials['Espresso'] if k==0 else b.data.materials['Hair glints'])
 if t.startswith('Toe') and hero:o.scale.z*=.9
 if t.startswith('Red panel'):o.data.bevel_depth*=1.22
for m in b.data.materials:
 if not m.use_nodes:continue
 for shader in m.node_tree.nodes:
  if shader.type=='BSDF_PRINCIPLED' and m.name.startswith(('Espresso','Chestnut','Hair glints')):
   shader.inputs['Specular IOR Level'].default_value=.23
   shader.inputs['Roughness'].default_value=.46
s.frame_set(1)
s.cycles.samples=12
s.render.use_persistent_data=True
b.context.preferences.filepaths.save_version=0
b.ops.wm.save_as_mainfile(filepath=b.path.abspath('//../V5/'+n+'.blend'))
cam=s.camera
def render(label,a,h,scale,w,ht):
 cam.location=(4*sin(a),-4*cos(a),h+.06)
 cam.rotation_euler=(Vector((0,0,h))-cam.location).to_track_quat('-Z','Y').to_euler()
 cam.data.ortho_scale=scale
 s.render.resolution_x=w;s.render.resolution_y=ht
 s.render.filepath='//'+n+'-'+label+'.png'
 b.ops.render.render(write_still=True)
render('face',-.32 if hero else -.295,1.617,.49 if hero else .547,560,560)
render('body',-.36 if hero else -.03,.939,2.01,480,960)
s.frame_set(72)
render('expression',-.16 if hero else .16,1.61,.545,480,480)
