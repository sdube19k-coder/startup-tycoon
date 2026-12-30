using UnityEngine;
public partial class Town {
 int client,timeline,branch,region;
 bool franchise;
 void Managed(string result){info=result;s.Save();Chime(false);}
 void NetworkPanel(){
  var m=s.sim;
  if(panel==58){
   Sheet("Locations",Money(s.cash)+"    /    "+s.outlets.FindAll(a=>a.kind==0&&!a.closed).Count+" branches");
   Row(-1,201,55,"Location","Cash","Sold","Net","Rating");
   int row=0;for(int i=0;i<s.outlets.Count;i++){
    var o=s.outlets[i];if(o.kind!=0||o.closed)continue;int y=256+51*row++;
    Row(i,y,51,s.AccountName(o.id),Money(m.funds[o.id]),""+o.sold,Money(m.net[o.id]),o.reputation+"%");
    if(GUI.Button(new Rect(50,y,610,51),"",GUIStyle.none)){branch=i;confirmClosure=false;Visit(59);return;}
   }
   if(Tap(RunState.Regions[region],55,722,298))region=(region+1)%3;
   if(Tap(franchise?"Franchise 10%":"Independent",365,722,298))franchise=!franchise;
   if(Button("Open   "+Money(s.ExpansionCost(region,franchise))+"  +  $150 reserve",821))Managed(s.Expand(region,franchise));
   if(info=="")info="Tap a branch to manage. Franchises start with better reputation and pay royalties.";
  }else if(panel==59){
   if(branch>=s.outlets.Count){Visit(58);return;}
   var o=s.outlets[branch];int id=o.id;
   if(o.closed){Sheet(s.AccountName(id),"Closed • lifetime net "+Money(m.net[id]));if(Button("Back",1065))Visit(58);return;}
   Sheet(s.AccountName(id),s.TimeLabel+"   /   Cash "+Money(m.funds[id])+"   /   Daily "+Money(o.Fixed));
   Row(-1,202,53,"Item","Shelf","Cost","Ask","Expiry");
   for(int i=0;i<5;i++)Row(i,256+51*i,51,RunState.Products[i],""+o.shelf[i],Money(o.cost[i]),Money(s.Index(RunState.Cost[i])+o.markup+o.region),o.shelf[i]>0?"D"+o.expires[i]:"—");
   Row(-1,515,48,"Visitors","Lost","Manager","Profit");
   Row(0,564,50,""+o.visits,""+o.missed,o.manager>0?"Lv "+o.manager:"None",Money(m.net[id]));
   if(Tap(o.manager>0?"Coach   $18":"Hire   $35",55,617,298))Managed(s.Direct(branch,o.manager>0?6:0));
   if(Tap(o.auto?"Auto buy ON":"Auto buy OFF",365,617,298))Managed(s.Direct(branch,1));
   if(Tap("Markup +"+Money(o.markup),55,715,298))Managed(s.Direct(branch,2));
   if(Tap("Fill empty shelves",365,715,298))Managed(s.Direct(branch,3));
   if(Tap("Serve 1h",55,813,298))Managed(s.Direct(branch,4));
   if(Tap("Transfer $50",365,813,298))Managed(s.Direct(branch,5));
   if(info=="")info="Managers serve 09:00–17:00 with daily costs in reserve. Stock orders use local cash.";
  }else if(panel==60){
   var p=m.people[client];
   Sheet(RunState.Accounts[client],"ID "+p.id+"    /    "+(s.orders[client]>1?"Repeat":s.orders[client]==1?"Customer":"Lead"));
   Row(-1,200,57,"Orders","Lifetime","Open cases","Rating");
   Row(0,258,56,""+s.orders[client],Money(s.spent[client]),""+(p.complaints-s.resolved[client]),p.satisfaction+"%");
   Txt((client<5?RunState.Products[p.likes]+" • Budget "+Money(s.Index(p.income)):client<8?"Software • Due "+Money(s.Receivable(client)):"Wholesale buyer")+"   /   "+(s.reminders[client]==0?"No reminder":"Call D"+s.reminders[client]),55,316,610,63,23);
   var events=s.history.FindAll(e=>e.customer==client);
   Row(-1,380,52,"Day","Account","Activity","Amount");
   for(int j=0;j<4;j++){
    int ix=events.Count-1-timeline*4-j;if(ix<0)break;
    var e=events[ix];Row(j,433+67*j,67,""+e.day,s.AccountName(e.unit),e.reason,Money(e.amount));
   }
   if(Tap("History  "+(timeline+1),55,708,298))timeline=(timeline+1)*4>=events.Count?0:timeline+1;
   if(Tap("Remind in 2 days",365,708,298))Managed(s.CRM(client,0));
   if(Tap("Resolve   $6",55,805,298))Managed(s.CRM(client,1));
   if(Tap("Ask for referral",365,805,298))Managed(s.CRM(client,2));
   if(Tap("Call   $5",365,1065,298))Managed(s.CRM(client,3));
   if(Tap("Back",55,1065,298))Visit(44);
  }
  if(panel==60&&info==""){if(Button("Profile & contracts",929,false))Visit(86);}
  else Txt(info,60,913,600,128,23,"FFDC61");
  if(panel==59){
   if(Tap(confirmClosure?"Confirm closure":"Close branch",55,1065,298)){
    if(confirmClosure)Managed(s.WindDown(branch));
    else{confirmClosure=true;info="Permanent closure. Recover half of stock and equipment book value.";}
   }
   if(Tap("Back",365,1065,298))Visit(58);
  }else if(panel!=60&&Button("Back",1065,false))Visit(50);
 }
}
