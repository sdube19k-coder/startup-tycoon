using System;
using System.Collections.Generic;
[Serializable] public class AwayLine {
 public int unit,sales,cost,cash,entries;
}
[Serializable] public class AwayPeriod {
 public int from,to,minutes,cash,items,orders,missed;
 public bool capped;
 public List<AwayLine> lines=new();
}
public partial class RunState{
 public long carryTicks;
 public AwayPeriod lastAway;
 public string Offline(long now){
  Init();
  if(now<=lastUtc)return "";
  long elapsed=lastUtc<=0?0:now-lastUtc;
  lastUtc=now;
  if(Inside||elapsed<=0)return "";
  long ticks=Math.Max(1,rules.realMinutesPerHour)*TimeSpan.TicksPerSecond;
  int cap=Math.Max(0,rules.offlineHours)*60;
  long whole=elapsed/ticks,tail=elapsed%ticks+carryTicks;
  whole+=tail/ticks;
  carryTicks=whole>=cap?0:tail%ticks;
  int minutes=(int)Math.Min(whole,cap);
  if(minutes==0)return "";
  var r=new AwayPeriod{minutes=minutes,capped=whole>cap,from=Now};
  int start=sim.journal.Count,before=cash,unitsBefore=stock,completed=sim.customerSales,failed=0;
  foreach(var p in sim.people)failed+=p.missedCalls;
  Advance(minutes,true);
  foreach(var p in sim.people)r.missed+=p.missedCalls;
  r.missed-=failed;r.to=Now;r.cash=cash-before;r.items=stock-unitsBefore;r.orders=sim.customerSales-completed;
  for(int n=start;n<sim.journal.Count;n++){
   var e=sim.journal[n];var line=r.lines.Find(x=>x.unit==e.unit);
   if(line==null){line=new AwayLine{unit=e.unit};r.lines.Add(line);}
   line.entries++;line.sales+=e.earn;line.cost+=e.cost;line.cash+=e.cash;
  }
  lastAway=r;
  return "Away "+minutes+" min • "+r.orders+" store orders • cash change "+r.cash;
 }
}
public partial class Town{
 int awayPage;
 void AwayPanel(){
  var r=s.lastAway;
  if(r==null){Visit(10);return;}
  int pages=System.Math.Max(1,(r.lines.Count+5)/6);
  awayPage=System.Math.Clamp(awayPage,0,pages-1);
  Sheet("While you were away",r.minutes/60+"h "+r.minutes%60+"m simulated"+(r.capped?"   /   Time limit reached":""));
  Row(-1,209,56,"Cash Δ","Stock Δ","Orders","Missed calls");
  Row(0,266,68,Money(r.cash),""+r.items,""+r.orders,""+r.missed);
  Row(-1,361,56,"Account","Sales","Costs","Cash Δ");
  for(int j=0;j<6;j++){
   int n=awayPage*6+j;if(n>=r.lines.Count)break;
   var l=r.lines[n];Row(j,419+j*63,62,s.AccountName(l.unit),Money(l.sales),Money(l.cost),Money(l.cash));
  }
  if(r.lines.Count==0)Txt("No transactions during this period.",58,486,600,120,26);
  if(pages>1&&Button("More accounts   "+(awayPage+1)+" / "+pages,810,false))awayPage=(awayPage+1)%pages;
  Txt("Stock and orders refer to your original shop. Cash includes payments, purchases and transfers.",55,905,609,140,23,"FFDC61");
  if(Button("Continue",1065))Open(-1);
 }
}
