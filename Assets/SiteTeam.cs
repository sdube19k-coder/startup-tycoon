using System;
public partial class RunState {
 public static readonly string[] Roles={"","Cook","Driver","Agent","Machinist","Builder","Stylist","Trainer","Mechanic","Engineer","Housekeeper"};
 public static readonly string[] TeamNames={"","Ira","Sahil","Maya","Dev","Farhan","Aditi","Tanvi","Ajay","Kiran","Neha"};
 public string Staffing(int index,int cmd){
  if(Inside||index<0||index>=outlets.Count)return "Choose a company";
  var o=outlets[index];int u=o.id;
  if(o.closed||o.kind<1||o.kind>10)return "Select a trading industry";
  if(cmd==0&&o.wage==0){
   if(sim.funds[u]<35||o.arrears>0)return "Need $35 locally and current debt";
   Record(u,"Recruit "+Roles[o.kind],-15,cost:15);
   o.morale=80;o.stamina=100;o.absent=false;o.outputAtDawn=o.absences=o.tenure=0;
   o.wage=10+o.kind%4;o.shiftStart=9;o.nextTask=Now+60;o.skill=1;o.output=0;o.paused=false;o.lastTask="Starts next shift hour";
   return TeamNames[o.kind]+" hired";
  }
  if(o.wage==0)return "Hire first";
  if(cmd==1){o.paused=!o.paused;return o.paused?"Paid leave":"Shift enabled";}
  if(cmd==2){o.shiftStart=o.shiftStart==9?12:9;return "Shift changed";}
  if(cmd==3&&o.skill<3&&sim.funds[u]>=35){
   Record(u,"Industry training",-25,cost:25);o.skill++;o.wage+=2;o.nextTask=Math.Max(o.nextTask,Now+120);
   return "Faster service • wage up $2";
  }
  if(cmd==5&&o.bonusDay!=day&&sim.funds[u]>=10){Record(u,"Team bonus",-10,cost:10);o.bonusDay=day;o.morale=Math.Min(100,o.morale+14);return "Bonus paid";}
  if(cmd==4&&sim.funds[u]>=o.wage*2){
   Record(u,"Final pay and severance",-2*o.wage,cost:2*o.wage);o.wage=0;o.lastTask="Position vacant";return "Contract ended";
  }
  return "Check local funds and skill";
 }
 public int NextAssignment(Outlet o)=>o.kind switch{
  1=>o.used>=3?-1:o.quality<40?3:o.work>0?2:o.resource>=2?1:0,
  2=>o.quality<20?3:o.work==0?1:o.resource<o.contract?0:2,
  3=>o.resource==0?-1:o.quality<35?3:o.work==0?1:o.last!=day?2:-1,
  4=>o.quality<45?3:o.work>0?2:o.resource==0?0:1,
  5=>o.quality<25?3:o.contract==0?1:o.resource==0?0:2,
  6=>o.quality<40?3:day/7%2==1?o.work==0?1:2:o.resource==0?0:2,
  7=>o.quality<=15?3:o.clients>0?2:o.resource>0&&o.last!=day?1:o.resource<12?0:-1,
  8=>o.work==100?3:o.contract==0?1:o.resource==0?0:2,
  9=>o.quality<40?3:o.work>0?1:o.resource>0?2:0,
  10=>o.clients>0?2:o.resource>0&&Hour>=12?1:o.work+o.resource<4?0:-1,
  _=>-1};
 void ReviewShift(Outlet o){
  int tasks=o.output-o.outputAtDawn;o.outputAtDawn=o.output;o.tenure++;
  o.stamina=Math.Clamp(o.stamina+(o.paused||o.absent?26:9-2*tasks),0,100);
  int shortfall=sim.funds[o.id]<0?16:0;
  o.morale=Math.Clamp(o.morale+(o.paused?7:o.stamina<30?-6:tasks>0?1:-1)-shortfall,0,100);
  if(o.morale<15){
   o.wage=0;o.absent=false;o.lastTask="Resigned";sim.alert=TeamNames[o.kind]+" resigned";return;
  }
  o.absent=Roll(7230+o.id,100)>=Math.Clamp(47+o.morale/3+o.stamina/4,40,99);
  if(o.absent){o.absences++;o.lastTask="Absent today";}
 }
 void RunShift(Outlet o){
  if(o.closed||o.wage==0||o.absent||o.paused||Hour<o.shiftStart||Hour>=o.shiftStart+8||Now<o.nextTask||!Attended(o.kind))return;
  if(sim.funds[o.id]<o.Fixed||o.arrears>0){o.lastTask="Awaiting funds";return;}
  int cmd=NextAssignment(o);if(cmd<0){o.lastTask="Waiting for work";return;}
  o.station=cmd;o.lastTask=ProcessSite(o.kind,cmd,true);
 }
}
public partial class Town{
 void TeamPanel(){
  var o=s.outlets[groupSite];int k=o.kind;
  Sheet(RunState.Industries[k]+" staff","Local cash "+Money(s.sim.funds[o.id])+"   /   "+RunState.Roles[k]);
  Row(-1,223,61,"Name","Wage/day","Skill","Tasks");
  Row(0,286,73,RunState.TeamNames[k],Money(o.wage),o.wage==0?"—":o.skill+" / 3",o.output.ToString());
  if(o.wage==0){
   Txt("Hire a specialist to run this site during an eight-hour shift. They use local cash for supplies. Sales depend on buyers.",60,385,600,210,24);
   if(Button("Hire $15    /    "+Money(10+k%4)+" daily",635))Managed(s.Staffing(groupSite,0));
  }else{
   Txt(o.shiftStart+":00 – "+(o.shiftStart+8)+":00   /   "+(o.absent?"Absent":o.paused?"Paid leave":"Scheduled"),52,376,616,60,24);
   Txt(o.lastTask??"",54,442,612,88,23,"FFDC61");
   if(Tap(o.paused?"Resume":"Paid leave",55,542,298))Managed(s.Staffing(groupSite,1));
   if(Tap("Swap shift",365,542,298))Managed(s.Staffing(groupSite,2));
   if(Button("Train $25    /    Wage +$2",650,false))Managed(s.Staffing(groupSite,3));
   if(Button("End contract   "+Money(2*o.wage),760,false))Managed(s.Staffing(groupSite,4));
  }
  if(o.wage>0){
   Txt("Morale "+o.morale+"   /   Energy "+o.stamina+"   /   Absences "+o.absences,52,846,615,60,22);
   if(Tap("Bonus $10",54,922,206))Managed(s.Staffing(groupSite,5));
  }
  Txt(info,o.wage>0?270:60,909,o.wage>0?390:600,119,21,"FFDC61");
  if(Button("Back",1066,false))Visit(68);
 }
}
