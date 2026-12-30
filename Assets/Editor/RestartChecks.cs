using System;
using System.IO;
using UnityEngine;

// Run Prepare, Resume and Verify in separate batch editor sessions, in that order.
public static class RestartChecks{
 static string Setup(){
  RunState.LoadRules();
  string dir=Path.GetFullPath("Build/Sim/RestartQA");
  Directory.CreateDirectory(dir);
  RunState.testPath=Path.Combine(dir,"sandbox.json");
  return dir;
 }
 const long Epoch=635400000000000000L;
 static long Later=>Epoch+TimeSpan.FromMinutes(4*RunState.rules.realMinutesPerHour).Ticks;
 static void Require(bool ok,string note){if(!ok)throw new Exception("Restart check failed • "+note);}
 static void Compare(RunState a,string path){
  var source=File.ReadAllText(path);string actual=JsonUtility.ToJson(a);
  if(source==actual)return;
  int offset=0;
  while(offset<Math.Min(source.Length,actual.Length)&&source[offset]==actual[offset])offset++;
  File.WriteAllText(path+".actual",actual);
  throw new Exception("Restart payload mismatch at "+offset);
 }
 public static void Prepare(){
  string dir=Setup();
  var a=new RunState{cash=50000,seed=473,day=1};a.Init();a.Apply(5);a.Venture(0);a.Venture(1);
  a.Expand(0,false);a.Direct(0,0);a.Direct(0,1);
  for(int k=1;k<=10;k++)a.Launch(k);
  a.Group(0,0);a.Group(2,0);a.Rest();
  a.Employ(0);a.sim.autoBuy=true;a.Staffing(a.Site(1),0);a.SecureFixture();
  a.scopes[0].billing=3;a.sim.priceOffer=a.sim.clientBudget;a.Venture(3);
  Require(a.scopes[0].prepaid>0,"outstanding advance");
  a.StartCampaign(3,0,5,2);a.Venture(4,1);
  Require(a.Latest!=null&&a.CargoAt(1)!=null,"campaign and shipment");
  a.vendor[2]=2;a.orderSize[2]=3;a.PlaceOrder(2,true);
  a.Schedule(4,10);a.Contact(2,0,1,"Check stock");a.CheckIn(1);
  a.OpenCase(2,a.outlets[0].id,"Queue timeout");a.CRM(3,0);
  Require(a.agreements.Count>0&&a.cases.Count>0,"CRM fixture");
  a.Wear(2);a.HousingAction(1);a.BankAction(0);a.BankAction(2);Require(a.savings==25&&a.monthlySavings==25,"savings fixture");
  a.lastUtc=Epoch;a.Save();
  Require(a.Payable>0&&a.outlets.Count==12&&a.sim.team.Count==1&&a.sim.buildStage!=0&&a.bondFace>0&&a.sim.lots.Exists(l=>l.arrival>0),"fixture contents");
  File.WriteAllText(Path.Combine(dir,"before.json"),JsonUtility.ToJson(a));
  int count=a.sim.journal.Count;
  a.Offline(Later);Require(a.sim.journal.Count>count&&a.Balanced(),"reference progression");
  File.WriteAllText(Path.Combine(dir,"after.json"),JsonUtility.ToJson(a));
  Debug.Log("Restart PREPARED • "+count+" entries • expected "+a.sim.journal.Count);
 }
 static void SecureFixture(this RunState a){
  a.Security(0);a.Security(2);a.Apply(9);a.Venture(2,0);a.Venture(3);
 }
 public static void Resume(){
  string dir=Setup();var a=RunState.Load();Compare(a,Path.Combine(dir,"before.json"));
  a.Offline(Later);Compare(a,Path.Combine(dir,"after.json"));a.Save();
  Debug.Log("Restart RESUMED • full state matched before and after four offline hours");
 }
 public static void Verify(){
  string dir=Setup();var a=RunState.Load();string expected=Path.Combine(dir,"after.json");
  Compare(a,expected);Require(a.Offline(Later)==""&&a.Offline(Later-1)=="","duplicate income");Compare(a,expected);
  File.WriteAllText(RunState.testPath+".tmp","{");
  Compare(RunState.Load(),expected);
  File.Copy(RunState.testPath,RunState.testPath+".tmp",true);
  File.WriteAllText(RunState.testPath,"interrupted");
  Compare(RunState.Load(),expected);
  a.Save();Require(RunState.Load().Balanced(),"recovery");
  Debug.Log("Restart VERIFIED • no duplicate journal, inventory, income or progression • temporary recovery passed");
 }
}
