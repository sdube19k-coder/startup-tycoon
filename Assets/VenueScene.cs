using UnityEngine;
using static UnityEngine.Mathf;
public partial class Town{
 Vector3 DeskQueue=>room.plan.Queue;
 readonly System.Collections.Generic.List<Vector3> stopsGuest=new();
 int previousLeg=-1,guestNode;
 float browseUntil,visitorYaw;
 Vector3 guestTarget;
 float hostPace,hostClock;
 int hostTask;
 float HostDestination=>hostTask switch{1=>-.73f,2=>.64f,_=>0};
 int browseStation;
 // Customers inspect a product, clients review plans, drivers check in directly.
 static readonly int[] interest={0,2,-1,0,2,0,2,2,3,1,2,0,2,-1,1,0};
 int Activity(int station)=>venue switch{
  1 when station==1=>5, 2 or 4 or 5 or 12 when station==0=>0,
  7=>6,8 when station!=1=>5,9 or 11 or 13 or 15=>4,
  3 or 10=>2,_=>station};
 float sit;
 Citizen visitor;
 void Visitors(){
  if(!visitorActive&&clock>=nextVisitor&&s.Attended(venue)){
   previousLeg=-1;visitorYaw=180;browseUntil=0;ordinal++;guest=s.GuestFor(venue,ordinal);visitorActive=true;
   browseStation=interest[venue];
   if(venue is 6 or 14)browseStation=(ordinal+guest)%4;
   routeLeg=browseStation<0?1:0;
   if(lineWalk!=null){
    guest=nextGuest;visitor=lineWalk.actor;walker=lineWalk.point;routeLeg=1;lineWalk=null;
   }else{visitor=GuestActor(guest,null);walker=new(-.42f,0,-4.5f);}
   joinAt=clock+4;sit=0;visitorSpeed=0;
   guestWait=14+s.sim.people[guest].patience*.38f;
  }
  var person=visitor;if(person==null)return;
  person.root.gameObject.SetActive(visitorActive);
  if(!visitorActive)return;
  if(!s.Attended(venue)&&routeLeg<3)routeLeg=3;
  if(previousLeg!=routeLeg){
   previousLeg=routeLeg;guestNode=0;
   guestTarget=routeLeg switch{
    0=>room.plan.Stand(browseStation),1 or 2=>DeskQueue,
    3=>new(.25f,0,-3.8f),5=>new(-1.18f,0,-.37f),
    6 or 7=>new(-2.6f,0,-.64f),8=>new(-1.15f,0,-.41f),_=>new(.52f,0,-4.56f)};
   stopsGuest.Clear();
   if(routeLeg is 6 or 7 or 8)stopsGuest.Add(guestTarget);
   else room.plan.Path(walker,guestTarget,stopsGuest);
  }
  if(guestNode+1<stopsGuest.Count&&Vector3.Distance(walker,stopsGuest[guestNode])<.085f)guestNode++;
  Vector3 target=stopsGuest.Count>0?stopsGuest[guestNode]:walker;
  Vector3 delta=target-walker;
  float distance=delta.magnitude;
  var v=delta.normalized;
  float near=Vector3.Distance(walker,here);
  if(near<.91f&&near>.01f&&distance>.18f&&routeLeg<5){
   var side=Vector3.Cross(Vector3.up,v);
   if(Vector3.Dot(here-walker,side)>0)side=-side;
   var steer=(v+side*(.91f-near)).normalized;
   if(room.plan.Direct(walker+steer*.18f,target)&&room.plan.Clear(walker+steer*.18f))v=steer;
  }
  visitorSpeed=MoveTowards(visitorSpeed,Min(1.24f+guest%3*.135f,Sqrt(6*distance)),Time.deltaTime*4);
  Vector3 step=v*Min(distance,visitorSpeed*Time.deltaTime);
  if(routeLeg<5&&!room.plan.Clear(walker+step)){
   step=Vector3.zero;previousLeg=-1;
  }
  walker+=step;
  if(distance<.075f&&guestNode+1>=stopsGuest.Count){
   if(routeLeg==0){if(browseUntil==0)browseUntil=clock+1.2f+(guest%3)*.6f;if(clock>=browseUntil)routeLeg=1;}
   else if(routeLeg==7){guestWait-=Time.deltaTime;if(guestWait<=0)routeLeg=8;}
   else if(routeLeg==8)routeLeg=3;
   else if(routeLeg>=5)routeLeg++;
   else if(routeLeg==2){
    if(confirm<0&&acting<0)guestWait-=Time.deltaTime;
    if(guestWait<=0){if(venue<=10&&s.Site(venue)>=0){var p=s.sim.people[guest];p.satisfaction=Max(0,p.satisfaction-2);p.complaints++;s.LogClient(guest,s.outlets[s.Site(venue)].id,"Queue timeout");}routeLeg=3;result=RunState.Accounts[guest]+" left the queue";}
   }else if(routeLeg>=4){visitorActive=false;person.root.gameObject.SetActive(false);nextVisitor=clock+(lineWalk==null?2.6f:.12f);}
   else routeLeg++;
  }
  sit=MoveTowards(sit,routeLeg==7&&guestWait>.52f?1:0,Time.deltaTime*2.4f);
  person.root.position=Workplace.origin+walker;
  if(step.sqrMagnitude>.000001f)visitorYaw=Atan2(-step.x,-step.z)*Rad2Deg;
  else if(routeLeg==0)visitorYaw=180+room.plan.Heading(browseStation);
  else if(routeLeg==2)visitorYaw=180+Sign(room.plan.Queue.x-room.plan.Host.x)*24;
  else if(routeLeg==7)visitorYaw=0;
  float turn=visitorYaw;
  person.root.rotation=Quaternion.RotateTowards(person.root.rotation,Quaternion.Euler(0,turn,0),Time.deltaTime*395);
  bool chatting=routeLeg==2&&guestWait>10&&Sin(clock*2.3f+guest)>.05f;
  bool carrying=venue is 2 or 12&&routeLeg<2;
  person.Pose(step.magnitude,carrying,chatting,clock+2);
  if(routeLeg==0&&browseUntil>0&&!carrying)person.Reach(Clamp01((clock-browseUntil+1.2f)/1.2f),1);
  if(sit>0)person.Sit(sit,clock);
  person.Expression(clock+2,chatting);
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
  if(acting>=0&&acting<4)player.Reach(Clamp01((clock-actionStart)/.88f),Activity(acting));
  var host=hostActor;bool on=s.Attended(venue);
  host.root.gameObject.SetActive(on);
  if(on){
   bool speak=confirm==4||acting==4;
   var p=host.root;
   if(clock>=hostClock&&!speak){hostTask=(hostTask+1)%4;hostClock=clock+2.3f+venue%4*.36f;}
   Vector3 anchor=Workplace.origin+room.plan.Host;
   float offset=speak||routeLeg==2?0:HostDestination;
   float current=Abs(p.position.x-anchor.x)>1?0:p.position.x-anchor.x;
   hostPace=MoveTowards(hostPace,Min(1.07f,Sqrt(5*Abs(offset-current))),Time.deltaTime*3);
   float x=MoveTowards(current,offset,hostPace*Time.deltaTime);
   float stride=Abs(current-x);
   p.position=anchor+Vector3.right*x;
   float face=stride>.002f?Sign(current-x)*78:Clamp((p.position.x-pos.x)*21,-36,36);
   p.rotation=Quaternion.RotateTowards(p.rotation,Quaternion.Euler(0,face,0),Time.deltaTime*300);
   bool replying=speak?Sin(clock*2.6f)>-.45f:routeLeg==2&&visitorActive&&Sin(clock*2.3f+guest)<-.12f;
   host.Expression(clock+1.2f,replying);host.Pose(stride,false,replying,clock+1.2f);
   if(!speak&&!replying&&stride<.001f&&hostTask!=0)host.Reach(Clamp01((hostClock-clock)/1.95f),hostTask==1?4:2);
  }
  Visitors();Crew();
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
  var focus=Workplace.origin+(close?room.plan.Point(4)+new Vector3(0,.38f,-.07f):new Vector3(0,.02f,.18f));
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
  float w=SmoothStep(0,1,Sin(PI*t));float bend=action switch{0=>21,4=>8,6=>-3,_=>12};
  spine.localRotation*=Quaternion.Euler(-bend*w,7*w,0);
  head.localRotation*=Quaternion.Euler(-12*w,0,0);
  for(int j=0;j<2;j++){
   float side=j*2-1;
   if(action>=4){
    float beat=Sin(PI*t*6+PI*j);
    float arm=action switch{4=>36+beat*3,5=>49+side*beat*13,_=>30};
    float elbow=action switch{4=>49+beat*6,5=>j==0?45:32+beat*16,_=>68-52*Cos(PI*t*4)};
    upper[j].localRotation=Quaternion.Slerp(upper[j].localRotation,Quaternion.Euler(arm,0,side*11),w);
    lower[j].localRotation=Quaternion.Slerp(lower[j].localRotation,Quaternion.Euler(elbow,0,0),w);
    continue;
   }
   float weight=w*(j==0&&action!=0?.38f:1);
   upper[j].localRotation=Quaternion.Slerp(upper[j].localRotation,Quaternion.Euler(58+9*Sin(t*PI),0,(j*2-1)*9),weight);
   lower[j].localRotation=Quaternion.Slerp(lower[j].localRotation,Quaternion.Euler(31+10*Cos(t*PI*4),0,0),weight);
  }
 }
}
