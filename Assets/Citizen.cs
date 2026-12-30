using UnityEngine;
using static Model;
using static UnityEngine.Mathf;
public sealed partial class Citizen {
 public Transform root,body,head,parcel;
 Transform[] thigh=new Transform[2],shin=new Transform[2],foot=new Transform[2],upper=new Transform[2],lower=new Transform[2];
 float cycle,blend;
 static readonly float[] tube={.05f,.91f,1,.98f,.91f,.85f,.82f,.76f,.08f};
 public Citizen(int id,bool uniform=false){
  bool hero=id==-1,woman=id is 1 or 3 or 6 or 10 or 12,large=id==5||id==7;
  string key="GarmentAtlas";
  string shirt=id switch{-1=>"B62320",2=>"F07E20",4=>"94BAF5",6=>"241E2C",11=>"F67323",14=>"2257A6",15=>"242747",0=>"FFBF15",1=>"F6E1CC",3=>"272944",5=>"FFF0CF",7=>"DFBEA8",10=>"92B5ED",_=>"FC8798"};
  if(uniform)shirt=id switch{12=>"13786F",4=>"305D91",11=>"734C2F",_=>"256469"};
  string pants=id switch{-1=>"403936",5=>"625158",1=>"35496D",12=>"EBCBAC",_=>"23253B"};
  if(id==2)pants="ED7621";
  string skin="ED985D",hair="27191D",shoe=hero?"F6EAE1":id is 0 or 1?"FFEED3":"282028";
  float width=large?.55f:woman?.38f:.45f;
  root=Node(null,hero?"Sushil":"Citizen "+id);
  body=Node(root,"Pelvis",0,.80f,0);

  O(body,0,.05f,0,width*.86f,.193f,.25f,pants);
  var chest=Node(body,"Chest");
  int tile=id switch{-1=>0,7=>1,5=>2,0=>3,1=>4,3=>5,10=>6,_=>7};
  Rect region=new((tile%4)*.25f+.006f,(tile/4)*.5f+.008f,.238f,.484f);
  bool board=id is 2 or 4 or 6 or 11 or 14 or 15;
  if(board){
   key=id<8?"cast":"support";
   var r=id switch{2=>new Rect(811,224,54,67),4=>new Rect(40,673,49,65),6=>new Rect(817,674,34,48),11=>new Rect(1141,388,53,70),14=>new Rect(383,838,44,58),_=>new Rect(1148,836,43,61)};
   region=new Rect(r.x/1536,r.y/1024,r.width/1536,r.height/1024);
  }
  float hem=id==7?-.16f:id==1?-.115f:id==5?-.061f:-.011f;
  var coat=Form(chest,0,hem,0,width,.64f-hem,large?.431f:.346f,"FFFFFF",new[]{.92f,.993f,.98f,.961f,.943f,.958f,.98f,1,.99f,.954f,.841f,.65f,.36f},key,region,1,id==7?"703E29":id==1?"674037":shirt);
  Transform skirt=null;if(id is 10 or 3)skirt=Form(chest,0,-.15f,0,width+.025f,.23f,.31f,pants,new[]{1f,1,.95f,.87f});

  if(id==12)O(chest,.24f,.04f,-.08f,.23f,.23f,.15f,"743B27");
  if(hero||id==0){
   string bag=hero?"30282D":"FFB915";
   O(chest,0,.32f,.185f,.43f,.58f,.27f,bag);
   O(chest,0,.215f,.291f,.349f,.26f,.095f,bag);
   B(chest,0,.23f,.32f,.32f,.018f,.009f,"927252");
   for(int i=-1;i<=1;i+=2)O(chest,.156f*i,.526f,.07f,.075f,.19f,.28f,"302129");
  }
  O(chest,0,.628f,0,.194f,.232f,.184f,skin);
  if(id==0)O(chest,0,.558f,.09f,.401f,.183f,.315f,"252334");
  head=Node(body,"Neck",0,.638f,0);
  Rect face=id switch{
   -1=>new(230,225,333,426),7=>new(668,218,325,425),5=>new(1110,213,322,419),
   0=>new(1554,222,331,415),1=>new(241,689,787,858),
   3=>new(670,680,786,858),10=>new(1114,687,787,859),
   _=>new(1556,681,783,854)};
  float hw=large?.427f:.387f;
  if(board)face=id switch{
   2=>new Rect(846,483,502,520),4=>new Rect(73,935,959,975),6=>new Rect(853,933,952,969),
   11=>new Rect(864,449,482,505),14=>new Rect(90,896,930,952),_=>new Rect(862,897,920,944)};
  portrait=new Portrait(head,id,hw,board?key:"PortraitAtlas",face);
  O(head,0,.25f,.058f,hw*1.085f,.42f,.37f,hair);
  if(hero)O(head,0,.108f,.051f,.363f,.247f,.242f,hair);

  for(int i=-1;i<=1;i+=2)O(head,i*hw*.465f,.166f,-.019f,.065f,.094f,.064f,skin);
  if(id is 0 or 5){
   string cap=id==0?"FFC31A":"FBEFDD";
   O(head,0,.385f,0,.47f,.235f,.443f,cap);
   if(id==0)O(head,0,.345f,-.176f,.414f,.043f,.325f,cap);
  }else if(woman){
   O(head,-.066f,.379f,.153f,.267f,.279f,.261f,hair);
   if(id==12)O(head,0,.025f,.136f,.52f,.557f,.24f,hair);
   if(id==1)O(head,0,.372f,.025f,.414f,.085f,.43f,"BE3328");
  }
  for(int i=0;i<2;i++){
   int side=2*i-1;
   thigh[i]=Node(body,"Hip",side*width*.187f,0,0);
   shin[i]=Node(thigh[i],"Knee",0,-.36f,0);
   foot[i]=Node(shin[i],"Ankle",0,-.35f,0);
   O(foot[i],0,-.008f,-.058f,.175f,.156f,.31f,shoe);
   O(foot[i],0,-.062f,-.057f,.18f,.068f,.319f,hero?"F7E0CD":"211C25");
   if(hero)O(foot[i],0,.007f,-.025f,.177f,.135f,.201f,"A72D28");
   upper[i]=Node(body,"Shoulder",side*width*.462f,.505f,0);
   lower[i]=Node(upper[i],"Elbow",0,-.271f,0);
  }
  if(id==2||id==11){
   if(id==11){O(head,0,.383f,0,.5f,.259f,.467f,"FFAC12");O(head,0,.326f,-.082f,.536f,.055f,.523f,"FFBE2F");}
   if(id==2)for(int side=-1;side<=1;side+=2){O(head,side*.097f,.39f,-.167f,.181f,.144f,.077f,"B78C50");O(head,side*.097f,.39f,-.189f,.156f,.118f,.08f,"292D3A");}
  }
  if(id==6){O(head,0,.447f,.12f,.216f,.213f,.221f,hair);O(head,.049f,.224f,.263f,.159f,.537f,.167f,hair).localEulerAngles=new(-14,0,13);}
  if(id==14)for(int side=-1;side<=1;side+=2)O(chest,side*.134f,.585f,-.101f,.136f,.176f,.159f,"181F32");
  Skeleton(chest,id);
  Groom(id,woman);Dress(chest,id,width,shirt,large);
  Tailor(coat);if(skirt!=null)Tailor(skirt);
  for(int i=0;i<2;i++)Limbs(i,id,width,shirt,pants,skin);
  var gear=chest.Find("Garment construction/Combined");
  if(gear)Tailor(gear);
  parcel=Node(body,"Delivery",0,.275f,-.39f);
  B(parcel,0,0,0,.5f,.348f,.38f,"C98541");B(parcel,0,0,0,.087f,.352f,.386f,"F1CB87");
  parcel.gameObject.SetActive(false);
 }
 public void Place(float fraction){
  float extend=Sin(fraction*PI);
  spine.localRotation=Quaternion.Euler(-12*extend,0,0);
  ribcage.localRotation=Quaternion.Euler(-7*extend,0,0);
  for(int j=0;j<2;j++){
    upper[j].localRotation=Quaternion.Euler(33+52*extend,0,(j*2-1)*8);
    lower[j].localRotation=Quaternion.Euler(63-44*extend,0,0);
  }
  parcel.localPosition=new(0,.275f+.136f*extend,-.39f-.32f*extend);
 }
 public void Pose(float distance,bool carry,bool talk,float time){
  parcel.gameObject.SetActive(carry);parcel.localPosition=new(0,.275f,-.39f);
  blend=MoveTowards(blend,distance>.0001f?1:0,Time.deltaTime*9);
  cycle=Repeat(cycle+distance/1.24f,1);
  Secondary(time,talk,carry);
  float bob=-.028f*Cos(4*PI*cycle)*blend+.004f*Sin((time+offset)*2.15f)*(1-blend);
  body.localPosition=new(.024f*Sin(cycle*2*PI)*blend+.012f*Sin((time+offset)*1.25f)*(1-blend),Lerp(.793f,.758f,blend)+bob,0);
  body.localRotation=Quaternion.Euler(-3*blend,6*Sin(cycle*PI*2)*blend,2.4f*Sin(cycle*PI*2)*blend);
  head.localRotation=Quaternion.Euler(talk?4*Sin(6*time):1.8f*Sin(2*time),talk?6*Sin(time):5*Sin((time+offset)*1.34f)*(1-blend),-1.6f*Sin((time+offset)*1.83f));
  for(int i=0;i<2;i++){
   float t=Repeat(cycle+.5f*i,1);
   float stride=(t<.5f?1-4*t:-Cos((t-.5f)*PI*2))*.31f*blend;
   float swing=Clamp01((t-.5f)*2);
   float lift=.112f*Sin(swing*PI)*(1+.23f*Sin(2*PI*swing))*blend;
   float drop=body.localPosition.y-.096f-lift;
   float bend=Acos(Clamp(Sqrt(drop*drop+stride*stride)/.71f,0,1))*Rad2Deg;
   float hip=Atan2(stride,drop)*Rad2Deg+bend+3*blend;
   thigh[i].localRotation=Quaternion.Euler(hip,0,0);
   shin[i].localRotation=Quaternion.Euler(-2*bend,0,0);
   foot[i].localRotation=Quaternion.Euler(-hip+3*blend+2*bend+(t<.5f?6*Exp(-24*t)-11*Pow(2*t,8):-14*Sin(swing*PI*2))*blend,0,0);
   float reach=gesture*(i==1?17+10*Sin(time*4.2f):4+3*Sin(time*3.4f));
   upper[i].localRotation=Quaternion.Euler(carry?35:-stride*71+reach-6,0,(2*i-1)*8);
   lower[i].localRotation=Quaternion.Euler(carry?65:14+reach*1.84f+blend*8*Sin(2*PI*t-.66f),0,0);
  }
 }
}
