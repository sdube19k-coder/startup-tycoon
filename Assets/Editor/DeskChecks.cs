using System;
using UnityEngine;
public static class DeskChecks{
 static void Test(bool ok,string note){if(!ok)throw new Exception("Desk check "+note);}
 static RunState Start(){
  var s=new RunState{cash=6000,seed=211};s.Init();s.Venture(1);return s;
 }
 public static void Run(){
  var s=Start();int start=s.cash,price=s.Rate(0,s.day)+s.Freight;
  s.Venture(4);Test(s.cash==start-price&&s.lots[0]==0&&s.sim.transit[0]==1,"landed cost");
  s.Advance(90);int mark=s.Mark(0);s.Tender(0,0);s.Venture(4);
  Test(s.Mark(0)==mark&&s.Quality(0)==0&&s.CargoAt(0,1).grade==-2,"isolated grade");
  s.Venture(5);Test(s.trades==0,"pending");
  s.Advance(390);int remaining=s.CargoAt(0,1).cost;
  s.Venture(5);Test(s.basis[0]==remaining&&s.Quality(0)==-2&&s.trades==1&&s.Balanced(),"oldest sold");
  s.Rest();Test(s.CargoAt(0).storage==1&&s.SpotMargin(0)==s.ExitPrice(0)-remaining-1,"storage");
  s.sim.available[0]=0;start=s.cash;s.Venture(4);Test(s.cash==start&&s.sim.transit[0]==0,"shortage");
  s.Tender(0,1);int bid=s.deal[0];s.Tender(0,2);Test(bid!=s.deal[0],"counter");
  s.Tender(0,0);s.sim.available[0]=2;s.Venture(4);s.Advance(60);
  int receipt=s.deal[0]*2+1;start=s.cash;
  s.Tender(0,3);Test(s.cash==start+receipt&&s.cargo.Count==0&&s.Balanced(),"mixed contract");
  s.Venture(4);s.Advance(60);s.cargo.Clear();s.Init();Test(s.CargoAt(0).source==-1&&s.Balanced(),"legacy");
  s.Apply(5);s.Operation(16);Test(s.cargo.Count==0&&s.stock==2&&s.Balanced(),"retail transfer");
  var h=Start();h.Employ(2);var e=h.Worker(2);h.Advance(120);
  h.Venture(4);h.Operation(9,2);Test(e.start==720&&e.output==1,"buyer");
  h.Rest();Test(e.shifts.Count==1&&e.shifts[0].output==1&&e.shifts[0].pay==e.wage,"history");
  int loyalty=e.loyalty;h.ReviewShift(2,0);h.ReviewShift(2,1);Test(e.reviewCount==1&&e.loyalty==loyalty+1,"recognition");
  for(int j=0;j<7;j++)h.Rest();
  int skill=e.skill;start=h.cash;h.ReviewShift(2,1);Test(e.skill==skill+1&&h.cash==start-18,"coach");
  e.morale=30;h.Operation(8,2);Test(e.morale==48,"bonus");
  h.Operation(10,2);h.Rest();Test(e.shifts[0].status=="Leave"&&!e.leave,"leave");
  int id=e.id;h.Operation(11,2);Test(h.Worker(2)==null,"terminate");
  h.Employ(2);e=h.Worker(2);Test(e.id!=id&&e.shifts.Count==0,"replace");
  e.wage=1;e.morale=15;h.Rest();Test(h.Worker(2)==null&&h.Balanced(),"quit");
  Debug.Log("Desk and team checks passed");
 }
}
