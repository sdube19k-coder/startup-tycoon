using System;
public partial class RunState {
 public bool vehicle,apartment,furnished;
 public int fitness,protection,defaults;
 public int[] experience=new int[9],ratings=new int[9],trust=new int[9];
 public static string[] Careers={"SuperMart shift","Courier run","Barista","Bank audit","Property agent","Software","Freelance","Sales","Management"};
 public static int[] Subjects={6,1,8,2,0,5,9,0,4};
 public int Rank(int i)=>Math.Min(3,experience[i]/4);
 public int HomeCost=>Math.Max(0,Index(rules.living)+(vehicle?2:0)+(renting?4:0)-(apartment?2:0));
 public string Personal(int cmd){
  if(Inside)return "Leave work first";
  int n=cmd switch{0=>6,1=>10,2=>450,3=>90,4=>140,_=>0};
  if(n>cash&&cmd!=5)return "Insufficient funds";
  if(cmd==0){Post(0,"Gym",-n,cost:n);fitness=Math.Min(30,fitness+1);sim.health=Math.Min(100,sim.health+6);Advance(60);return "Workout completed";}
  if(cmd==1){Post(0,"Recreation",-n,cost:n);sim.stress=Math.Max(0,sim.stress-30);Advance(90);return "Stress reduced";}
  if(cmd==2&&!apartment){Post(0,"Apartment",-n,plant:n);renting=false;apartment=true;Advance(120);return "Housing cost reduced by $2";}
  if(cmd==3&&apartment&&!furnished){Post(0,"Furnishings",-n,plant:n);furnished=true;Advance(60);return "Better recovery during sleep";}
  if(cmd==4&&!vehicle){Post(0,"Van",-n,plant:n);vehicle=true;Advance(60);return "Lower freight and faster courier trips";}
  if(cmd==5&&vehicle){Post(0,"Sell van",70,plant:-140,cost:70);vehicle=false;return "Van sold";}
  return "Check ownership requirements";
 }
 public string CareerWork(int i,int choice){
  if(Inside||i<5||i>8||choice<0||choice>2)return "Invalid assignment";
  if(Hour<8||Hour>17)return "Work starts 08:00–17:59";
  if(sim.skill[Subjects[i]]<i-4)return "Train "+(i-4)+" points first";
  int k=Roll(909+i,3);
  bool ok=choice==k;
  int pay=(ok?new[]{76,68,70,86}[i-5]:18);
  return Finish(Careers[i],pay,210,Subjects[i],ok?0:3);
 }
 public string WindDown(int i){
  if(Inside||i>=outlets.Count||i<0)return "Choose a location";
  var o=outlets[i];int id=o.id;
  if(o.closed)return "Already closed";
  if(sim.owed[id]>0||sim.funds[id]+Recovery(o)<0)return "Settle debt and any cash deficit first";
  int goods=sim.book[id],plant=sim.plant[id],recovery=(goods+plant)/2;
  Post(id,"Liquidation",recovery,goods:-goods,plant:-plant,cost:goods+plant-recovery);
  Array.Clear(o.shelf,0,5);o.manager=0;o.closed=true;
  if(sim.funds[id]>0)Transfer(id,0,sim.funds[id]);
  if(o.kind==11)foreach(var sub in outlets)if(sub.parent==id)Control(sub,0,"HQ closed");
  Control(o,0,"Closed");
  return "Closed • recovered $"+recovery;
 }
}
