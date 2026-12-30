using System;
using System.Collections.Generic;
using UnityEngine;
using static RunState;
public static class Verification{
 static void Assert(bool valid,string detail){
  if(!valid)throw new Exception("Audit check failed • "+detail);
 }
 static RunState Store(int seed=400){
  var a=new RunState{seed=seed,cash=9000};a.Init();a.Apply(5);return a;
 }
 public static void Retail(){
  var a=Store();var groups=new HashSet<string>();var names=new HashSet<string>();
  for(int i=0;i<5;i++){
   Assert(groups.Add(Category[i])&&names.Add(Products[i]),"SKU "+i);
   a.sim.available[i]=20;
   Assert(a.Buy(i,8)&&a.reserve[i]==8&&a.sim.available[i]==12,"purchase "+i);
   Assert(a.Fill(i)==a.Slots&&a.rack[i]==4&&a.Fill(i)==0,"shelf "+i);
   Assert(!a.DueForOrder(i),"excess");
  }
  int cash=a.cash;a.sim.available[0]=0;
  Assert(!a.Buy(0,1)&&a.cash==cash&&a.Held==40,"supplier unavailable");
  a.sim.available[0]=40;
  Assert(a.Buy(0,10)&&a.Buy(0,10)&&a.Held==rules.capacity&&!a.Buy(0,1),"capacity");
  int goods=a.Value,loss=a.sim.stockLoss;
  a.WriteOff(0);Assert(a.stock==59&&goods-a.Value==a.sim.stockLoss-loss&&a.Balanced(),"damage");
  var d=Store();d.Buy(0,2);d.Buy(4,1);d.FillAll();
  int value=d.StockValue(0);
  for(int day=1;day<rules.shelfLife[0];day++)d.Rest();
  Assert(d.stock==3&&d.sim.stockLoss==0,"remaining shelf life");d.Rest();
  Assert(d.stock==1&&d.rack[4]==1&&d.sim.stockLoss==value&&d.Balanced(),"expiry");
  var x=Store();x.Employ(0);x.sim.autoBuy=true;
  for(int i=0;i<5;i++)x.reorder[i]=-1;
  x.reorder[2]=0;x.orderSize[2]=4;x.vendor[2]=1;
  Assert(x.ContractCost(2,1)<x.ContractCost(2,0)&&x.ContractCost(2,0)<x.ContractCost(2,2),"quotes");
  x.Advance(600-x.sim.minute);
  Assert(x.purchaseNo==1&&x.Held==4&&x.stock==0&&!x.DueForOrder(2)&&x.sim.lots[0].source==1,"auto threshold");
  x.sim.autoBuy=false;x.Advance(300);
  Assert(x.sim.lots.Exists(l=>l.sku==2&&l.arrival==0)&&x.Balanced(),"growers delivered");
  Debug.Log("Audit retail stock, purchase, damage, capacity, threshold and expiry passed");
  var b=Store(78);b.Apply(6);b.FillAll();b.Apply(10);b.Apply(2);
  var ids=new HashSet<int>();names.Clear();
  foreach(var card in b.sim.people)Assert(ids.Add(card.id)&&!String.IsNullOrEmpty(card.name)&&names.Add(card.name),"duplicate contact");
  Assert(ids.Count==10,"contact count");
  bool preference=false,skip=false;
  for(int k=0;k<120;k++){
   var customer=b.sim.people[b.Shopper(k)];
   if(b.Roll(45+k,100)<40){customer.likes=2;Assert(b.Wants(k)==2,"preference");preference=true;}
   if(b.Roll(519+k,3)==0){
    customer.interval=2;customer.satisfaction=12;
    Assert(b.Reason(k)=="Skipped","off schedule");customer.interval=1;
    Assert(b.Reason(k)!="Skipped","scheduled");customer.satisfaction=55;skip=true;
   }
  }
  Assert(preference&&skip,"sampling");
  int sku=b.Wants(0);var p=b.sim.people[b.Shopper(0)];
  p.income=6;Assert(b.Limit(0)<=b.Index(6),"budget cap");
  p.income=70;p.sensitivity=0;int high=b.Limit(0);p.sensitivity=5;Assert(b.Limit(0)==high-5,"sensitivity");
  int low=b.Limit(0);p.loyalty=12;Assert(b.Limit(0)==low+3,"loyalty");
  var wait=b.sim.people[b.Shopper(2)];wait.patience=1;wait.income=80;
  b.tags[b.Wants(2)]=5;Assert(b.Reason(2)=="Left","short patience");
  wait.patience=80;Assert(b.Reason(2)!="Left","long patience");
  b.tags[sku]=7;p.loyalty=0;
  for(int j=0;j<3;j++)b.Competitor(j).closed=true;
  b.sim.discount=true;int prior=b.cash;int mood=p.satisfaction;
  b.Checkout();Assert(b.cash-prior==5&&p.satisfaction==mood+4&&p.loyalty==1,"discount checkout");
  int second=b.Shopper(1);mood=b.sim.people[second].satisfaction;
  b.tags[b.Wants(1)]=500;b.Checkout();
  Assert(b.sim.people[second].satisfaction==mood-5&&b.Balanced(),"refusal feedback");
  Debug.Log("Audit identity, income, preferences, sensitivity, loyalty, frequency, satisfaction, patience and discounts passed");
 }
 public static void Persistence(){
  var a=Store();a.Venture(0);a.Venture(1);a.Venture(2,1);a.Venture(3);
  a.Apply(9);a.Security(0);a.Security(2);a.Venture(12);
  a.Schedule(1,17);a.sim.people[1].satisfaction=29;a.sim.people[1].stamps=2;
  a.x=178;a.y=567;a.shifts=6;a.sim.skill[3]=8;a.sim.stress=37;
  a.vendor[1]=2;a.orderSize[1]=5;a.PlaceOrder(1);a.Advance(17);
  Assert(a.sim.buildStage>0&&a.debt>0&&a.shares>0&&a.bondFace>0&&a.history.Count>0,"populated save fixture");
  a.Save();var b=RunState.Load();
  Assert(b.x==178&&b.y==567&&b.sim.stress==37&&b.cash==a.cash&&b.NetWorth==a.NetWorth,"player finances");
  Assert(b.sim.people[1].meeting==a.sim.people[1].meeting&&b.sim.people[1].satisfaction==29&&b.sim.people[1].stamps==2,"customers");
  Assert(b.history.Count==a.history.Count&&b.history[b.history.Count-1].reason==a.history[a.history.Count-1].reason,"CRM");
  Assert(b.sim.buildStage==a.sim.buildStage&&b.sim.clientBudget==a.sim.clientBudget&&b.sim.lead==1,"active contract");
  Assert(b.debt==a.debt&&a.due==b.due&&a.sim.interest==b.sim.interest,"loan terms");
  Assert(b.bondFace==a.bondFace&&b.sim.fundUnits==1&&b.shareBasis==a.shareBasis,"securities");
  Assert(b.sim.mood==a.sim.mood&&b.sim.supply==a.sim.supply&&b.sim.market[0]==a.sim.market[0],"economy");
  for(int i=0;i<3;i++)Assert(JsonUtility.ToJson(a.Competitor(i))==JsonUtility.ToJson(b.Competitor(i)),"competitor "+i);
  Assert(b.shifts==6&&b.sim.skill[3]==8&&a.Now==b.Now&&b.vendor[1]==2&&b.orderSize[1]==5&&b.Balanced(),"progression, time and settings");
  a.Advance(60);b.Advance(60);
  Assert(b.stock==5&&a.stock==b.stock&&a.Now==b.Now&&a.cash==b.cash&&a.Balanced()&&b.Balanced(),"delivery after reload");
  Debug.Log("Audit 11 save domains and in-flight order continuation passed");
 }
}
