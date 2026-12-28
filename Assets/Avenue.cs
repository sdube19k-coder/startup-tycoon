using UnityEngine;
using static UnityEngine.Mathf;
using static Model;
public sealed partial class District {
 // Folded leaves share a mesh per crown. Positions use a repeatable phyllotactic spiral.
 static void Crown(Transform p,Vector3 origin,Vector3 extent,int count,float leaf){
  var pts=new Vector3[count*5];var normals=new Vector3[pts.Length];var colors=new Color32[pts.Length];var indices=new int[count*12];
  var rand=new System.Random((int)(origin.x*437+origin.z*1331));
  float Next()=>(float)rand.NextDouble();
  int[] face={0,1,4,1,2,4,2,3,4,3,0,4};
  for(int i=0;i<count;i++){
   float y=Next()*1.63f-.63f,a=i*2.399963f,ring=Sqrt(1-y*y);
   Vector3 outwards=new(Cos(a)*ring,y,Sin(a)*ring);
   var at=Vector3.Scale(outwards,extent)*(.78f+.24f*Next()+.089f*Sin(a*5+y*3));
   var tangent=Vector3.Cross(Vector3.up,outwards).normalized;
   float roll=Next()*2-1;
   var length=leaf*(.54f+.74f*Next());
   var axis=(outwards+Vector3.up*(.16f+Next()*.45f)+tangent*roll).normalized;
   var width=Vector3.Cross(axis,Vector3.up+tangent*roll).normalized;
   var normal=Vector3.Cross(width,axis).normalized;
   Color tint=Color.Lerp(Tint("1C6322"),Tint("B3D738"),Clamp01(.18f+y*.43f+.46f*Next()));
   int k=i*5;
   pts[k]=at;pts[k+1]=at+length*(axis*.46f+width*.39f);
   pts[k+2]=at+length*axis;pts[k+3]=at+length*(axis*.46f-width*.39f);
   pts[k+4]=at+length*(axis*.48f+normal*.136f);
   for(int j=0;j<5;j++){
    colors[k+j]=tint*(j==0?.71f:j==2?1.12f:1);
    colors[k+j].a=255;
    normals[k+j]=(normal+outwards*.68f+Vector3.up*.22f+width*((j==1?.42f:j==3?-.42f:0))).normalized;
   }
   for(int j=0;j<12;j++)indices[i*12+j]=k+face[j];
  }
  var t=Shape(p,"Foliage",origin,Vector3.one,"FFFFFF",pts,normals,new Vector2[pts.Length],indices);
  t.GetComponent<MeshFilter>().sharedMesh.colors32=colors;
 }
 void Scooter(float x,float z){
  var p=Node(town,"Delivery scooter",x,.03f,z);p.localEulerAngles=new(0,26,0);
  string gold="FFAD05",rubber="241F27",chrome="CCD5DD";
  foreach(int side in new[]{-1,1}){
   float xx=side*.602f;
   O(p,xx,.242f,0,.504f,.504f,.154f,rubber);
   for(int i=-1;i<=1;i+=2){
    O(p,xx,.242f,.079f*i,.319f,.319f,.032f,chrome);
    O(p,xx,.242f,.096f*i,.219f,.219f,.026f,"545665");
    O(p,xx,.242f,.116f*i,.119f,.119f,.023f,"E6E3CF");
   }
   B(p,.492f,1.13f,.237f*side,.035f,.253f,.031f,chrome).localEulerAngles=new(17*side,0,17);
   O(p,.448f,1.25f,.201f*side,.097f,.151f,.093f,rubber);
   O(p,.427f,1.25f,.201f*side,.093f,.135f,.075f,"AACCEE");
  }
  B(p,0,.278f,0,1.03f,.089f,.361f,gold);
  B(p,.089f,.332f,0,.58f,.027f,.304f,rubber);
  O(p,-.441f,.487f,0,.944f,.439f,.506f,gold);
  O(p,-.389f,.699f,0,.813f,.163f,.43f,rubber);
  O(p,.606f,.447f,0,.594f,.142f,.241f,gold);
  O(p,.48f,.677f,0,.194f,.75f,.416f,gold).localEulerAngles=new(0,0,-11);
  O(p,.482f,1.016f,0,.276f,.24f,.456f,gold);
  O(p,.618f,1.024f,0,.1f,.172f,.172f,"FFFFD5");
  B(p,.423f,1.037f,0,.059f,.068f,.686f,rubber);
  B(p,-.739f,.946f,0,.437f,.448f,.528f,"F69D02");
  B(p,-.739f,1.15f,0,.47f,.061f,.555f,"FFC31A");
  B(p,-.74f,.947f,0,.064f,.461f,.56f,"FFE992");
  B(p,-.87f,.485f,0,.091f,.1f,.274f,"C61B22");
 }
 void Bench(float x,float z){
  var p=Node(town,"Park bench",x,0,z);
  for(int k=0;k<5;k++){
   B(p,0,.5f,k*.122f,2.26f,.074f,.107f,k%2==0?"AD5528":"C96D34");
   if(k<3)B(p,0,.66f+k*.148f,-.065f-k*.03f,2.26f,.121f,.068f,"AD5528");
  }
  foreach(int s in new[]{-1,1}){
   B(p,s*.9f,.54f,-.05f,.081f,1.09f,.091f,"273044");
   B(p,s*.9f,.241f,.436f,.081f,.482f,.091f,"273044");
   B(p,s*.9f,.44f,.205f,.085f,.084f,.585f,"273044");
  }
 }
 Transform water;
 static void WaterSurface(Transform t){
  var mesh=t.GetComponent<MeshFilter>().sharedMesh;
  var uv=mesh.uv;
  for(int k=0;k<uv.Length;k++)uv[k]=new(7+uv[k].x,uv[k].y);
  mesh.uv=uv;
 }
 void Fountain(){
  var p=Node(town,"Fountain square",20.96f,0,-17.26f);
  Form(p,0,0,0,3.39f,.56f,3.39f,"DEB892",new[]{1f,.99f,.908f,.905f,1,.994f,.91f});
  WaterSurface(O(p,0,.487f,0,3.16f,.101f,3.16f,"149AEB"));
  Form(p,0,.46f,0,.71f,1.29f,.71f,"E5D1B5",new[]{1f,.91f,.477f,.265f,.38f,.96f,.74f,.06f});
  water=Node(null,"Fountain jets",20.96f,0,-17.26f);
  for(int j=0;j<10;j++){
   float a=j*PI*.2f;
   for(int i=0;i<16;i++){
    float t=i/16f;
    var drop=O(water,Cos(a)*(.275f+t),1.52f+.68f*t-1.77f*t*t,Sin(a)*(.275f+t),.041f,.083f*Sqrt(1+Pow(.68f-3.54f*t,2)),.042f,i%2==0?"8BE5FC":"D9FCFF");
    drop.localRotation=Quaternion.LookRotation(new Vector3(Cos(a),.68f-3.54f*t,Sin(a)))*Quaternion.Euler(90,0,0);
   }
  }
  Batch(water);
 }
 void Car(float x,float z,string paint){
  var p=Node(town,"Parked compact",x,0,z);
  O(p,0,.23f,0,3.77f,.39f,1.57f,"313641");
  O(p,0,.578f,0,4.08f,.865f,1.78f,paint);
  B(p,0,.54f,0,3.488f,.591f,1.51f,paint);
  O(p,-.216f,.893f,0,2.872f,1.07f,1.55f,"34475D");
  O(p,-.207f,1.332f,0,1.877f,.204f,1.187f,paint);
  for(int s=-1;s<=1;s+=2){
   B(p,-.283f,1.031f,s*.734f,.074f,.478f,.067f,"242F40");
   O(p,.806f,.905f,s*.836f,.241f,.139f,.166f,paint);
   O(p,1.853f,.642f,s*.381f,.181f,.175f,.339f,"FFF6D7");
   O(p,-1.851f,.651f,s*.363f,.183f,.15f,.37f,"C92328");
   for(int j=-1;j<=1;j+=2){
    O(p,1.222f*j,.335f,.761f*s,.671f,.671f,.203f,"171927");
    O(p,1.222f*j,.335f,.86f*s,.462f,.462f,.05f,"BABFCC");
    O(p,1.222f*j,.335f,.89f*s,.242f,.242f,.03f,"475469");
   }
  }
 }
 void Garden(){
  Car(11.93f,-14.98f,"217DCF");Car(25.77f,-14.88f,"E6E9ED");Car(2.06f,-14.91f,"C83433");
  B(town,16,-.023f,-24,50,.046f,3.381f,"6BA636");
  WaterSurface(B(town,16,.015f,-32,60,.041f,13.76f,"147AAE"));
  for(int i=0;i<35;i++){
   B(town,i,.093f,-25.04f,.986f,.201f,.32f,"EEC791");
   B(town,i,.412f,-25.04f,.063f,.77f,.064f,"283949");
  }
  B(town,16,.797f,-25.04f,43,.076f,.076f,"283949");
  B(town,16,.481f,-25.04f,43,.041f,.044f,"344B5D");
  for(int j=0;j<10;j++){
   float x=2+j*3.05f;
   B(town,x,.181f,-22.51f,2.957f,.372f,.696f,"DFAA79");
   B(town,x,.389f,-22.51f,3.014f,.084f,.75f,"F5DAB7");
   for(int k=0;k<5;k++){
    float xx=x-1.217f+.597f*k;
    Crown(town,new(xx,.566f,-22.51f),new(.322f,.201f,.289f),108,.169f);
    for(int n=0;n<3;n++)O(town,xx-.12f+.115f*n,.805f+.039f*Sin(k+n),-22.47f,.125f,.127f,.11f,k%2==0?"EB4772":"FFD02F");
   }
   if(j%2==0)Bench(x,-23.72f);
  }
  for(int j=0;j<28;j++){
   float a=2*PI*j/28;
   var stone=B(town,20.96f+Sin(a)*1.541f,.556f,-17.26f+Cos(a)*1.541f,.342f,.102f,.267f,"FCE3B6");
   stone.localEulerAngles=new(0,a*Rad2Deg,0);
  }
  for(int j=0;j<10;j++){
   if(j==4||j==5||j==6)continue;
   var x=2.05f+j*3.03f;
   B(town,x,.391f,-18.06f,.079f,.815f,.079f,"28374B");
   B(town,x,.714f,-18.06f,.113f,.081f,.113f,"EDAC39");
  }
 }
 void Avenue(){
  Garden();
  Scooter(5.16f,-12.56f);Bench(4.34f,-16.69f);Bench(10.35f,-16.69f);Bench(26.46f,-16.69f);Fountain();
  for(int j=0;j<7;j++)B(town,14.51f+.495f*j,.022f,-13.97f,.335f,.012f,3.47f,"F9F0D6");
  for(int j=0;j<32;j++){
   B(town,j,.048f,-15.965f,.983f,.118f,.256f,"DAC6AE");
   if(j<14||j>17)B(town,j,.057f,-11.915f,.977f,.127f,.238f,"EDD7BB");
  }
  for(int j=0;j<10;j++){
   float x=j*3.25f;
   if(j==5)continue;
   B(town,x,.29f,-11.8f,.105f,.58f,.114f,"333043");
   B(town,x,.524f,-11.8f,.116f,.071f,.126f,"FFCA40");
  }
  for(int j=0;j<8;j++){
   float x=2.17f+j*3.94f;
   if(j==3||j==4)continue;
   B(town,x,.19f,-6.675f,.623f,.38f,.514f,"8B472A");
   Crown(town,new(x,.423f,-6.675f),new(.33f,.283f,.254f),91,.157f);
  }
  for(int j=0;j<10;j++){
   float x=8.41f+(j-4.5f)*.191f;
   for(int k=0;k<3;k++)O(town,x,1.145f+k*.079f,-12.5f+k*.133f,.18f,.169f,.173f,colors[j<3?4:j<6?3:0]);
  }
 }
}
