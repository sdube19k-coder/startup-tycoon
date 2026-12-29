using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using static Model;

// Facial contours are modeled in head-local space. Facial landmarks are measured
// from the individual portrait UV regions, with the chin at zero.
public sealed class Portrait {
 const int S=64,R=60;
 readonly Mesh surface;
 readonly Vector3[] rest,posed,blink,brow,jaw,smile;
 readonly int identity;
 readonly MeshRenderer faceRenderer;
 readonly MaterialPropertyBlock facialPose=new();

 static float G(float x,float radius)=>Exp(-x*x/(radius*radius));
 static float Profile(float t,float[] keys){
  float s=t*(keys.Length-1);int k=Min(keys.Length-2,(int)s);float f=s-k;
  float a=keys[Max(k-1,0)],b=keys[k],c=keys[k+1],d=keys[Min(keys.Length-1,k+2)];
  return b+.5f*f*(c-a+f*(2*a-5*b+4*c-d+f*(3*(b-c)+d-a)));
 }
 public Portrait(Transform head,int id,float width,string tex,Rect crop){
  identity=id;
  bool female=id is 1 or 3 or 6 or 10 or 12;
  float eye=.56f,mouth=.252f;
  var sheet=Resources.Load<Texture2D>(tex);
  float halfWidth=id is 7 or 5?148:id==-1?129:id==0?136:134;
  if(tex!="PortraitAtlas")halfWidth=id switch{2=>26,4=>27,6=>23,11=>46,14=>46,_=>40};
  int count=(R+1)*(S+1);
  rest=new Vector3[count];posed=new Vector3[count];blink=new Vector3[count];brow=new Vector3[count];jaw=new Vector3[count];smile=new Vector3[count];
  var uv=new Vector2[count];var landmarks=new Vector2[count];var weights=new float[count];var tris=new List<int>();
  float[] outline={.055f,.596f,.802f,.924f,.996f,1,.992f,.958f,.849f,.598f,.008f};
  for(int j=0;j<=R;j++)for(int i=0;i<=S;i++){
   int k=j*(S+1)+i;float t=j/(float)R,a=2*PI*(i/(float)S-.5f);
   float x=Sin(a),z=Cos(a),u=Abs(x),r=Profile(t,outline);
   float front=SmoothStep(0,1,InverseLerp(.06f,.71f,z));
   float eyeBand=G(u-.398f,.249f);
   float relief=.032f*G(x,.167f)*G(t-.443f,.068f)+.016f*G(x,.128f)*G(t-.517f,.157f);
   relief+=.008f*G(u-.147f,.077f)*G(t-.429f,.04f);
   relief+=.009f*G(u-.51f,.26f)*G(t-.405f,.118f);
   relief+=eyeBand*(.008f*G(t-eye-.097f,.047f)-.008f*G(t-eye,.058f));
   relief+=.012f*G(x,.41f)*G(t-mouth,.092f)+.017f*G(x,.49f)*G(t-.115f,.117f);
   rest[k]=new(x*r*width*.5f,.441f*t-.016f,-.026f-.183f*r*z-relief*front);
   float aspect=Lerp(.855f,1,SmoothStep(0,1,InverseLerp(.24f,.55f,t)));
   float pixelY=t<mouth?Lerp(crop.height,crop.width,t/mouth):t<eye?Lerp(crop.width,crop.y,(t-mouth)/(eye-mouth)):crop.y-(t-eye)*(tex=="PortraitAtlas"?370:(crop.height-crop.y)*1.93f);
   aspect*=Lerp(.32f,1,SmoothStep(0,1,InverseLerp(0,.235f,t)));
   uv[k]=new((crop.x+x*aspect*halfWidth)/sheet.width,1-pixelY/sheet.height);
   weights[k]=front*SmoothStep(0,1,InverseLerp(.415f,.713f,z+.35f*SmoothStep(0,1,InverseLerp(.29f,.56f,t))));
   landmarks[k]=new(x,z>0?t-mouth:1);
   float lid=Clamp01((.298f-Abs(u-.41f))/.086f)*front;
   float delta=t-eye;
   blink[k]=Vector3.down*(delta*.441f*.935f*lid*Clamp01((.099f-Abs(delta))/.042f));
   brow[k]=Vector3.up*(.012f*eyeBand*G(delta-.112f,.058f)*front);
   jaw[k]=new(0,-.024f*Clamp01((mouth+.036f-t)/.077f)*front*G(x,.46f),.002f*front*G(t-.15f,.1f));
   smile[k]=new(x*.013f,.01f*G(u-.3f,.12f),0);smile[k]*=front*G(t-mouth,.077f);
   if(i>0&&j>0)tris.AddRange(new[]{k-S-2,k-1,k,k-S-2,k,k-S-1});
  }
  var obj=Shape(head,"Facial rig",Vector3.zero,Vector3.one,id==-1?"56342A":female?"F4A46F":"E79561",rest,new Vector3[count],uv,tris.ToArray(),tex,weights);
  surface=obj.GetComponent<MeshFilter>().sharedMesh;surface.MarkDynamic();surface.RecalculateNormals();
  surface.uv2=landmarks;faceRenderer=obj.GetComponent<MeshRenderer>();
 }
 public void Animate(float t,bool speak){
  float time=t+identity*.467f;
  float shut=G(Repeat(time+1.73f,3.46f)-1.73f,.079f);
  float open=speak?.78f*Pow(.5f+.5f*Sin(t*18+Sin(t*7)),.81f)*SmoothStep(0,1,Clamp01(.72f+Sin(t*3))):0;
  float lift=(speak?.54f:.16f)*Sin(time*4.6f);
  float grin=.45f+.42f*Sin(time*2.4f);
  for(int k=0;k<rest.Length;k++)posed[k]=rest[k]+blink[k]*shut+brow[k]*lift+jaw[k]*open+smile[k]*grin;
  surface.vertices=posed;
  facialPose.SetFloat("_Vowel",open);
  faceRenderer.SetPropertyBlock(facialPose);
 }
}
