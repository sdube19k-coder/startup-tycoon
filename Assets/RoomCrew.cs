using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;

public partial class Town{
 // The worker mirrors the simulation. Reaching a fixture never charges the player.
 sealed class Pedestrian{
  public Citizen actor;
  public Vector3 point,goal;
  public int node;
  public readonly List<Vector3> path=new();
  float speed;
  public void Go(FloorPlan plan,Vector3 to){
   goal=to;node=0;plan.Path(point,to,path);
  }
  public bool Walk(Town town,float face,bool carry){
   float dt=Time.deltaTime;
   if(node+1<path.Count&&(path[node]-point).sqrMagnitude<.0016f)node++;
   var dest=node<path.Count?path[node]:point;
   Vector3 d=dest-point;
   float length=d.magnitude;
   speed=MoveTowards(speed,Min(1.44f,Sqrt(6*length)),4*dt);
   Vector3 step=d.normalized*Min(length,dt*speed);
   var other=town.visitorActive&&Vector3.Distance(point,town.walker)<Vector3.Distance(point,town.here)?town.walker:town.here;
   var gap=point-other;
   if(length>.3f&&gap.magnitude<.8f&&Vector3.Dot(gap,step)<0){
    var side=Vector3.Cross(Vector3.up,d.normalized);
    if(Vector3.Dot(gap,side)<0)side=-side;
    var shift=(step+side*step.magnitude).normalized*step.magnitude;
    if(town.room.plan.Clear(point+shift)&&town.room.plan.Direct(point+shift,dest))step=shift;
   }
   if(town.room.plan.Clear(point+step))point+=step;
   else {Go(town.room.plan,goal);step=Vector3.zero;}
   var t=actor.root;t.position=Workplace.origin+point;
   float yaw=step.sqrMagnitude>.000001f?Atan2(-step.x,-step.z)*Rad2Deg:face;
   t.rotation=Quaternion.RotateTowards(t.rotation,Quaternion.Euler(0,yaw,0),dt*300);
   actor.Pose(step.magnitude,carry,false,town.clock+.42f);actor.Expression(town.clock+.42f,false);
   return Vector3.Distance(point,goal)<.06f;
  }
 }
 Pedestrian workerWalk,lineWalk;
 int workerStop,lastOutput,nextGuest;
 float changeAt,joinAt;
 readonly Citizen[] crewPool=new Citizen[11];
 static readonly int[] staffLooks={0,12,4,10,11,2,1,12,11,4,1};
 void ClearCrew(){
  if(workerWalk!=null)workerWalk.actor.root.gameObject.SetActive(false);
  if(lineWalk!=null)lineWalk.actor.root.gameObject.SetActive(false);
  workerWalk=lineWalk=null;joinAt=clock+3.5f;
 }
 Citizen GuestActor(int id,Citizen avoid){
  Citizen c=id>=8?courier:id switch{0=>locals[3],1=>locals[5],2=>locals[8],3=>locals[0],_=>commuter};
  if(c!=hostActor&&c!=avoid)return c;
  if(commuter!=avoid&&commuter!=hostActor)return commuter;
  if(locals[5]!=avoid&&locals[5]!=hostActor)return locals[5];
  return locals[3];
 }
 void QueueBehind(){
  if(lineWalk==null){
   if(!visitorActive||routeLeg!=2||clock<joinAt||!s.Attended(venue))return;
   nextGuest=s.GuestFor(venue,ordinal+1);
   if(nextGuest==guest)nextGuest=guest>=8?17-guest:(guest+1)%5;
   lineWalk=new Pedestrian{actor=GuestActor(nextGuest,visitor),point=new(.65f,0,-4.49f)};
   lineWalk.actor.root.gameObject.SetActive(true);
   lineWalk.Go(room.plan,room.plan.SecondQueue);
  }
  if(!s.Attended(venue)){
   if(lineWalk.goal.z> -4)lineWalk.Go(room.plan,new(.65f,0,-4.49f));
   if(lineWalk.Walk(this,0,false)){lineWalk.actor.root.gameObject.SetActive(false);lineWalk=null;}
  }else lineWalk.Walk(this,180,venue==2||venue==12);
 }
 Outlet OnShift(){
  if(venue<1||venue>10)return null;
  int i=s.Site(venue);if(i<0)return null;
  var o=s.outlets[i];
  return o.wage>0&&!o.absent&&!o.paused&&s.Attended(venue)&&s.Hour>=o.shiftStart&&s.Hour<o.shiftStart+8?o:null;
 }
 void Crew(){
  QueueBehind();
  var o=OnShift();
  if(o==null){
   if(workerWalk==null)return;
   if(workerWalk.goal.z> -4)workerWalk.Go(room.plan,new(-.75f,0,-4.45f));
   if(workerWalk.Walk(this,0,false)){workerWalk.actor.root.gameObject.SetActive(false);workerWalk=null;}
   return;
  }
  if(workerWalk==null){
   var actor=crewPool[venue]??=new Citizen(staffLooks[venue],true);
   actor.root.gameObject.SetActive(true);
   workerWalk=new Pedestrian{actor=actor,point=new(-.75f,0,-4.45f)};lastOutput=-1;
  }
  if(lastOutput!=o.output||clock>=changeAt||workerWalk.goal.z< -4){
   int task=s.NextAssignment(o);
   workerStop=lastOutput!=o.output?Clamp(o.output>0?o.station:task,0,3):workerStop==task?(workerStop+1)%4:Clamp(task,0,3);
   if(station==workerStop||acting==workerStop||confirm==workerStop)workerStop=(workerStop+1)%4;
   lastOutput=o.output;changeAt=clock+8;
   workerWalk.Go(room.plan,room.plan.Stand(workerStop));
  }
  if(workerWalk.Walk(this,180+room.plan.Heading(workerStop),venue is 2 or 4 or 5&&workerStop==0&&changeAt-clock>6)){
   if(changeAt-clock>3)changeAt=clock+3;
   workerWalk.actor.Reach(Clamp01((3-changeAt+clock)/2.7f),Activity(workerStop));
  }
 }
}
