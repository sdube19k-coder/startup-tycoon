using UnityEngine;
using static UnityEngine.Mathf;
using static Model;
public sealed partial class Workplace{
 void FinishRoom(){
  var t=shell;
  if(kind is 2 or 4 or 5 or 8 or 12){
   for(int j=-1;j<=1;j+=2)for(int i=0;i<34;i++)
    B(t,1.89f*j,.035f,-4.54f+i*.261f,.13f,.02f,.267f,i%2==0?"FBC635":"233547");
  }else{
   for(int j=-1;j<=1;j+=2){
    B(t,2.81f*j,.041f,0,1.91f,.025f,6.42f,wood);
    B(t,2.81f*j,.057f,0,1.85f,.019f,6.33f,kind==1?"AC4D32":accent);
    for(int l=0;l<19;l++)B(t,2.81f*j,.072f,-3.08f+l*.341f,1.68f,.01f,.026f,gold);
   }
  }
  if(kind==1||kind==10||kind==6){
   for(int j=-1;j<=1;j+=2){
    var bench=Node(t,"Window seat",j*2.34f,0,-3.85f);
    B(bench,0,.269f,0,1.33f,.43f,.69f,wood);
    B(bench,0,.515f,0,1.37f,.14f,.68f,accent);
    B(bench,0,.883f,-.34f,1.38f,.86f,.144f,accent);
    for(int i=-1;i<=1;i+=2)O(bench,.387f*i,.82f,-.17f,.48f,.54f,.21f,i<0?gold:ivory);
   }
  }
  for(int side=-1;side<=1;side+=2){
   var p=Node(t,"Pinboard",side*3.924f,1.91f,0);p.localEulerAngles=new(0,side*90,0);
   B(p,0,0,0,1.88f,1.04f,.098f,wood);B(p,0,0,-.061f,1.74f,.938f,.056f,ivory);
   for(int i=0;i<6;i++)B(p,-.67f+i*.261f,.12f*Cos(i*4),-.101f,.22f,.36f,.04f,i%2==0?accent:gold).localEulerAngles=new(0,0,Sin(i)*13);
  }
 }
 bool Special(Transform t,int i){
  if((kind==11||kind==9)&&i==3){
   B(t,0,1.136f,.164f,1.91f,2.24f,.721f,metal);
   for(int j=0;j<7;j++){
    B(t,0,.273f+j*.29f,-.214f,1.72f,.242f,.083f,"48617C");
    for(int k=0;k<4;k++)B(t,-.675f+.16f*k,.273f+j*.29f,-.27f,.072f,.047f,.064f,k==0?"FFA039":"59FDC6");
    for(int k=0;k<6;k++)B(t,.112f+.123f*k,.273f+j*.29f,-.27f,.044f,.137f,.064f,metal);
   }
   return true;
  }
  if(kind==11&&i==0||kind==15&&i==2){
   B(t,0,.5f,.1f,.46f,1,.5f,metal);
   B(t,0,1,.1f,2.01f,.092f,1.2f,oak);
   for(int j=-1;j<=1;j+=2){
    B(t,j*.52f,1.061f,0,.54f,.018f,.39f,ivory).localEulerAngles=new(0,j*15,0);
    B(t,j*.52f,1.09f,.05f,.36f,.015f,.13f,accent);Cup(t,j*.73f,1.05f,.46f,ivory);
   }
   return true;
  }
  if(kind==13&&i==0||kind==15&&i==3){
   Counter(t);
   for(int j=0;j<5;j++){
    float x=(j-2)*.313f;B(t,x,1.19f,0,.245f,.29f,.443f,"60AE72");
    B(t,x,1.19f,0,.09f,.302f,.456f,ivory);
   }
   B(t,0,1.59f,.41f,1.93f,.09f,.18f,gold);return true;
  }
  if(kind==4&&i>=2){
   B(t,0,.5f,0,2,.91f,.83f,metal);
   for(int j=-5;j<=5;j++)O(t,j*.18f,.962f,0,.167f,.152f,.885f,"A7B6C0");
   for(int j=-1;j<=1;j+=2)B(t,0,1.019f,.46f*j,2,.123f,.086f,gold);
   Crate(t,.166f,1.045f,0,.49f);
   return true;
  }
  if(kind==2&&i==2){
   B(t,0,.474f,0,2.48f,.86f,1.29f,ivory);B(t,-.86f,.835f,0,.756f,.654f,1.25f,accent);
   B(t,-1.263f,.92f,0,.051f,.315f,1.15f,glass);B(t,-.86f,1.21f,0,.793f,.124f,1.31f,accent);
   for(int a=-1;a<=1;a+=2)for(int b=-1;b<=1;b+=2)O(t,a*.796f,.282f,.64f*b,.52f,.54f,.187f,metal);
   B(t,.392f,.92f,0,1.39f,.059f,1.19f,oak);for(int a=-1;a<=1;a+=2)Crate(t,.39f+.34f*a,.96f,0,.56f);
   return true;
  }
  if(kind==7&&i==1){
   for(int j=-1;j<=1;j+=2){
    B(t,0,.633f,j*.264f,1.94f,.086f,.087f,metal);
    for(int k=-1;k<=1;k+=2){
     B(t,k*.61f,.33f,j*.264f,.078f,.616f,.081f,metal);
     O(t,k*.765f,.67f,j*.264f,.148f,.575f,.575f,j==1?accent:gold);
    }
   }return true;
  }
  return false;
 }
}
