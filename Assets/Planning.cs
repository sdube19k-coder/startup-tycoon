using System;
public partial class RunState {
 public bool rewards,pairs;
 public int[] demandHistory=new int[35];
 public int demandDays;
 public int ForecastUnits(int sku){
  if(demandDays==0)return (Visitors+4)/5;
  int n=0;for(int d=0;d<demandDays;d++)n+=demandHistory[d*5+sku];
  return (n+demandDays-1)/demandDays;
 }
 public int UsableTomorrow(int sku){
  int n=0;foreach(var b in sim.lots)if(b.sku==sku&&b.expires>day+1)n+=b.count;
  return n;
 }
 void RecordDemand(){
  if(!leased)return;
  Array.Copy(demandHistory,0,demandHistory,5,30);
  Array.Clear(demandHistory,0,5);
  for(int k=0;k<Visitors;k++)demandHistory[Wants(k)]++;
  demandDays=Math.Min(7,demandDays+1);
 }
 public int Reward(int k)=>rewards&&sim.people[Shopper(k)].stamps>=3?Math.Min(3,Ask(Wants(k))-1):0;
 public int QuoteRetail(int k)=>Ask(Wants(k))-Reward(k);
 public int AddOn(int k){
  if(!pairs)return -1;
  int i=Wants(k),j=i switch{0=>1,1=>0,2=>3,3=>2,_=>0};
  var p=sim.people[Shopper(k)];
  if(rack[j]<1||Ask(j)<3||QuoteRetail(k)+Ask(j)-2>Index(p.income))return -1;
  return Ask(j)-2<=Index(Standard[j])?j:-1;
 }
 public string Intention(int id){
  var p=sim.people[id];
  if(p.complaints>resolved[id])return "Resolve issue";
  if(id>=8)return "Secure supply";
  if(id>=5)return "Plan project";
  if(p.stamps>=3&&rewards)return "Use reward";
  return p.sensitivity>=3?"Find savings":"Buy "+Products[p.likes];
 }
 public string Slot(int id){
  int at=sim.people[id].meeting;
  return at==0?"Free":at<=Now?"Due now":"D"+at/1440+" "+(at%1440/60).ToString("00")+":00";
 }
 public string Schedule(int id,int hour){
  var p=sim.people[id];
  if(hour<9||hour>18||p.meeting!=0)return "Select a free slot";
  int at=day*1440+hour*60;if(at<=Now)at+=1440;
  if(sim.people.Exists(c=>c.meeting==at))return "Time already booked";
  p.meeting=at;LogClient(id,0,"Booked "+Slot(id));return p.name+" • "+Slot(id);
 }
 public string CallClient(int id,bool cancel){
  var p=sim.people[id];
  if(p.meeting==0)return "No booking";
  if(cancel){p.meeting=0;LogClient(id,0,"Cancelled");return "Booking cancelled";}
  if(Now<p.meeting)return "Call at "+Slot(id);
  p.meeting=0;
  string goal=Intention(id);
  bool fit=goal switch{
   "Resolve issue"=>false,"Secure supply"=>desk&&Sum(lots)>0,"Plan project"=>studio,
   "Use reward"=>true,"Find savings"=>Ask(p.likes)<Index(Standard[p.likes]),
   _=>rack[p.likes]>0};
  follow[id]=day+(fit?3:1);p.called=day;
  if(fit){p.goalsMet++;p.satisfaction=Math.Min(100,p.satisfaction+4);}
  LogClient(id,0,(fit?"Matched • ":"Discussed • ")+goal);
  Advance(30);return fit?"Matched need • 3-day follow-up":"Needs work • follow up tomorrow";
 }
 void CheckMeetings(){
  for(int i=0;i<sim.people.Count;i++){
   var p=sim.people[i];if(p.meeting==0)continue;
   if(Now>=p.meeting+60){
    p.meeting=0;p.satisfaction=Math.Max(0,p.satisfaction-4);p.missedCalls++;
    LogClient(i,0,"Missed appointment");sim.alert="Missed call • "+p.name;
   }else if(Now>=p.meeting)sim.alert="Call due • "+p.name;
  }
 }
}
