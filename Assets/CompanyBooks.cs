using System;
using System.Collections.Generic;

[Serializable] public class OwnershipEvent{
 public int day,minute,site,parent;
 public string reason;
}
public partial class RunState{
 public List<OwnershipEvent> register=new();
 public bool datedBooks;
 public void UpgradeBooks(){
  register??=new List<OwnershipEvent>();
  if(datedBooks)return;
  // Prior saves did not record the date of a change in control.
  foreach(var o in outlets){
   if(o.parent!=0)Control(o,o.parent,"Opening balance");
   foreach(var e in sim.journal)if(e.unit==o.id)e.owner=o.kind==11?o.id:o.parent;
  }
  datedBooks=true;
 }
 void Control(Outlet o,int parent,string reason){
  o.parent=parent;
  register.Add(new OwnershipEvent{day=day,minute=sim.minute,site=o.id,parent=parent,reason=reason});
 }
 public int FreeCapital{
  get{int n=cash;foreach(var o in outlets)if(o.isolated)n-=Math.Max(0,sim.funds[o.id]);return n;}
 }
 public int Recovery(Outlet o)=>(sim.plant[o.id]+sim.book[o.id])/2;
 public int CreditRoom(Outlet o){
  int u=o.id;
  if(o.closed||o.arrears>0||protection>=day||late>0||o.reputation<20)return 0;
  return Math.Max(0,Math.Min(300,Recovery(o)*Math.Min(90,40+o.reputation/2)/100)-sim.owed[u]);
 }
 public int Interest(Outlet o)=>sim.owed[o.id]==0?0:(sim.owed[o.id]*(o.reputation>=60?1:2)+99)/100;
 public string SiteBank(int idx,int action){
  if(Inside||idx<0||idx>=outlets.Count)return "Choose an open site";
  var o=outlets[idx];int u=o.id;
  if(o.closed)return "Site closed";
  int debtHere=sim.owed[u];
  switch(action){
   case 0:
    if(CreditRoom(o)<25||debtHere>0&&day>=o.dueDay)return "Insufficient credit or loan due";
    if(debtHere==0)o.dueDay=day+7;
    Record(u,"Site credit",25,owed:25);return "Principal due on day "+o.dueDay;
   case 1:
    int amount=Math.Min(25,debtHere);
    if(amount==0||sim.funds[u]<amount)return "Check local cash or balance";
    Record(u,"Principal",-amount,owed:-amount);
    if(sim.owed[u]==0)o.arrears=o.dueDay=0;
    return "Repaid $"+amount;
   case 2:
    o.isolated=!o.isolated;return o.isolated?"Automatic cash transfers off":"Shared funding enabled";
   case 3:
    if(sim.funds[0]<50)return "Personal account needs $50";
    Transfer(0,u,50);return "Owner contributed $50";
   case 4:
    if(o.arrears>0||sim.funds[u]<50+o.Fixed+debtHere)return "Keep costs and debt covered";
    Transfer(u,0,50);return "Owner withdrew $50";
   case 5:
    if(o.kind!=0||!desk||lots[0]==0||sim.transit[0]!=0||o.shelf[4]!=0)return "Need settled coffee and empty coffee shelf";
    int cost=basis[0]/lots[0];
    if(sim.funds[u]<cost)return "Insufficient local funds";
    grade[0]-=Quality(0);lots[0]--;basis[0]-=cost;
    Record(3,"Coffee to site "+u,cost,goods:-cost);
    Record(u,"Coffee from trading",-cost,goods:cost);
    o.shelf[4]=1;o.cost[4]=cost;o.expires[4]=day+rules.shelfLife[4];
    Advance(45);return "One lot supplied at cost $"+cost;
  }
  return "Choose an action";
 }
 void ServiceDebt(Outlet o){
  int u=o.id,principal=sim.owed[u];if(principal<=0)return;
  int fee=Interest(o);
  Record(u,"Site interest",-fee,cost:fee);
  if(day<o.dueDay)return;
  int pay=Math.Min(principal,Math.Max(0,sim.funds[u]-o.Fixed));
  if(pay>0)Record(u,"Maturity",-pay,owed:-pay);
  if(pay==principal){o.dueDay=o.arrears=0;return;}
  o.arrears++;o.reputation=Math.Max(0,o.reputation-5);
  sim.alert=AccountName(u)+" • principal overdue";
 }
}
public partial class Town{
 void SitePanel(){
  if(s.outlets.Count==0){Visit(69);return;}
  groupSite%=s.outlets.Count;
  var o=s.outlets[groupSite];int id=o.id;var m=s.sim;
  Sheet("Site accounts","Day "+s.day+"    /    "+(o.closed?"Closed":o.arrears>0?"Overdue "+o.arrears+" days":m.owed[id]>0?"Due day "+o.dueDay:"No loan"));
  if(Button("Next   /   "+s.AccountName(id),212,false)){groupSite=(groupSite+1)%s.outlets.Count;info="";return;}
  Row(-1,316,52,"Cash","Resale","Debt","Credit left");
  Row(0,369,61,Money(m.funds[id]),Money(s.Recovery(o)),Money(m.owed[id]),Money(s.CreditRoom(o)));
  Txt("7 days   •   Daily interest "+Money(s.Interest(o))+"   •   "+(o.reputation>=60?"1%":"2%")+" rounded up",52,432,616,55,21);
  string[] options={"Borrow $25","Repay $25",o.isolated?"Share funding":"Isolate cash","Deposit $50","Withdraw $50","Supply coffee"};
  for(int i=0;i<6;i++)if(Tap(options[i],55+i%2*310,495+i/2*94,298))Managed(s.SiteBank(groupSite,i));
  var eventRow=s.register.FindLast(e=>e.site==id);
  if(s.Distressed(o)){if(Tap("Review insolvency options",55,782,610,true,63)){liquidationCheck=-1;Visit(76);return;}}
  else Txt(eventRow==null?"Independent since opening":"D"+eventRow.day+"   /   "+eventRow.reason+"   /   "+(eventRow.parent==0?"Independent":s.AccountName(eventRow.parent)),55,790,610,70,22);
  if(o.kind>0&&o.kind<11){
   if(Button("License D"+o.permitUntil+"   /   Renew "+Money(RunState.rules.permitFee),858,false))Managed(s.Renew(groupSite));
  }
  Txt(info==""?"Resale = half book. Isolation stops automatic transfers.":info,55,948,610,95,21,"FFDC61");
  if(Button("Back",1066,false))Visit(69);
 }
}
