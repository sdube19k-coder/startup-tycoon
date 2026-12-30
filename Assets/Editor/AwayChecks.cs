using System;
using UnityEngine;
public static class AwayChecks{
 const long Epoch=635400000000000000L;
 static long After(int minutes)=>Epoch+TimeSpan.FromSeconds(minutes*RunState.rules.realMinutesPerHour).Ticks;
 static void Test(bool ok,string note){if(!ok)throw new Exception("Away check "+note);}
 static RunState Store(int seed,int cash=2000,bool inventory=true,bool staff=true){
  var a=new RunState{seed=seed,cash=cash};a.Init();a.Apply(5);
  if(inventory)a.Apply(6);if(staff)a.Employ(0);a.lastUtc=Epoch;return a;
 }
 public static void Run(){
  int paid=0;
  for(int seed=1;seed<=12;seed++){
   var a=Store(seed);var b=Store(seed);
   a.Offline(After(430));b.Advance(430);
   Test(a.Now==b.Now&&a.cash==b.cash&&a.stock==b.stock&&a.Balanced()&&a.stock>=0,"active equivalence");
   Test(JsonUtility.ToJson(a.sim)==JsonUtility.ToJson(b.sim),"same ledger, contacts and inventory");
   Test(a.lastAway.orders==a.sim.customerSales,"summary");
   int sum=0;foreach(var x in a.lastAway.lines)sum+=x.cash;
   Test(sum==a.lastAway.cash,"net cash");
   paid+=a.lastAway.orders;
   string snapshot=JsonUtility.ToJson(a);
   a.Offline(After(429));a.Offline(After(430));
   Test(snapshot==JsonUtility.ToJson(a),"no replay");
  }
  Test(paid>0,"staff sales");
  var stock=Store(44,2000,false);stock.Offline(After(480));Test(stock.sim.customerSales==0&&stock.stock==0,"stock gate");
  var vacant=Store(22,2000,true,false);vacant.Offline(After(480));Test(vacant.stock==10&&vacant.sim.customerSales==0,"vacant");
  var leave=Store(33);leave.Operation(10,0);leave.Offline(After(480));Test(leave.stock==10&&leave.sim.customerSales==0,"leave");
  var poor=Store(63);poor.sim.funds[0]-=poor.cash;poor.sim.equity[0]-=poor.cash;poor.cash=0;poor.Offline(After(300));
  Test(poor.sim.customerSales==0&&poor.stock==10&&poor.Balanced(),"cash gate");
  var a1=Store(47,2000,false,false);a1.PlaceOrder(2,false);a1.lastUtc=Epoch;int t=a1.Now;
  a1.Offline(After(31));Test(a1.Now==t+31&&a1.stock==0,"partial hour");
  a1.Offline(After(181));Test(a1.stock>0&&a1.Balanced(),"delivery");
  var z=Store(9);int limit=RunState.rules.offlineHours;
  try{
   RunState.rules.offlineHours=2;t=z.Now;z.Offline(After(9000));
   Test(z.Now==t+120&&z.lastAway.capped&&z.Offline(After(9000))=="","cap");
  }finally{RunState.rules.offlineHours=limit;}
  var night=Store(11);night.Advance(RunState.rules.dayEnd-night.sim.minute-15);night.Offline(After(30));
  Test(night.lastAway.lines.Exists(x=>x.unit==1&&x.cost>0)&&night.day==2&&night.Balanced(),"overnight rent");
  Debug.Log("Offline equivalence and time gates passed, paid baskets "+paid);
 }
}
