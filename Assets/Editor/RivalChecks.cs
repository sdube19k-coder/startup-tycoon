using System;
using UnityEngine;
public static class RivalChecks{
 static void Test(bool ok,string label){if(!ok)throw new Exception("Rival check "+label);}
 static RunState Fresh(){
  var t=new RunState{seed=44,cash=2000};t.Init();t.served=100;return t;
 }
 public static void Run(){
  var a=Fresh();var b=Fresh();b.sim.skill[1]=50;
  foreach(var t in new[]{a,b}){
   for(int i=0;i<5;i++)t.sim.available[i]=1;
   for(int j=0;j<3;j++){
    var r=t.Competitor(j);Test(r.cash==r.startingCash&&r.region==j&&r.storeType=="Grocer"&&r.strategy!=null,"identity");
    Array.Clear(r.inventory,0,5);Array.Clear(r.values,0,5);r.stock=r.book=0;r.slowDays=1;
   }
   t.SimulateRivalsForTest();int units=0;
   for(int j=0;j<3;j++){
    var r=t.Competitor(j);units+=r.stock;
    Test(r.cash+r.book+r.cost==r.startingCash&&r.adSpend==r.adBudget&&r.ad>0,"budget");
   }
   Test(units==5&&Array.TrueForAll(t.sim.available,x=>x==0),"finite supply");
  }
  Test(a.sim.rival.book==b.sim.rival.book&&a.sim.rival.book>0,"independent price");
  var f=Fresh();f.day=7;var firm=f.sim.rival;firm.cash=700;firm.sales=4;int markup=firm.markup;
  f.SimulateRivalsForTest();Test(firm.branches==2&&firm.staff==2&&firm.quality==3&&firm.reputation==6&&firm.markup>markup,"expansion");
  var c=Fresh();c.served=0;c.sim.customerSales=4;c.west.sales=6;Test(c.Share(-1)==40&&c.Share(1)==60,"market share");
  int sales=0;
  for(int n=1;n<=12;n++){
   var t=Fresh();t.seed=n;t.served=0;t.Rest();
   for(int j=0;j<3;j++){
    var r=t.Competitor(j);
    Test(r.startingCash+new[]{220,150,200}[j]+r.revenue-r.cost==r.cash+r.book,"financial identity");
    if(r.sales>0){Test(t.CustomerBase(j)>0&&r.revenue>0,"loyalty");sales+=r.sales;}
   }
  }
  Test(sales>0,"orders");Debug.Log("Rival supply, investment and share passed");
 }
}
