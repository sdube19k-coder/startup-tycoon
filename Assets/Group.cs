using System;
public partial class RunState{
 public int lastAcquisition;
 public int HQ=>Site(11);
 public int TakeoverPrice=>Index(300+Roll(207,130)+sim.mood*2);
 public string Group(int cmd,int idx){
  if(Inside)return "Leave work first";
  if(cmd==0){
   if(HQ>=0||FreeCapital<650||late>0||protection>=day||outlets.FindAll(o=>!o.closed).Count<2)return "Need two operating sites and $650";
   return Incorporate(1,false,500,11);
  }
  if(HQ<0)return "Create a holding company first";
  int parent=outlets[HQ].id;
  if(cmd==1){
   if(lastAcquisition>day||protection>=day||late>0||FreeCapital<TakeoverPrice+150||outlets.FindAll(o=>o.kind==0&&!o.closed).Count>=9)return "Check capital, credit or next listing";
   int r=Roll(820,3),price=TakeoverPrice;
   lastAcquisition=day+14;
   Incorporate(r,false,price,0);
   var target=outlets[outlets.Count-1];Control(target,parent,"Acquired");target.manager=5;target.reputation=62;target.auto=true;
   Replenish(target);return "Acquired "+AccountName(target.id);
  }
  if(idx<0||idx>=outlets.Count||idx==HQ||outlets[idx].closed)return "Choose an active subsidiary";
  var site=outlets[idx];int u=site.id;
  if(cmd==2){Control(site,site.parent==0?parent:0,site.parent==0?"Joined":"Released");return site.parent==0?"Independent":"Added to group";}
  if(site.parent!=parent)return "Add this company to the group";
  int source=cmd==3?u:parent,destination=cmd==3?parent:u;
  if(sim.funds[source]<50)return "Source needs $50";
  Transfer(source,destination,50);return "Moved $50 without recognizing revenue";
 }
 public int[] GroupResult(int days){
  int[] result=new int[4];if(HQ<0)return result;
  int u=outlets[HQ].id;
  for(int i=sim.journal.Count-1;i>=0;i--){
   var e=sim.journal[i];if(e.day<=day-days)break;
   if(e.owner!=u)continue;
   result[0]+=e.earn;result[1]+=e.cost;result[2]+=e.cash;result[3]+=e.capital;
  }
  return result;
 }
}
public partial class Town {
 int groupSite;
 void Board(){
  Sheet("Group office","Cash "+Money(s.cash)+"    /    Day "+s.day);
  if(s.HQ<0){
   Txt("Register a holding company after opening two sites. Assign subsidiaries, pool capital and acquire regional shops.",65,258,590,236,27);
   Row(-1,517,62,"Office","Reserve","Daily");
   Row(0,581,74,"$500","$150","$12");
   if(Button("Register group",710))Managed(s.Group(0,0));
  }else{
   int[] a=s.GroupResult(30);int id=s.outlets[s.HQ].id;
   Row(-1,208,59,"30d sales","Costs","Net","HQ cash");
   Row(0,270,64,Money(a[0]),Money(a[1]),Money(a[0]-a[1]),Money(s.sim.funds[id]));
   groupSite%=s.outlets.Count;
   var site=s.outlets[groupSite];
   if(Button("Next   /   "+s.AccountName(site.id)+"   "+Money(s.sim.funds[site.id]),358,false))groupSite=(groupSite+1)%s.outlets.Count;
   if(Button(site.closed?"Closed":site.parent==0?"Add subsidiary":"Release subsidiary",460,false))Managed(s.Group(2,groupSite));
   if(Tap("To HQ   $50",55,562,298))Managed(s.Group(3,groupSite));
   if(Tap("To site   $50",365,562,298))Managed(s.Group(4,groupSite));
   Txt(s.lastAcquisition>s.day?"New listing day "+s.lastAcquisition:RunState.Regions[s.Roll(820,3)]+" • managed retail   /   $150 reserve",58,672,604,93,24);
   if(Button("Buy operation   "+Money(s.TakeoverPrice),780))Managed(s.Group(1,groupSite));
  }
  if(s.outlets.Count>0&&Button("Site accounts",877,false))Visit(73);
  Txt(info,60,968,604,88,22,"FFDC61");
  if(Button("Back",1066,false))Visit(67);
 }
}
