using System;
using System.Collections.Generic;
[Serializable] public class Outlet {
 public int customerKey;
 public List<Stay> stays=new();
 public int[] tableUntil=new int[3],tableGuest=new int[3];
 public int nextReview,station,permitUntil;
 public int morale,stamina,absences,tenure,bonusDay,outputAtDawn;
 public bool absent;
 public int wage,shiftStart,nextTask,skill,output;
 public string lastTask;
 public bool paused;
 public bool isolated;
 public int arrears,dueDay;
 public int parent,kind,resource,work,clients,wear,contract,until,quality=80,price,used,last,cycle;
 public int id,region,reputation=40,markup=7,manager,visits,sold,missed,opened,lastOrder,stockCost;
 public bool closed,franchise,auto;
 public int[] shelf=new int[5],cost=new int[5],expires=new int[5];
 public int Fixed=>closed?0:kind>0?RunState.Running[kind]+wage:6+region*3+(manager>0?14:0);
}
[Serializable] public class Interaction {
 public int day,customer,unit,amount;
 public string reason;
}
public partial class RunState {
 public List<Outlet> outlets=new();
 public List<Interaction> history=new();
 public int[] reminders=new int[10],referrals=new int[10],resolved=new int[10];
 public static string[] Regions={"Riverside","Midtown","Airport"};
 public string AccountName(int id)=>id<4?new[]{"Personal","Retail","Software","Trading"}[id]:(outlets[id-4].kind>0?Industries[outlets[id-4].kind]:Regions[outlets[id-4].region])+" "+(id-3);
 public void LogClient(int i,int u,string reason,int amount=0){
  history.Add(new Interaction{day=day,customer=i,unit=u,reason=reason,amount=amount});
 }
 public string CRM(int i,int command){
  if(Inside||i<0||i>=10)return "Return to the street";
  var p=sim.people[i];
  if(command==0){reminders[i]=day+2;LogClient(i,0,"Reminder set");return "Follow up on day "+reminders[i];}
  if(command==1){
   if(p.complaints<=resolved[i]||cash<6)return "No open case or insufficient funds";
   var ticket=cases.Find(x=>x.client==i&&x.closed==0);int unit=ticket?.unit??1;
   if(ticket!=null)ticket.closed=day;
   Post(unit,"Service recovery",-6,cost:6);resolved[i]++;p.satisfaction=Math.Min(100,p.satisfaction+12);
   LogClient(i,unit,"Complaint resolved",-6);Advance(30);return "Customer contacted";
  }
  if(command==2){
   if(p.satisfaction<70||orders[i]<2||referrals[i]>=day)return "Needs a happy repeat buyer";
   int other=(i+1+Roll(610+i,4))%5;if(other==i)other=(other+1)%5;
   referrals[i]=day+7;follow[other]=Math.Max(follow[other],day+2);
   introduced[i]++;sponsor[other]=i+1;LogClient(i,1,"Referred "+Accounts[other]);LogClient(other,1,"Referred by "+Accounts[i]);Advance(30);return Accounts[other]+" referred";
  }
  if(i>=5&&i<8&&PipelineStage(i-5)>=4&&PipelineStage(i-5)<=7)return "Check the active project";
  if(follow[i]>=day||cash<5)return "Check funds or active offer";
  reminders[i]=0;
  string result;
  if(i<8)result=Venture(9,i);
  else{
   Post(3,"Buyer call",-5,cost:5);follow[i]=day+2;result="Wholesale premium for 3 days";Advance(30);
  }
  LogClient(i,i<5?1:i<8?2:3,result);return result;
 }
 public int ExpansionCost(int region,bool franchise)=>Index((franchise?170:260)+region*70);
 public string Expand(int region,bool franchise){
  if(Inside||!leased||region<0||region>2||outlets.FindAll(x=>x.kind==0&&!x.closed).Count>=9)return "Lease a shop first • max 9 branches";
  int price=ExpansionCost(region,franchise);
  if(FreeCapital<price+150||late>0)return "Need fitout plus $150 reserve and current debt";
  return Incorporate(region,franchise,price,0);
 }
 string Incorporate(int region,bool franchise,int price,int kind){
  int id=sim.funds.Length;
  Array.Resize(ref sim.funds,id+1);Array.Resize(ref sim.ar,id+1);Array.Resize(ref sim.net,id+1);
  Array.Resize(ref sim.owed,id+1);Array.Resize(ref sim.equity,id+1);Array.Resize(ref sim.plant,id+1);Array.Resize(ref sim.book,id+1);
  outlets.Add(new Outlet{permitUntil=day+rules.permitDays-1,id=id,kind=kind,price=QuotesLocal[kind],region=region,opened=day,franchise=franchise,reputation=franchise?65:40});
  Post(id,"Branch fitout",-price,plant:price);
  Fund(id,150);Advance(120);return "Opened "+AccountName(id);
 }
 void Fund(int id,int n){
  for(int i=0;i<sim.funds.Length&&n>0;i++)if(i!=id&&sim.funds[i]>0&&(i<4||!outlets[i-4].isolated)){int a=Math.Min(n,sim.funds[i]);Transfer(i,id,a);n-=a;}
 }
 public int NetworkCosts(){int n=0;foreach(var o in outlets)n+=o.Fixed;return n;}
 public string Direct(int idx,int cmd){
  if(Inside||idx<0||idx>=outlets.Count)return "Choose a branch";
  var o=outlets[idx];if(o.closed||o.kind>0)return "Closed";int u=o.id;
  switch(cmd){
   case 0:
    if(o.manager>0||cash<50)return "Check staffing and funds";
    Post(u,"Manager search",-35,cost:35);o.manager=2+Roll(441+u,6);Advance(60);return "Manager hired • $14 per day";
   case 1:
    if(protection>=day)return "Orders suspended";
    if(o.manager==0)return "Hire a manager first";
    o.auto=!o.auto;return o.auto?"Automatic orders enabled":"Manual orders";
   case 2:o.markup=o.markup>=13?2:o.markup+1;return "Markup updated";
   case 3:
    if(!Replenish(o))return "No vacant shelf, supply or branch funds";
    Advance(30);return "Stock delivered";
   case 4:
    if(!OpenNow||o.lastOrder>=Now||o.manager>0)return "Manual service 09:00–20:00 without manager";
    Service(o);Advance(60);return "Service complete";
   case 5:
    if(cash-sim.funds[u]<50)return "Need $50 outside this location";
    Fund(u,50);return "Transferred $50";
   case 6:
    if(o.manager==0||o.manager>=10||cash<18)return "Check manager or funds";
    Post(u,"Coaching",-18,cost:18);o.manager++;Advance(90);return "Service improved";
  }
  return "";
 }
 bool Replenish(Outlet o){
  bool bought=false;
  for(int i=0;i<5;i++){
   int price=UnitCost(i)+o.region;
   if(o.shelf[i]!=0||sim.available[i]<2||sim.funds[o.id]<price*2+o.Fixed)continue;
   sim.available[i]-=2;o.shelf[i]=2;o.cost[i]=price;o.expires[i]=day+rules.shelfLife[i];
   Post(o.id,"Branch "+Products[i],-2*price,goods:2*price);bought=true;
  }
  return bought;
 }
 void Service(Outlet o){
  int u=o.id,key=u*300+Hour*7;o.lastOrder=Now;
  if(Roll(key,100)>Math.Clamp(35+o.reputation/2+sim.mood/2+o.manager-6*outlets.FindAll(x=>x.kind==0&&!x.closed&&x.region==o.region&&x!=o).Count,5,96))return;
  int id=Roll(key+1,5);var p=sim.people[id];int i=Roll(key+2,3)==0?p.likes:Roll(key+3,5);
  int price=Index(Cost[i])+o.markup+o.region;
  o.visits++;
  if(o.shelf[i]==0||price>Index(p.income)||price>Bid(i)+o.region+o.reputation/16+Roll(key+4,5)){
   o.missed++;o.reputation=Math.Max(0,o.reputation-1);return;
  }
  int fee=o.franchise?(price+9)/10:0;
  Post(u,"Sale "+Products[i],price,goods:-o.cost[i],earn:price,cost:o.cost[i]);
  if(fee>0)Post(u,"Royalty",-fee,cost:fee);
  o.shelf[i]--;o.sold++;o.reputation=Math.Min(100,o.reputation+1);
  Contact(id,price,u,Products[i]);
 }
 void NetworkHour(){
  foreach(var o in outlets)RunShift(o);
  foreach(var o in outlets)if(!o.closed&&o.kind==0&&o.manager>0&&Hour>=9&&Hour<17&&sim.funds[o.id]>=o.Fixed&&o.lastOrder<Now){
   if(o.auto)Replenish(o);Service(o);
  }
 }
 void NetworkClose(){
  foreach(var o in outlets){
   if(o.closed)continue;
   ServiceDebt(o);
   if(o.kind>0){CloseIndustry(o);if(o.wage>0)ReviewShift(o);continue;}
   for(int i=0;i<5;i++)if(o.shelf[i]>0&&day>=o.expires[i]){
    int v=o.shelf[i]*o.cost[i];o.shelf[i]=0;Post(o.id,"Expired "+Products[i],0,goods:-v,cost:v);
   }
   Post(o.id,"Site and manager",-o.Fixed,cost:o.Fixed);
  }
 }
}
