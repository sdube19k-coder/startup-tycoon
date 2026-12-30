using System;
public partial class RunState{
 public bool renting;
 public int sleepHours=9,lastSleep=9,nightShifts;
 public int Fatigue=>Math.Max(0,7-lastSleep);
 public string Housing=>apartment?"Owned apartment":renting?"Rented studio":"Shared room";
 public string HousingAction(int cmd){
  if(Inside)return "Leave work first";
  if(cmd==0){
   if(apartment)return "You own an apartment";
   if(!renting&&sim.funds[0]<20)return "Need $20 to move in";
   if(!renting)Record(0,"Move in",-20,cost:20);
   renting=!renting;Advance(60);return renting?"Studio rented • $4 extra daily":"Back in a shared room";
  }
  if(cmd==1){sleepHours=sleepHours==9?5:sleepHours+2;return sleepHours==5?"Short sleep affects tomorrow’s work":"Schedule updated";}
  if(cmd==2){
   if(sim.minute>rules.dayEnd-30)return "Too late to start. Rest normally.";
   Rest();return "Slept "+lastSleep+" hours";
  }
  return "Choose a schedule";
 }
 void RecoverOvernight(){
  var m=sim;
  lastSleep=sleepHours is 5 or 7 or 9?sleepHours:9;
  int overtime=9-lastSleep;
  if(overtime>0){
   int pay=overtime*(6+Math.Min(5,m.skill[5]/4));
   Record(0,"Evening freelance",pay,earn:pay);nightShifts++;
  }
  m.health=Math.Clamp(m.health+(m.hunger>85?-3:1)-Fatigue*2,1,100);
  m.stress=Math.Clamp(m.stress-18-(furnished?8:0)-(renting?5:0)+overtime*7,0,100);
  m.energy=Math.Clamp(52+m.health/2+fitness/3+(furnished?10:renting?6:0)-overtime*12,1,100);
  m.hunger=12+overtime*4;sleepHours=9;
 }
}
public partial class Town{
 void HousingPanel(){
  Sheet("Sleep & rent",s.Housing+"   /   "+Money(s.HomeCost)+" daily living costs");
  Row(-1,211,55,"Last sleep","Energy","Health","Stress");
  Row(0,267,65,s.lastSleep+"h",""+s.sim.energy,""+s.sim.health,""+s.sim.stress);
  if(!s.apartment&&Button(s.renting?"Return to shared room":"Rent a studio   $20 + $4 daily",355,false))Managed(s.HousingAction(0));
  Txt(s.apartment?"Owned housing saves $2 per day. Furnishings improve recovery.":"A rented studio improves recovery and reduces stress.",55,467,610,99,25);
  Row(-1,599,52,"Sleep","Night work","Extra pay");
  int hours=9-s.sleepHours;
  Row(0,652,62,s.sleepHours+"h",hours+"h",Money(hours*(6+UnityEngine.Mathf.Min(5,s.sim.skill[5]/4))));
  if(Tap("Set hours",55,744,297))Managed(s.HousingAction(1));
  if(Tap("End day",365,744,297,true))Managed(s.HousingAction(2));
  Txt(info==""?"Less sleep trades recovery for freelance pay. Five hours lowers tomorrow’s work quality. The plan resets each morning.":info,55,859,610,166,24,"FFDC61");
  if(Button("Back",1063,false))Visit(64);
 }
}
