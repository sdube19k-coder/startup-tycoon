using UnityEngine;
using static UnityEngine.Mathf;
public partial class Town{
 Vector3 DeskQueue=>new(-.78f,0,1.72f);
 float sit;
 Citizen visitor;
 void Visitors(){
  if(!visitorActive&&clock>=nextVisitor&&s.Attended(venue)){
   ordinal++;guest=s.GuestFor(venue,ordinal);visitorActive=true;routeLeg=0;
   visitor=guest>=8?courier:guest switch{0=>locals[3],1=>locals[5],2=>locals[8],3=>locals[0],_=>commuter};
   if(visitor==hostActor)visitor=commuter;
   sit=0;walker=new(-.42f,0,-5.1f);visitorSpeed=0;
   guestWait=14+s.sim.people[guest].patience*.38f;
  }
  var person=visitor;if(person==null)return;
  person.root.gameObject.SetActive(visitorActive);
  if(!visitorActive)return;
  if(!s.Attended(venue)&&routeLeg<3)routeLeg=3;
  Vector3 target=routeLeg switch{0=>new(-.86f,0,-1.04f),1=>DeskQueue,2=>DeskQueue,3=>new(.91f,0,-1.18f),5=>new(-1.08f,0,-.57f),6 or 7=>new(-2.73f,0,-.657f),8=>new(-1.24f,0,-.62f),_=>new(.52f,0,-5.34f)};
  Vector3 delta=target-walker;
  float distance=delta.magnitude;
  var v=delta.normalized;
  if(routeLeg<5&&distance>.15f&&Vector3.Distance(walker,here)<1.22f&&Vector3.Dot(v,here-walker)>0){
   v.x+=here.x>walker.x?-1.1f:1.1f;v.Normalize();
  }
  visitorSpeed=MoveTowards(visitorSpeed,Min(1.24f+guest%3*.135f,Sqrt(6*distance)),Time.deltaTime*4);
  Vector3 step=v*Min(distance,visitorSpeed*Time.deltaTime);
  walker+=step;if(routeLeg<5)walker.x=Clamp(walker.x,-1.67f,1.67f);
  if(distance<.075f){
   if(routeLeg==7){guestWait-=Time.deltaTime;if(guestWait<=0)routeLeg=8;}
   else if(routeLeg==8)routeLeg=3;
   else if(routeLeg>=5)routeLeg++;
   else if(routeLeg==2){
    if(confirm<0&&acting<0)guestWait-=Time.deltaTime;
    if(guestWait<=0){if(venue<=10&&s.Site(venue)>=0){var p=s.sim.people[guest];p.satisfaction=Max(0,p.satisfaction-2);p.complaints++;s.LogClient(guest,s.outlets[s.Site(venue)].id,"Queue timeout");}routeLeg=3;result=RunState.Accounts[guest]+" left the queue";}
   }else if(routeLeg>=4){visitorActive=false;nextVisitor=clock+2.6f;}
   else routeLeg++;
  }
  sit=MoveTowards(sit,routeLeg==7&&guestWait>.52f?1:0,Time.deltaTime*2.4f);
  person.root.position=Workplace.origin+walker;
  float turn=step.sqrMagnitude>.000001f?Atan2(-step.x,-step.z)*Rad2Deg:routeLeg==2?194:0;
  person.root.rotation=Quaternion.RotateTowards(person.root.rotation,Quaternion.Euler(0,turn,0),Time.deltaTime*395);
  person.Pose(step.magnitude,false,routeLeg==2&&guestWait>15,clock+2);
  if(sit>0)person.Sit(sit,clock);
  person.Expression(clock+2,routeLeg==2&&guestWait>15);
 }
 void RoomScene(){
  var pos=Workplace.origin+here;
  Shader.SetGlobalVector("_Hero",pos);Shader.SetGlobalFloat("_Inside",1);Shader.SetGlobalFloat("_CloseUp",0);
  sun.intensity=Lerp(.77f,1.17f,Clamp01(Sin((s.Hour-6)*PI/15)));
  sun.transform.rotation=Quaternion.Euler(54,28,0);sun.shadowStrength=.48f;
  player.root.position=pos;
  player.root.rotation=Quaternion.RotateTowards(player.root.rotation,Quaternion.Euler(0,angle,0),Time.deltaTime*460);
  player.Pose(stepDelta.magnitude,false,confirm==4,clock);
  player.Expression(clock,false);
  if(acting>=0&&acting<4)player.Reach(Clamp01((clock-actionStart)/.88f),acting);
  var host=hostActor;bool on=s.Attended(venue);
  host.root.gameObject.SetActive(on);
  if(on){
   bool speak=confirm==4||acting==4;
   var p=host.root;
   float shift=speak?0:.36f*Sin(.6f*clock);
   float x=MoveTowards(p.position.x<100?0:p.position.x-Workplace.origin.x,shift,Time.deltaTime*.57f);
   float stride=Abs(p.position.x-Workplace.origin.x-x);
   p.position=Workplace.origin+new Vector3(x,0,3.56f);
   p.rotation=Quaternion.Euler(0,Clamp((x-here.x)*16,-32,32),0);
   host.Expression(clock+1.2f,speak&&Sin(clock*2.6f)>-.45f);host.Pose(stride<.1f?stride:0,false,speak,clock+1.2f);
   if(!speak&&Sin(clock*1.1f)>.58f)host.Reach((Sin(clock*1.1f)-.58f)/.42f,1);
  }
  Visitors();
  int a=0,b=0;
  if(venue<=10&&s.Site(venue)>=0){var o=s.outlets[s.Site(venue)];a=o.resource;b=o.work;}
  if(venue==12){a=s.stock;b=s.lots[selection];}
  if(venue==14&&slot>=0){var o=s.outlets[slot];a=o.shelf[0]+o.shelf[1];b=o.shelf[2]+o.shelf[3]+o.shelf[4];}
  for(int i=0;i<8;i++)room.units[i].gameObject.SetActive(i%4<(i<4?a:b));
  bool close=on&&(confirm==4||acting==4)&&!s.reduce;
  float zoom=close?2.88f:Max(7.27f,4.43f*Screen.height/Screen.width);
  float t=clock-roomStart<.06f||s.reduce?1:1-Exp(-9*Time.deltaTime);
  eye.orthographicSize=Lerp(eye.orthographicSize,zoom,t);
  var rot=Quaternion.Euler(close?18:49,close?-18:0,0);
  eye.transform.rotation=Quaternion.Slerp(eye.transform.rotation,rot,t);
  var focus=Workplace.origin+(close?new Vector3(0,.38f,2.65f):new Vector3(0,.02f,.18f));
  eye.transform.position=focus-eye.transform.forward*23;
 }
}
public sealed partial class Citizen{
 public void Sit(float f,float time){
  float ease=SmoothStep(0,1,f);
  body.localPosition=Vector3.Lerp(body.localPosition,new Vector3(0,.646f,0),ease);
  for(int j=0;j<2;j++){
   thigh[j].localRotation=Quaternion.Slerp(thigh[j].localRotation,Quaternion.Euler(79,0,(j*2-1)*7),ease);
   shin[j].localRotation=Quaternion.Slerp(shin[j].localRotation,Quaternion.Euler(-92,0,0),ease);
   foot[j].localRotation=Quaternion.Slerp(foot[j].localRotation,Quaternion.Euler(13,0,0),ease);
   upper[j].localRotation=Quaternion.Slerp(upper[j].localRotation,Quaternion.Euler(32+8*Sin(time*2),0,(j*2-1)*12),ease);
   lower[j].localRotation=Quaternion.Slerp(lower[j].localRotation,Quaternion.Euler(62+(j==0?31*Sin(time*2):0),0,0),ease);
  }
 }
 public void Reach(float t,int action){
  float w=Sin(PI*t);float bend=action==0?21:12;
  spine.localRotation*=Quaternion.Euler(-bend*w,7*w,0);
  head.localRotation*=Quaternion.Euler(-12*w,0,0);
  for(int j=0;j<2;j++){
   float weight=w*(j==0&&action!=0?.38f:1);
   upper[j].localRotation=Quaternion.Slerp(upper[j].localRotation,Quaternion.Euler(58+9*Sin(t*PI),0,(j*2-1)*9),weight);
   lower[j].localRotation=Quaternion.Slerp(lower[j].localRotation,Quaternion.Euler(31+10*Cos(t*PI*4),0,0),weight);
  }
 }
}
