using UnityEngine;
using static Model;
using static UnityEngine.Mathf;
public sealed partial class Workplace{
 static readonly string[] floors={"","CC854C","6B8091","D8C8B0","82948E","BD9570","E7BBBD","44736F","566677","5B6481","B87D55","AC8563","999688","DFDCDA","CFA267","735243"};
 string FloorColour(int row,int column){
  bool light=(row+column)%2==0;
  return !light?floors[kind]:kind switch{1=>"EEBD85",2=>"768B9B",3=>"F8E9CD",4=>"8CA29E",5=>"D3AA7E",6=>"FDE3D6",7=>"4A827B",8=>"748393",9=>"687696",10=>"D29973",11=>"C6956D",12=>"A4A497",13=>"F4EFE7",14=>"EDC792",_=>"876352"};
 }
 void Shutter(Transform t,float x,int sign){
  B(t,x,1.89f,4.75f,1.92f,3.62f,.15f,metal);
  for(int i=0;i<17;i++)B(t,x,.25f+i*.19f,4.63f,1.68f,.178f,.07f,i%2==0?"788B9B":"687988");
  for(int i=0;i<3;i++)B(t,x+(i-1)*.52f,2.52f,4.55f,.45f,.39f,.06f,glass);
  for(int j=0;j<7;j++)B(t,x+(j-3)*.25f,3.46f,4.54f,.25f,.18f,.06f,j%2==0?gold:metal);
 }
 void SurfaceDetails(Transform t){
  bool plant=kind is 2 or 4 or 5 or 8 or 12;
  for(int i=0;i<4;i++){
   var area=Node(t,"Work zone");area.localPosition=plan.Point(i);area.localEulerAngles=new(0,plan.Heading(i),0);
   if(plant){
    for(int j=-1;j<=1;j+=2){
     B(area,1.26f*j,.036f,0,.064f,.018f,1.75f,gold);
     for(int n=-5;n<6;n++)B(area,n*.216f,.036f,j*.88f,.211f,.017f,.113f,n%2==0?gold:metal);
    }
   }else{
    B(area,0,.032f,0,2.52f,.018f,1.88f,kind==7?"162E3A":gold);
    B(area,0,.046f,0,2.45f,.018f,1.81f,kind==10?"F4DEB3":accent);
    for(int j=-1;j<=1;j+=2)B(area,0,.061f,j*.82f,2.33f,.012f,.028f,ivory);
   }
  }
  if(kind==2||kind==8||kind==12){
   for(int i=0;i<14;i++)B(t,kind==12?-.8f:0,.032f,i*.56f-4.5f,.075f,.012f,.33f,ivory);
   for(int side=-1;side<=1;side+=2)B(t,side*.2f+(kind==12?-.8f:0),.033f,-3,.06f,.016f,.53f,ivory).localEulerAngles=new(0,-side*42,0);
  }
  if(kind is 3 or 6 or 10 or 13 or 15){
   var rug=Node(t,"Inlaid medallion",kind==3?.25f:0,.025f,kind==15?1:0);
   for(int j=0;j<3;j++)O(rug,0,.013f*j,0,2.79f-.15f*j,.023f,2.79f-.15f*j,j==1?gold:accent);
   for(int i=0;i<8;i++){float a=i*PI/4;B(rug,Sin(a)*.82f,.05f,Cos(a)*.82f,.18f,.01f,.18f,gold).localEulerAngles=new(0,45,0);}
  }
  if(kind==7){
   for(int i=-2;i<=2;i++)B(t,0,.06f,i*.55f-2.65f,1.2f,.025f,.063f,"B2D743");
  }
  if(kind==9||kind==11){
   for(int j=-1;j<=1;j+=2)for(int i=0;i<10;i++)
    B(t,j*3.9f,1.9f,i*.44f-2,.09f,.65f,.26f,(i+j)%3==0?"46CEE1":accent);
  }
 }
 bool Feature(Transform t,int i){
  if(kind==3&&i==1){
   Counter(t);B(t,0,1.69f,.12f,1.98f,1.22f,.09f,wood);B(t,0,1.69f,.06f,1.89f,1.14f,.04f,"463838");
   for(int x=0;x<5;x++)for(int j=0;j<3;j++){
    B(t,(x-2)*.36f,1.69f+(j-1)*.35f,.01f,.31f,.29f,.046f,ivory);
    B(t,(x-2)*.36f,1.74f+(j-1)*.35f,-.029f,.258f,.14f,.045f,(x+j)%2==0?glass:accent);
   }return true;
  }
  if(kind==5&&i==2){
   B(t,0,.16f,0,1.86f,.32f,1.11f,"AB8263");
   for(int x=-1;x<=1;x++)for(int j=-1;j<=1;j++)B(t,x*.74f,1,j*.456f,.061f,1.78f,.061f,gold);
   for(int j=0;j<3;j++){
    B(t,0,.5f+j*.61f,0,1.72f,.068f,1.08f,"A3A9AE");
    B(t,.278f,.73f+j*.61f,.13f,1.11f,.43f,.13f,"C96139");
   }return true;
  }
  if(kind==6&&i==2){
   for(int j=-1;j<=1;j+=2){
    B(t,.49f*j,.115f,0,.77f,.23f,.78f,ivory);
    B(t,.49f*j,.6f,0,.073f,.98f,.073f,gold);
    Form(t,.49f*j,.77f,0,.79f,1.02f,.48f,j<0?"224673":"F14C66",new[]{1,.74f,.56f,.51f,.67f,.7f,.24f});
    O(t,.49f*j,1.84f,0,.157f,.19f,.137f,gold);
   }return true;
  }
  if(kind==9&&i==2){
   Counter(t);
   for(int j=-1;j<=1;j++){
    B(t,.57f*j,1.46f,.06f,.405f,.8f,.097f,metal);
    B(t,.57f*j,1.46f,.001f,.364f,.72f,.034f,j==0?"68CAE8":"7586D3");
    for(int n=0;n<3;n++)B(t,.57f*j,1.6f-.125f*n,-.024f,.26f,.066f,.02f,ivory);
   }return true;
  }
  if(kind==10&&i==0){
   Counter(t);
   for(int j=0;j<3;j++)for(int n=-1;n<=1;n++)O(t,.5f*n,1.13f+j*.17f,.08f,.48f,.203f,.51f,j==1?"F0C588":ivory);
   return true;
  }
  if(kind==14&&i==2){
   Counter(t);
   for(int x=-4;x<=4;x++)for(int z=-1;z<=1;z++)O(t,x*.209f,1.16f,z*.235f,.22f,.235f,.23f,x<0?"95BA33":x<3?"D43A2C":"F5A02C");
   return true;
  }
  if(kind==15&&i==3){
   B(t,0,.51f,0,.42f,1,.41f,metal);
   O(t,0,1,0,2.3f,.14f,1.49f,wood);
   for(int n=0;n<6;n++){float a=PI*n/3;B(t,Sin(a)*.81f,1.063f,Cos(a)*.47f,.24f,.014f,.21f,ivory).localEulerAngles=new(0,a*Rad2Deg,0);}
   return true;
  }
  return false;
 }
}
