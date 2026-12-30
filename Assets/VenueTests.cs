using UnityEngine;
using System.Collections;
public partial class Town{
 IEnumerator VerifyVenues(){
  s=new RunState{cash=25000,seed=309,intro=true};s.Init();s.Apply(5);s.Venture(0);s.Venture(1);
  s.Expand(0,false);for(int i=1;i<=10;i++)s.Launch(i);
  s.Group(0,0);s.Rest();s.Advance(180);s.x=670;s.y=611;Snap();
  bool record=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-townClip")>=0;
  if(record){roomFilm=true;filming=true;Time.captureFramerate=24;StartCoroutine(Record());}
  VisitPlace(1);
  float end=clock+10;
  while(room==null&&clock<end)yield return null;
  if(room==null)throw new System.Exception("Café entrance failed");
  yield return new WaitForSeconds(.89f);yield return new WaitForEndOfFrame();Capture("Venue1");
  foreach(int action in new[]{0,1,2,4}){
   if(action==2){end=clock+10;while(routeLeg!=2&&clock<end)yield return null;}
   if(action==4){end=clock+7;while(sit<.99f&&clock<end)yield return null;if(sit<.99f)throw new System.Exception("Guest failed to sit");yield return new WaitForEndOfFrame();Capture("Dining");}
   ApproachDesk(action);end=clock+7;
   while(confirm!=action&&clock<end)yield return null;
   if(confirm!=action)throw new System.Exception("Station "+action+" blocked");
   yield return new WaitForSeconds(action==4?1.4f:.5f);yield return new WaitForEndOfFrame();Capture("Station"+action);
   acting=confirm;confirm=-1;actionStart=clock;
   yield return new WaitForSeconds(1.15f);Debug.Log("Station "+action+" • "+result);
   if(!s.Balanced())throw new System.Exception("Room accounting");
  }
  var cafe=s.outlets[s.Site(1)];
  if(cafe.resource!=2||cafe.visits!=1||s.hostTrust[1]!=8||cafe.work!=2-cafe.sold)throw new System.Exception("Café mismatch");
  yield return new WaitForEndOfFrame();Capture("CafeResult");
  int previousGuest=guest;
  s.Staffing(s.Site(1),0);
  end=clock+19;
  while(clock<end&&(previousGuest==guest||routeLeg!=2||lineWalk==null||workerWalk==null||Vector3.Distance(lineWalk.point,lineWalk.goal)>.12f))yield return null;
  if(guest==previousGuest||workerWalk==null||lineWalk==null||routeLeg!=2||Vector3.Distance(lineWalk.point,lineWalk.goal)>.13f)throw new System.Exception("Queue or employee blocked");
  yield return new WaitForEndOfFrame();Capture("CafeTeam");
  Debug.Log("Staff and waiting line passed");
  if(record){filming=false;yield return null;}
  ExitRoom();yield return null;
  foreach(int k in new[]{11,12,13,2,3,4,5,6,7,8,9,10,14,15}){
   EnterRoom(k);yield return new WaitForSeconds(.38f);yield return new WaitForEndOfFrame();Capture("Venue"+k);
   if(k is 7 or 8 or 11 or 15){here=aim=Approach(4);angle=180;confirm=4;yield return new WaitForSeconds(.86f);yield return new WaitForEndOfFrame();Capture("Host"+k);}
   ExitRoom();yield return null;
  }
  if(record){filming=false;yield return null;}
  Debug.Log("Managed bytes after venue loop "+System.GC.GetTotalMemory(false)+" • allocated "+UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong());
  Debug.Log("Venue walkthrough passed • 15 rooms • café sales "+cafe.sold);
  Application.Quit();
 }
}
