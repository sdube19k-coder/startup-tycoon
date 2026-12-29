using UnityEngine;
using System;
using static Model;
using static UnityEngine.Mathf;

public sealed partial class Citizen {
 Transform spine,ribcage,neck,hemBone,hairTip;
 Transform[] wrists=new Transform[2],collars=new Transform[2],toes=new Transform[2];
 Transform[,] digits=new Transform[2,5],tips=new Transform[2,5];
 float offset,gesture,breath;
 public void CheckRig(){
  var draws=root.GetComponentsInChildren<SkinnedMeshRenderer>(true);
  int mixed=0;
  foreach(var part in draws){
   var data=part.sharedMesh;
   if(part.bones.Length!=data.bindposes.Length)throw new Exception("Bind pose count mismatch");
   foreach(var weight in data.boneWeights){
    if(Abs(weight.weight0+weight.weight1-1)>.0001f||weight.boneIndex0>=part.bones.Length||weight.boneIndex1>=part.bones.Length)
     throw new Exception("Skin weight invalid");
    if(weight.weight1>.001f)mixed++;
   }
  }
  if(draws.Length<18||mixed<500)throw new Exception("Missing deformation weights");
  Debug.Log(root.name+" rig OK, weighted sections "+draws.Length+", blended vertices "+mixed);
 }
 static BoneWeight Pair(int a,int b,float f){
  float t=SmoothStep(0,1,Clamp01(f));
  return new BoneWeight{boneIndex0=t<.5f?a:b,boneIndex1=t<.5f?b:a,weight0=Max(t,1-t),weight1=Min(t,1-t)};
 }
 // Bind in model space so movable bones never inherit the renderer's dimensions.
 void Bind(Transform part,Transform[] bones,Func<Vector3,BoneWeight> assign){
  var filter=part.GetComponent<MeshFilter>();var draw=part.GetComponent<MeshRenderer>();
  Mesh mesh=filter.sharedMesh;
  var inv=root.worldToLocalMatrix*part.localToWorldMatrix;
  var vertices=mesh.vertices;var normals=mesh.normals;
  var weights=new BoneWeight[vertices.Length];
  var normalMatrix=inv.inverse.transpose;
  for(int j=0;j<vertices.Length;j++){
   vertices[j]=inv.MultiplyPoint3x4(vertices[j]);
   normals[j]=normalMatrix.MultiplyVector(normals[j]).normalized;
   weights[j]=assign(vertices[j]);
  }
  var bind=new Matrix4x4[bones.Length];
  for(int j=0;j<bones.Length;j++)bind[j]=bones[j].worldToLocalMatrix*root.localToWorldMatrix;
  mesh.vertices=vertices;mesh.normals=normals;mesh.bindposes=bind;mesh.boneWeights=weights;mesh.RecalculateBounds();
  var skin=Node(root,"Skin "+part.name).gameObject.AddComponent<SkinnedMeshRenderer>();
  skin.sharedMaterial=draw.sharedMaterial;skin.bones=bones;skin.rootBone=body;skin.sharedMesh=mesh;
  skin.quality=SkinQuality.Bone2;skin.localBounds=new Bounds(Vector3.zero,new Vector3(3,4,3));
  draw.enabled=false;UnityEngine.Object.Destroy(draw);UnityEngine.Object.Destroy(filter);
 }
 void Tailor(Transform part){
  Bind(part,new[]{body,spine,ribcage,hemBone},v=>{
   float y=v.y-.8f;
   if(y<0)return Pair(0,3,-y/.156f);
   return y<.23f?Pair(0,1,y/.23f):Pair(1,2,(y-.23f)/.22f);
  });
 }
 void Skeleton(Transform chest,int id){
  offset=(id+1)*1.274f;
  spine=Node(body,"Spine",0,.142f);
  ribcage=Node(spine,"Thorax",0,.24f);
  neck=Node(ribcage,"Cervical",0,.208f);
  hemBone=Node(body,"Garment hem",0,-.008f);
  head.SetParent(neck,true);head.name="Head";
  chest.SetParent(ribcage,true);
  for(int i=0;i<2;i++){
   int side=i*2-1;string suffix=i==0?" R":" L";
   collars[i]=Node(ribcage,"Clavicle"+suffix,.067f*side,.135f);
   upper[i].SetParent(collars[i],true);
   upper[i].name="Upper arm"+suffix;lower[i].name="Forearm"+suffix;
   thigh[i].name="Thigh"+suffix;shin[i].name="Shin"+suffix;foot[i].name="Foot"+suffix;
   wrists[i]=Node(lower[i],"Wrist"+suffix,0,-.203f);
   toes[i]=Node(foot[i],"Toe"+suffix,0,-.018f,-.089f);
   for(int f=0;f<5;f++){
    bool thumb=f==4;
    var d=digits[i,f]=Node(wrists[i],new[]{"Index","Middle","Ring","Little","Thumb"}[f]+suffix,thumb?-side*.044f:0,thumb?-.036f:-.078f,thumb?-.035f:-.042f+f*.028f);
    float len=thumb?.044f:.037f-.003f*Abs(f-1);
    tips[i,f]=Node(d,"Tip",0,-len);
    string tone=id==0?"302930":"EB965E";
    var digit=Form(d,0,-len*1.91f,0,thumb?.041f:.032f,len*2.15f,.032f,tone,new[]{.05f,.75f,.93f,.96f,.98f,.95f,.94f,1,.75f});
    Bind(digit,new[]{d,tips[i,f]},v=>Pair(0,1,(-d.InverseTransformPoint(root.TransformPoint(v)).y/len-.61f)/.8f));
   }
  }
 }
 void Limbs(int i,int id,float width,string shirt,string pants,string skin){
  bool shortSleeve=id is -1 or 1 or 7 or 5 or 10 or 6 or 2 or 4;
  float[] arm={.53f,.65f,.69f,.71f,.74f,.77f,.8f,.82f,.84f,.88f,.86f,.85f,.81f,.86f,.96f,.98f,.95f,.98f,.95f,.96f,.99f,1,.995f,.985f,.963f,.881f,.676f,.05f};
  var sleeve=Form(upper[i],0,-.499f,0,.17f,.584f,.181f,shirt,arm);
  var mesh=sleeve.GetComponent<MeshFilter>().sharedMesh;
  var v=mesh.vertices;var colors=mesh.colors32;var fabric=mesh.uv;
  for(int k=0;k<v.Length;k++){
   float along=.499f-v[k].y*.584f;
   if(along<.02f)v[k].x-=(i*2-1)*.295f*InverseLerp(.02f,-.085f,along);
   float a=Atan2(v[k].z,v[k].x);
   float crease=.025f*Sin(132*along+1.7f*Sin(2*a))+.012f*Cos(a*7+along*23);
   if(id==7&&along<.24f)fabric[k]=new(5+k%29/28f,along);
   if(id==0&&along>.19f&&along<.26f)colors[k]=Tint("292735");
   if(shortSleeve&&along>.28f){colors[k]=Tint(skin);crease=0;}
   v[k].x*=1+crease;v[k].z*=1+crease;
  }
  mesh.vertices=v;mesh.colors32=colors;mesh.uv=fabric;
  Bind(sleeve,new[]{collars[i],upper[i],lower[i],wrists[i]},p=>{
   float d=1.305f-p.y;
   if(d<.065f)return Pair(0,1,(d+.071f)/.136f);
   if(d>.411f)return Pair(2,3,(d-.433f)/.077f);
   return Pair(1,2,(d-.198f)/.146f);
  });
  string hue=id is 0 or 2 or 11?"352D31":skin;
  O(wrists[i],0,-.047f,0,.094f,.128f,.115f,hue);
  float[] outline={.59f,.79f,.81f,.78f,.83f,.78f,.81f,.84f,.87f,.85f,.82f,.79f,.79f,.83f,.84f,.8f,.82f,.84f,.86f,.89f,.93f,.96f,.98f,.99f,1,1,.99f,.9f,.32f};
  var leg=Form(thigh[i],0,-.697f,0,width*.429f,.765f,.227f,pants,outline);
  mesh=leg.GetComponent<MeshFilter>().sharedMesh;v=mesh.vertices;colors=mesh.colors32;
  for(int k=0;k<v.Length;k++){
   float y=v[k].y;float angle=Atan2(v[k].z,v[k].x);
   float f=1+(.017f+.041f*Exp(-Pow((y-.45f)*11,2)))*Sin(96*y+2*Sin(angle*2));
   if((id==7||id==1)&&y>.61f)f*=.866f;
   if(id==10&&y<.69f){colors[k]=Tint(skin);f*=.84f;}
   v[k].z*=f;v[k].x*=f;
  }
  mesh.vertices=v;mesh.colors32=colors;
  Bind(leg,new[]{body,thigh[i],shin[i],foot[i]},p=>{
   float d=.8f-p.y;
   if(d<.127f)return Pair(0,1,(d+.045f)/.172f);
   if(d>.613f)return Pair(2,3,(d-.654f)/.083f);
   return Pair(1,2,(d-.274f)/.174f);
  });
  foreach(var f in foot[i].GetComponentsInChildren<MeshFilter>()){
   Bind(f.transform,new[]{foot[i],toes[i]},p=>Pair(0,1,(-p.z-.062f)/.086f));
  }
 }
 void Secondary(float time,bool talk,bool carrying){
  float t=time+offset,phase=2*PI*cycle;
  float breathe=Sin(2.57f*t),shift=Sin(t*1.25f)*(1-blend);
  gesture=MoveTowards(gesture,talk?1:0,Time.deltaTime*4);
  breath=Lerp(breath,breathe,1-Exp(-Time.deltaTime*10));
  spine.localRotation=Quaternion.Euler(-1.4f*blend+.65f*breath,-6*Sin(phase)*blend,1.75f*shift);
  ribcage.localRotation=Quaternion.Euler(.92f*breath,-5*Sin(phase)*blend+gesture*3*Sin(t*3),-1.1f*shift);
  neck.localRotation=Quaternion.Euler(-1.35f*breath,2*Sin(t*.86f),-shift);
  hemBone.localRotation=Quaternion.Euler(6*blend*Abs(Sin(phase)),0,3*blend*Sin(phase-.43f));
  if(hairTip)hairTip.localRotation=Quaternion.Euler(1.8f*Sin(t*2.6f)+blend*4*Sin(phase*2-.7f),0,1.3f*shift);
  for(int i=0;i<2;i++){
   int side=i*2-1;float a=phase+i*PI;
   float accent=gesture*(i==1?1:.26f)*(.5f+.5f*Sin(time*4.2f));
   collars[i].localRotation=Quaternion.Euler(0,side*3*blend*Cos(a),side*(1.5f*breath+accent*6));
   wrists[i].localRotation=Quaternion.Euler(3+5*Sin(a)*blend,-side*(carrying?9:accent*50),-side*(7+accent*19));
   toes[i].localRotation=Quaternion.Euler(-14*blend*Pow(Max(0,-Cos(a)),8),0,0);
   for(int f=0;f<5;f++){
    float curl=carrying?37:13+f*3+3*Sin(t*2+f*.3f)-accent*12;
    digits[i,f].localRotation=Quaternion.Euler(f==4?26:0,0,-side*(f==4?20:curl));
    tips[i,f].localRotation=Quaternion.Euler(0,0,-side*curl*.83f);
   }
  }
 }
}
