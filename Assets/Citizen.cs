using UnityEngine;
using static Model;
using static UnityEngine.Mathf;
public sealed class Citizen {
 public Transform root,body,head,parcel;
 Transform[] thigh=new Transform[2],shin=new Transform[2],foot=new Transform[2],upper=new Transform[2],lower=new Transform[2];
 float cycle,blend;
 static readonly float[] tube={.05f,.91f,1,.98f,.91f,.85f,.82f,.76f,.08f};
 static readonly float[] oval={.1f,.61f,.83f,.94f,1,1,.98f,.93f,.77f,.56f,.05f};
 static Rect Crop(string key,float x,float y,float w,float h){
  var a=Resources.Load<Texture2D>(key);return new(x/a.width,y/a.height,w/a.width,h/a.height);
 }
 public Citizen(int id){
  bool hero=id==-1,woman=id is 1 or 3 or 10 or 12,large=id==5||id==7;
  string key=hero?"h0":"npc"+id;
  string shirt=id switch{-1=>"B62320",0=>"FFBF15",1=>"F6E1CC",3=>"272944",5=>"FFF0CF",7=>"DBBFB4",10=>"92B5ED",_=>"FC8798"};
  string pants=id switch{-1=>"403936",5=>"625158",1=>"35496D",12=>"EBCBAC",_=>"23253B"};
  string skin="ED985D",hair="27191D",shoe=hero?"F6EAE1":id is 0 or 1?"FFEED3":"282028";
  float width=large?.55f:woman?.38f:.45f;
  root=Node(null,hero?"Sushil":"Citizen "+id);
  body=Node(root,"Pelvis",0,.80f,0);
  O(root,.06f,.017f,.04f,.65f,.011f,.354f,"947C6C");
  O(body,0,.05f,0,width,.25f,.29f,pants);
  var chest=Node(body,"Chest");
  Rect region=id switch{
   -1=>new(.225f,.193f,.55f,.283f),7=>new(.23f,.21f,.54f,.435f),5=>new(.20f,.20f,.60f,.368f),
   1=>new(.24f,.216f,.52f,.42f),_=>new(.235f,.22f,.53f,.29f)};
  float hem=id==7?-.16f:id==1?-.115f:0;
  Form(chest,0,hem,0,width,.64f-hem,large?.431f:.346f,"FFFFFF",new[]{.88f,.99f,.98f,.95f,.99f,1,.96f,.82f,.32f},key,region,1,id==7?"703E29":id==1?"674037":shirt);
  if(id is 10 or 3)Form(chest,0,-.15f,0,width+.025f,.23f,.31f,pants,new[]{1f,1,.95f,.87f});
  if(id==7){for(int i=-1;i<=1;i+=2)O(chest,i*.234f,.205f,0,.108f,.601f,.241f,"66351F");}
  if(id==3||id==10){B(chest,0,.284f,-.167f,.074f,.103f,.011f,"FDEDD4");B(chest,0,.318f,-.175f,.068f,.02f,.01f,"3372C6");}
  if(id==12)O(chest,.24f,.04f,-.08f,.23f,.23f,.15f,"743B27");
  if(hero||id==0){
   string bag=hero?"30282D":"FFB915";
   O(chest,0,.32f,.185f,.43f,.58f,.27f,bag);
   O(chest,0,.215f,.291f,.349f,.26f,.095f,bag);
   B(chest,0,.23f,.32f,.32f,.018f,.009f,"927252");
   for(int i=-1;i<=1;i+=2)O(chest,.156f*i,.526f,.07f,.075f,.19f,.28f,"302129");
  }
  O(chest,0,.63f,0,.172f,.23f,.17f,skin);
  head=Node(body,"Neck",0,.638f,0);
  Rect face=id switch{
   -1=>Crop("h0",.345f*Resources.Load<Texture2D>(key).width,35,.31f*Resources.Load<Texture2D>(key).width,122),
   7=>Crop("cast",1195,895,60,73),5=>Crop("cast",432,900,52,66),
   0=>Crop("cast",43,463,51,59),1=>Crop("cast",441,462,44,61),
   3=>Crop("cast",1211,459,51,66),10=>Crop("support",63,424,74,95),
   _=>Crop("support",57,645,77,92)};
  float hw=large?.415f:.385f;
  Form(head,0,-.016f,-.026f,hw,.441f,.366f,"FFFFFF",oval,hero?key:id>7?"support":"cast",face,1.04f,hero?"59332B":"DE8859");
  O(head,0,.25f,.058f,hw*1.085f,.42f,.37f,hair);
  if(hero)O(head,0,.108f,.051f,.363f,.247f,.242f,hair);
  if(id!=5&&id!=0)O(head,-.023f,.386f,-.012f,hw*1.085f,.181f,.382f,hair).localEulerAngles=new(0,0,9);
  if(id!=5&&id!=0)for(int j=0;j<7;j++){
    var lockPart=O(head,-.113f+.034f*j,.37f+.011f*j,-.134f+.003f*j,.166f,.061f,.109f,j%2==0?"412925":"362124");
    lockPart.localRotation=Quaternion.Euler(14,8,26-j*3);
  }
  
  for(int i=-1;i<=1;i+=2)O(head,i*hw*.465f,.166f,-.019f,.065f,.094f,.064f,skin);
  if(id is 0 or 5){
   string cap=id==0?"FFC31A":"FBEFDD";
   O(head,0,.385f,0,.47f,.235f,.443f,cap);
   if(id==0)O(head,0,.345f,-.176f,.414f,.043f,.325f,cap);
  }else if(woman){
   O(head,-.066f,.379f,.153f,.267f,.279f,.261f,hair);
   if(id==12)O(head,0,.025f,.136f,.52f,.557f,.24f,hair);
   if(id==1)O(head,0,.372f,.025f,.414f,.085f,.43f,"BE3328");
  }else for(int i=0;i<5;i++)O(head,-.122f+i*.055f,.413f-.013f*Abs(2-i),-.081f,.169f,.118f,.201f,"342328").localEulerAngles=new(0,0,28);
  for(int i=0;i<2;i++){
   int side=2*i-1;
   thigh[i]=Node(body,"Hip",side*width*.226f,0,0);
   Form(thigh[i],0,-.39f,0,width*.418f,.46f,.222f,pants,tube);
   shin[i]=Node(thigh[i],"Knee",0,-.36f,0);
   Form(shin[i],0,-.375f,0,width*.361f,.44f,.181f,id==10?skin:pants,tube);
   foot[i]=Node(shin[i],"Ankle",0,-.35f,0);
   O(foot[i],0,-.008f,-.058f,.175f,.156f,.31f,shoe);
   O(foot[i],0,-.062f,-.057f,.18f,.068f,.319f,hero?"F7E0CD":"211C25");
   if(hero)O(foot[i],0,.007f,-.025f,.177f,.135f,.201f,"A72D28");
   upper[i]=Node(body,"Shoulder",side*width*.487f,.519f,0);
   Form(upper[i],0,-.31f,0,.163f,.38f,.174f,shirt,tube);
   lower[i]=Node(upper[i],"Elbow",0,-.271f,0);
   Form(lower[i],0,-.269f,0,.132f,.316f,.144f,id is 0 or 3 or 12?shirt:skin,tube);
   O(lower[i],0,-.267f,0,.125f,.178f,.123f,id==0?"352D31":skin);
   O(lower[i],-side*.05f,-.25f,-.046f,.051f,.092f,.052f,skin);
  }
  parcel=Node(body,"Delivery",0,.275f,-.39f);
  B(parcel,0,0,0,.5f,.348f,.38f,"C98541");B(parcel,0,0,0,.087f,.352f,.386f,"F1CB87");
  parcel.gameObject.SetActive(false);
 }
 public void Place(float fraction){
  float extend=Sin(fraction*PI);
  body.localRotation=Quaternion.Euler(-19*extend,0,0);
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
  float bob=.031f*Abs(Sin(2*PI*cycle))*blend;
  body.localPosition=new(.018f*Sin(cycle*2*PI)*blend,.774f+bob,0);
  body.localRotation=Quaternion.Euler(-3*blend,6*Sin(cycle*PI*2)*blend,0);
  head.localRotation=Quaternion.Euler(talk?4*Sin(6*time):1.8f*Sin(2*time),talk?6*Sin(time):0,0);
  for(int i=0;i<2;i++){
   float t=Repeat(cycle+.5f*i,1);
   float stride=(t<.5f?1-4*t:-Cos((t-.5f)*PI*2))*.31f*blend;
   float lift=t<.5f?0:.145f*Sin((t-.5f)*PI*2)*blend;
   float drop=body.localPosition.y-.09f-lift;
   float bend=Acos(Clamp(Sqrt(drop*drop+stride*stride)/.71f,0,1))*Rad2Deg;
   float hip=Atan2(stride,drop)*Rad2Deg+bend;
   thigh[i].localRotation=Quaternion.Euler(hip,0,0);
   shin[i].localRotation=Quaternion.Euler(-2*bend,0,0);
   foot[i].localRotation=Quaternion.Euler(-hip+2*bend+3*blend,0,0);
   float reach=talk&&i==1?18+10*Sin(time*5):0;
   upper[i].localRotation=Quaternion.Euler(carry?35:-stride*94+reach-6,0,(2*i-1)*8);
   lower[i].localRotation=Quaternion.Euler(carry?65:12+reach*2,0,0);
  }
 }
}



