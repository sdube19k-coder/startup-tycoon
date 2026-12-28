using UnityEngine;
using static UnityEngine.Mathf;
using static Model;

public sealed partial class Citizen {
 Portrait portrait;
 public void Expression(float t,bool speaking)=>portrait.Animate(t,speaking);

 // A tapered section swept along a quadratic curve. Used for hair, piping and seams.
 static void Sweep(Transform p,Vector3 a,Vector3 b,Vector3 c,float width,string color,float end=.18f){
  const int N=16,M=8;
  var v=new Vector3[(N+1)*M];var n=new Vector3[v.Length];var tri=new int[N*M*6];
  Vector3 guide=Abs(Vector3.Dot((c-a).normalized,Vector3.forward))>.86f?Vector3.up:Vector3.forward;
  for(int i=0;i<=N;i++){
   float t=i/(float)N;
   Vector3 point=(1-t)*(1-t)*a+2*(1-t)*t*b+t*t*c;
   var axis=Vector3.Lerp(b-a,c-b,t).normalized;
   var side=Vector3.Cross(guide,axis).normalized;
   var normal=Vector3.Cross(axis,side);
   float radius=width*Lerp(end,1,Pow(Max(0,Sin(t*PI)),.625f));
   for(int j=0;j<M;j++){
    int k=i*M+j;float theta=j*(2*PI/M);
    n[k]=side*Cos(theta)+normal*Sin(theta);
    v[k]=point+radius*n[k];
    if(i==N)continue;
    int q=i*M+(j+1)%M;
    tri[6*k]=k;tri[6*k+1]=q;tri[6*k+2]=q+M;
    tri[6*k+3]=k;tri[6*k+4]=q+M;tri[6*k+5]=k+M;
   }
  }
  Shape(p,"Contour",Vector3.zero,Vector3.one,color,v,n,new Vector2[v.Length],tri);
 }
 void Groom(int id,bool woman){
  var g=Node(head,"Sculpted hair");
  hairTip=Node(head,"Hair spring",0,.307f,.02f);
  if(id!=0&&id!=5)g.SetParent(hairTip,true);

  if(id==0||id==5){
   for(int j=0;j<3;j++)Sweep(g,new(-.18f,.366f+.02f*j,-.108f),new(0,.294f+.036f*j,-.30f),new(.18f,.36f+.021f*j,-.108f),.011f,id==0?"DB8311":"EEE0CD");
   if(id==0){O(g,0,.412f,-.214f,.092f,.075f,.014f,"332529");O(g,0,.412f,-.222f,.045f,.043f,.01f,"FFC622");}
  }else{
   Coiffure(g,id,woman);
  }
  for(int s=-1;s<=1;s+=2){
   if(woman)O(g,s*.187f,.122f,-.039f,.029f,.039f,.024f,"F9BE4C");
   if(id is 3 or 7 or 10)Sweep(g,new(s*.143f,.23f,-.156f),new(s*.204f,.237f,-.08f),new(s*.195f,.214f,.023f),.007f,"22161A",.95f);
  }
  if(id==12){
   for(int sign=-1;sign<=1;sign+=2){
    O(g,sign*.101f,.434f,-.123f,.194f,.109f,.051f,"DFA54E");
    O(g,sign*.101f,.435f,-.131f,.181f,.093f,.058f,"241F36");
    Sweep(g,new(sign*.18f,.43f,-.123f),new(sign*.226f,.407f,-.034f),new(sign*.193f,.359f,.032f),.009f,"DB9D57");
   }
   B(g,0,.446f,-.142f,.066f,.014f,.013f,"E4AA55");
  }
  if(id==5)for(int j=0;j<3;j++)O(g,0,.372f+.031f*j,-.024f,.475f-.012f*j,.118f,.438f,"F3DEC6").localEulerAngles=new(0,0,11-j*5);
  Batch(g);
 }
 void Dress(Transform chest,int id,float width,string shirt,bool large){
  var detail=Node(chest,"Garment construction");
  float d=large?.211f:.166f;
  for(int side=-1;side<=1;side+=2){
   float sign=side;
   if(id is -1 or 0){
    Sweep(detail,new(sign*.157f,.229f,-.114f),new(sign*.21f,.676f,-.176f),new(sign*.151f,.573f,.116f),.031f,"35282A",.71f);
    Sweep(detail,new(sign*.165f,.338f,-.15f),new(sign*.183f,.588f,-.171f),new(sign*.154f,.627f,.058f),.003f,"AC7F61");

    Sweep(detail,new(sign*.203f,.539f,.009f),new(sign*.125f,.74f,.085f),new(sign*.056f,.563f,-.128f),.052f,id==0?"322729":"95211C");
    B(detail,sign*.168f,.414f,-.158f,.055f,.046f,.017f,"827B70");
    B(detail,sign*.168f,.414f,-.169f,.039f,.024f,.009f,"281F21");

   }
   if(id==7||id==1){

    Sweep(detail,new(sign*width*.302f,-.103f,-d+.048f),new(sign*width*.316f,.219f,-d+.041f),new(sign*width*.242f,.378f,-d+.016f),.0036f,"CF9565",1);
   }

   int i=side<0?0:1;
   var sleeve=Node(upper[i],"Folded sleeve");
   for(int k=0;k<3;k++){
    float y=-.225f-k*.029f;
    O(sleeve,0,y,0,.163f-k*.003f,.058f,.171f-k*.002f,k==1&&id==-1?"8F211F":shirt).localEulerAngles=new(5*k,0,side*5);
   }

   Batch(sleeve);
   if(id==-1||id==7||id==1){
    O(lower[i],0,-.012f,0,.145f,.091f,.153f,shirt);
    if(i==0){O(lower[i],0,-.188f,0,.123f,.044f,.128f,"312425");O(lower[i],-.064f,-.188f,0,.021f,.055f,.052f,"BAA081");}
   }
   if(id==-1||id==0){
    B(thigh[i],sign*.091f,-.18f,0,.041f,.144f,.142f,"453B35");
    B(thigh[i],sign*.113f,-.136f,0,.016f,.051f,.151f,"564B40");
    for(int k=0;k<3;k++)B(foot[i],0,.054f-k*.007f,-.076f-.021f*k,.114f,.012f,.01f,"FFEDCE");
   }
  }
  if(id==7||id==1){
   B(detail,0,.099f,-d,.211f,.148f,.019f,"6D3B27");
   B(detail,0,.164f,-d-.015f,.221f,.019f,.015f,"935037");
   for(int i=0;i<14;i++)B(detail,-.096f+i*.0148f,.161f,-d-.024f,.008f,.003f,.005f,"E6B37A");
   for(int j=0;j<2;j++)B(detail,.045f+j*.032f,.198f,-d,.019f,.066f,.014f,j==0?"E4C286":"447EA2");
  }
  if(id==12){
   Sweep(detail,new(.164f,.51f,-.08f),new(.294f,.357f,-.034f),new(.244f,.072f,-.098f),.013f,"7B421F",.95f);
   B(detail,.238f,.084f,-.154f,.163f,.066f,.067f,"884423");
   B(detail,.243f,.067f,-.19f,.035f,.036f,.012f,"ECB156");
  }
  if(id==3||id==10){
   for(int s=-1;s<=1;s+=2)Sweep(detail,new(s*.066f,.577f,-.124f),new(s*.063f,.41f,-.177f),new(0,.304f,-.179f),.006f,"1A427E",1);
   B(detail,0,.237f,-.178f,.078f,.109f,.013f,"FFF5E0");
   B(detail,0,.269f,-.186f,.069f,.019f,.008f,"204273");
   B(detail,0,.234f,-.186f,.051f,.007f,.006f,"817E75");
  }
  Batch(detail);
 }
}


