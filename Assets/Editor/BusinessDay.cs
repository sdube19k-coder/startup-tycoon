using System;
using UnityEngine;
public static class BusinessDay{
 static void Expect(bool ok,string key){if(!ok)throw new Exception("Business day failed • "+key);}
 static void Until(RunState t,int h){int dt=h*60-t.sim.minute;Expect(dt>=0,"missed "+h);t.Advance(dt);Expect(t.Hour==h,"clock "+h);}
 static void Reconcile(RunState t){
  Expect(t.Balanced(),"accounting identity");
  foreach(int length in new[]{1,7,30,365})for(int i=-1;i<t.sim.funds.Length;i++){
   var z=t.Summary(length,i);var a=t.Report(length,i);
   Expect(a.sales==z[0]&&a.spend==z[1]&&a.Net==z[0]-z[1]&&a.CashChange==z[2],"statement reconciliation");
   if(i>=0)Expect(a.Equity==t.sim.equity[i],"balance sheet");
  }
  for(int i=0;i<t.sim.journal.Count;i++){
   var e=t.sim.journal[i];
   Expect(e.id==i+1&&e.day>0&&e.unit>=0&&e.unit<t.sim.funds.Length&&!String.IsNullOrEmpty(e.memo),"posted transaction");
  }
 }
 public static void Run(){
  var t=new RunState{seed=73,cash=6000};t.Init();t.Apply(5);t.Venture(0);t.Venture(1);t.Rest();
  int day=t.day;Expect(t.Hour==7&&!t.OpenNow,"opening hours");t.Operation(2);Expect(t.sim.hunger==0&&t.TimeLabel=="07:30","breakfast");
  t.Schedule(5,11);Until(t,8);t.Apply(6);t.Employ(0);Expect(t.stock==10&&t.Worker(0)!=null,"ordering");
  t.Apply(10);t.FillAll();t.Apply(2);
  Expect(t.Hour==9&&t.OpenNow&&t.Working(0),"shop opening");
  int i=t.Wants(0);t.tags[i]=1;int before=t.Value;int initial=t.sim.net[1];t.Checkout();
  Expect(t.units==1&&t.cogs==before-t.Value&&t.sim.net[1]==initial+1-t.cogs,"checkout and inventory");
  t.Apply(7);Until(t,11);t.CallClient(5,false);
  Expect(t.follow[5]==day+3&&t.sim.people[5].meeting==0,"client call");
  Until(t,13);int skill=t.Worker(0).skill;t.Operation(7,0);
  Expect(t.Worker(0).skill==skill+1,"performance training");
  Until(t,15);int money=t.cash;var revenue=t.Summary(1,0)[0];t.AtStation(13,0,-1,0,-1);
  Expect(t.cash==money+RunState.rules.loan&&t.due==day+7&&t.Summary(1,0)[0]==revenue&&t.sim.owed[0]==t.debt,"loan accounting");
  Until(t,17);Expect(!t.Working(0)&&!t.Attended(13),"closing hours");
  t.NegotiateSupply();Expect(t.lastDeal[12]==day,"negotiation");
  Until(t,20);Reconcile(t);t.Apply(20);Expect(t.Home,"return home");t.Rest();
  Expect(t.day==day+1&&t.Hour==7&&t.sim.journal.Exists(e=>e.day==day&&e.memo.StartsWith("Payroll "))&&t.sim.journal.Exists(e=>e.day==day&&e.memo=="Rent and utilities"),"overnight");
  t.Apply(21);t.Apply(9);Expect(t.debt==0&&t.sim.owed[0]==0,"repayment");
  Reconcile(t);Debug.Log("Continuous business day passed • 07:00 to next morning");
  var q=new RunState{seed=93,cash=5000};q.Init();q.Apply(5);int cash=q.cash,net=q.NetWorth;
  q.PlaceOrder(2,true);int due=q.Payable;
  Expect(due>0&&q.cash==cash&&net==q.NetWorth&&q.Value==due&&q.stock==0&&q.sim.owed[1]==due,"credit order");
  q.Advance(180);Expect(q.stock==2&&q.Held==2,"invoice receipt");
  for(int d=0;d<4;d++)q.Rest();
  Expect(q.Payable>due&&q.VendorLimit==0,"overdue block");
  int id=q.purchaseNo;q.PlaceOrder(1,true);Expect(q.purchaseNo==id,"denied credit");
  int owed=q.Payable;cash=q.cash;q.PaySupplier();Expect(q.cash==cash-owed&&q.Payable==0&&q.sim.owed[1]==0&&q.VendorLimit>0,"settlement");
  Reconcile(q);Debug.Log("Payables, overdue fee and financial statements passed");
 }
}
