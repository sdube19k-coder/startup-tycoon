using System;
using UnityEngine;
public static class LifeChecks{
 static void Test(bool ok,string message){if(!ok)throw new Exception("Life check "+message);}
 static RunState Start(){
  var a=new RunState{cash=3000,seed=78};a.Init();a.Apply(5);return a;
 }
 public static void Run(){
  var a=Start();var b=Start();
  int before=a.cash;int rent=a.HomeCost;
  a.Wear(1);a.Wear(0);a.Wear(1);Test(a.jacket==1&&a.cash==before-35&&a.HasStyle(1),"wardrobe");
  a.HousingAction(0);Test(a.renting&&a.HomeCost==rent+4,"lease");
  a.Personal(0);a.Personal(2);a.Personal(3);a.Personal(4);
  Test(a.fitness==1&&a.apartment&&!a.renting&&a.furnished&&a.vehicle&&a.HomeCost==rent,"lifestyle");
  Test(a.Report(1,1).spend==0&&a.Report(1,0).spend==61,"personal books");
  a.sim.stress=67;a.Personal(1);Test(a.sim.stress<67,"recreation");
  a.Rest();b.HousingAction(1);b.HousingAction(2);
  Test(a.lastSleep==9&&b.lastSleep==5&&b.nightShifts==1&&b.sleepHours==9&&a.sim.energy>b.sim.energy&&b.DevCost>a.DevCost&&a.sim.health>b.sim.health,"night work");
  int food=b.sim.hunger;b.Advance(120);Test(b.sim.hunger>food,"hunger");
  b.Operation(2);Test(b.sim.hunger<food,"meal");
  for(int j=0;j<=4;j++){a.Apply(j);b.Apply(j);}
  Test(a.ratings[0]>b.ratings[0]&&a.Balanced()&&b.Balanced(),"work quality");
  Debug.Log("Life checks passed");
 }
}
