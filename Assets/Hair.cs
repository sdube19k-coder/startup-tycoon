using UnityEngine;
using static UnityEngine.Mathf;
using static Model;
public sealed partial class Citizen {
 // Elliptical sections, using a transported tangent frame so curls cannot flip.
 static void Lock(Transform parent, Vector3 a,Vector3 b,Vector3 c,Vector3 end,float radius,string tint,float seed){
  const int U=12,V=20;
  var points=new Vector3[(V+1)*(U+1)];var normals=new Vector3[points.Length];
  var uv=new Vector2[points.Length];var indices=new int[U*V*6];
  Vector3 previous=Vector3.forward;
  for(int j=0;j<=V;j++){
   float t=j/(float)V,s=1-t;
   var pos=s*s*s*a+3*s*s*t*b+3*s*t*t*c+t*t*t*end;
   var tangent=(s*s*(b-a)+2*t*s*(c-b)+t*t*(end-c)).normalized;
   if(Abs(Vector3.Dot(previous,tangent))>.999f)previous=Vector3.up;
   Vector3 axis=Vector3.Cross(previous,tangent).normalized;
   previous=Vector3.Cross(tangent,axis).normalized;
   float r=radius*(.02f+.99f*Pow(Max(0,Sin(PI*Pow(t,.81f))),.65f));
   for(int i=0;i<=U;i++){
    int k=j*(U+1)+i;
    float phi=i*2*PI/U+.16f*Sin(5*t+seed);
    var normal=Cos(phi)*axis+Sin(phi)*previous;
    points[k]=pos+r*(Cos(phi)*axis+Sin(phi)*previous*.76f);
    normals[k]=(normal+.32f*Cos(PI*(1-t))*tangent).normalized;
    uv[k]=new(3+i/(float)U,t+seed);
    if(j==V||i==U)continue;
    int w=(j*U+i)*6;
    indices[w]=k;indices[w+1]=k+1;indices[w+2]=k+U+1;
    indices[w+3]=k+1;indices[w+4]=k+U+2;indices[w+5]=k+U+1;
   }
  }
  Shape(parent,"Wave",Vector3.zero,Vector3.one,tint,points,normals,uv,indices);
 }
 void Coiffure(Transform g,int id,bool woman){
  bool hero=id==-1;
  for(int j=0;j<17;j++){
   float t=j/16f;
   string color=j%3==0?"392325":j%3==1?"2D1A1B":"322021";
   var a=new Vector3(.135f-t*.074f,.335f+t*.054f,-.129f+t*.169f);
   var b=new Vector3(.056f+t*.107f,.451f+t*.061f,-.223f+.29f*t);
   var c=new Vector3(-.099f-.152f*t,.402f+.111f*t,-.217f+.255f*t);
   var end=new Vector3(-.193f,.245f+.025f*t,-.059f+.201f*t);
   if(hero){
    b.y+=.079f+.038f*Sin(5*t);c.y+=.012f+.024f*Cos(6*t);
    c.x+=.085f*(1-t);c.z-=.048f*(1-t);
    end.y+=.052f;
   }
   Lock(g,a,b,c,end,.042f+.02f*Sin(PI*t),color,j*.41f);
  }
  if(hero)for(int j=0;j<6;j++){
   float t=j/6f;
   Lock(g,new(.12f,.353f,-.126f),new(.046f,.628f-t*.104f,-.236f),new(-.112f,.248f+t*.12f,-.293f),new(-.155f,.389f,-.128f),.028f,"301D1C",t);
  }
  for(int j=0;j<9;j++){
   float t=j/9f;
   Lock(g,new(.096f,.345f+t*.05f,-.161f),new(.213f,.429f+t*.068f,-.192f+t*.13f),new(.224f,.199f+t*.193f,-.08f+t*.151f),new(.168f,.196f+t*.047f,.109f),.029f,"2B1A1A",t);
  }
  for(int side=-1;side<=1;side+=2)for(int j=0;j<10;j++){
   float t=j/10f;
   Lock(g,new(side*.145f,.38f-t*.109f,-.106f),new(side*.259f,.419f-t*.199f,.042f),new(side*.173f,.405f-t*.27f,.214f),new(0,.346f-t*.2f,.227f),.031f,j%2==0?"2D1A1B":"382224",t);
   if(woman&&id==12)Lock(g,new(side*.144f,.31f,-.084f+t*.18f),new(side*.31f,.171f,-.045f+t*.276f),new(side*.13f,-.017f,-.077f+t*.311f),new(side*(.236f-.15f*t),-.137f,.024f+t*.176f),.043f,"382020",t);
  }
  if(id==1)for(int i=0;i<3;i++)Sweep(g,new(-.198f,.228f,-.067f+i*.014f),new(0,.782f,-.06f+i*.021f),new(.2f,.23f,-.035f),.017f,"D33030");
 }
}
