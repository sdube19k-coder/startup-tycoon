using System;
public partial class RunState {
 public Employee Worker(int role)=>sim.team.Find(e=>e.role==role);
 public bool Working(int role){
  var e=Worker(role);return e!=null&&e.present&&!e.leave&&sim.minute>=e.start&&sim.minute<e.start+480;
 }
 public int Payroll{get{int n=0;foreach(var e in sim.team)if(e.role==0)n+=e.owed;return n;}}
 public int Overhead=>leased?Index(4)+2+level+(mode==2?4:0)+Payroll:0;
 public int DailyCost=>NetworkCosts()+Overhead+(studio?2:0)+(desk?Sum(lots)+Sum(sim.transit):0);
 public int ShopHour=>rules.shopEnd+level*30;
 public bool OpenNow=>sim.minute>=rules.shopStart&&sim.minute<ShopHour;
 public int NextOrder=>day*1440+rules.shopStart+served*47;
 public int OutputPenalty=>(sim.energy<25?1:0)+(sim.hunger>70?1:0)+(sim.stress>80?1:0);
 public void Advance(int minutes,bool away=false){
  if(minutes<=0)return;
  while(minutes>0){
   int dt=Math.Min(minutes,Math.Min(60-sim.minute%60,rules.dayEnd-sim.minute));
   if(dt<=0)throw new InvalidOperationException("Invalid clock");
   sim.minute+=dt;minutes-=dt;Deliver();CheckMeetings();
   if(sim.minute%60==0){
    sim.hunger=Math.Min(100,sim.hunger+5);
    sim.energy=Math.Max(0,sim.energy-4);
    if(sim.hunger>85)sim.stress=Math.Min(100,sim.stress+2);
    ProcessHour(away);
   }
   if(sim.minute==rules.dayEnd)Night();
  }
 }
 void Deliver(){
  var m=sim;
  foreach(var b in m.lots)if(b.arrival!=0&&b.arrival<=Now){
   b.arrival=0;reserve[b.sku]+=b.count;stock+=b.count;m.alert="Delivery arrived • "+Products[b.sku];
  }
  for(int i=0;i<3;i++)if(m.transit[i]>0&&Now>=m.dueAt[i]){lots[i]+=m.transit[i];m.transit[i]=0;}
 }
 void ProcessHour(bool away){
  NetworkHour();
  var m=sim;
  SettleInvoices();
  if(!leased||Own||!OpenNow||!Working(0)||cash<Overhead||served>=Visitors||Now<NextOrder)return;
  if(m.autoBuy){
   for(int i=0;i<5;i++){
    if(reserve[i]+rack[i]>1||cash<Overhead+2*UnitCost(i,true)||m.lots.Exists(b=>b.sku==i&&b.arrival>0))continue;
    Acquire(i,2,true);
   }
  }
  FillAll();
  if(StockReady()){
   StartLedger();Serve();m.autoCount++;Worker(0).output++;
  }
 }
 bool StockReady()=>ShelfCount>0;
 public void Rest(){
  if(!Inside||Home)Advance(rules.dayEnd-sim.minute);
 }
 void Night(){
  var m=sim;StartLedger();
  reportDay=day;fees=Overhead;staffAtClose=staff;
  if(leased){
   int fixedCost=Overhead-Payroll;
   Post(1,"Rent and utilities",-fixedCost,cost:fixedCost);
   ExpireStock();sim.activeShop=false;
  }
  if(studio)Post(2,"Hosting",-2,cost:2);
  if(desk){int n=Sum(lots)+Sum(m.transit);if(n>0)Post(3,"Storage",-n,cost:n);}
  for(int k=m.team.Count-1;k>=0;k--){
   var e=m.team[k];int salary=e.owed;
   if(salary>0)Post(e.role+1,"Payroll "+e.name,-salary,cost:salary);
   e.lifetimeOutput+=e.output;e.days++;e.morale=Math.Clamp(e.morale+(cash<0?-22:e.leave?9:e.wage<Expected(e.role)?-7+e.loyalty/2:2),0,100);
   e.stamina=Math.Clamp(e.stamina+(e.leave?30:e.output>4?-8:5),0,100);
   if(e.morale<15){m.team.RemoveAt(k);if(e.role==0)staff=0;m.alert=e.name+" resigned";continue;}
   e.present=Roll(500+k,100)<Math.Min(99,65+e.morale/3+e.stamina/7);
   if(!e.present)e.absences++;e.owed=e.present?e.wage:0;e.leave=false;e.output=0;
  }
  ExpireDeals();NetworkClose();CloseMarket();
  if(day%30==0){
   for(int u=1;u<sim.funds.Length;u++){
    RetailTax(u);
    int dep=Math.Min(m.plant[u],Math.Max(1,m.plant[u]/12));
    if(dep>0)Post(u,"Depreciation",0,plant:-dep,cost:dep);
    var a=Summary(30,u);int tax=Math.Max(0,a[0]-a[1])*rules.taxPct/100;
    if(tax>0){Post(u,"Profit tax",-tax,cost:tax);m.tax+=tax;}
   }
  }
  Administration();
  if(invested>0&&day>=matures){int gain=invested*m.depositRate/100;redemption=invested+gain;Post(0,"Deposit maturity",redemption,goods:-invested,earn:gain);returns+=gain;invested=matures=0;}
  if(debt>0&&day>=due&&late<3){late++;debt+=5;m.interest+=5;Post(0,"Overdue interest",0,owed:5,cost:5);}
  int personal=HomeCost;Post(0,"Food and housing",-personal,cost:personal);
  m.health=Math.Clamp(m.health+(m.hunger>85?-3:1),1,100);m.stress=Math.Max(0,m.stress-18-(furnished?8:0));m.energy=Math.Min(100,52+m.health/2+fitness/3+(furnished?10:0));m.hunger=12;
  RecordDemand();Competition();LogDay();closing=cash;day++;
  if(day>7&&!week){week=true;won=Effort>=10&&VentureProfit>=40;}
  if(week&&!won&&Effort>=10&&VentureProfit>=40)recovered=true;
  m.minute=rules.dayStart;Deliver();Economy(true);
  served=missed=0;openedDay=0;StartLedger();
 }
 string Finish(string title,int pay,int minutes,int skill,int errors=0){
  StartLedger();lastActivity=title;
  int job=Array.IndexOf(Careers,title);
  if(job>=0){
   ratings[job]=Math.Max(0,100-errors*20-OutputPenalty*5);
   pay+=Rank(job)*6;
   experience[job]+=ratings[job]>=70?1:0;
   trust[job]=Math.Clamp(trust[job]+(ratings[job]>=70?4:-3),0,100);
  }
  if(pay!=0){pay+=Math.Min(20,sim.skill[skill]/3);activityPay+=pay;Post(0,title,pay,earn:pay);}
  sim.skill[skill]++;sim.stress=Math.Min(100,sim.stress+minutes/30);
  if(Own){phase=0;x=698;y=670;}
  Advance(minutes);return title+(pay>0?"  +$"+pay:"");
 }
 public string Offline(long now){
  Init();long elapsed=lastUtc<=0||now<=lastUtc?0:now-lastUtc;
  lastUtc=Math.Max(now,lastUtc);
  if(Inside)return "";
  int h=(int)Math.Min(rules.offlineHours,elapsed/TimeSpan.FromMinutes(rules.realMinutesPerHour).Ticks);
  if(h<1)return "";
  int before=cash,n=sim.autoCount;Advance(h*60,true);
  return "Away "+h+"h • "+(sim.autoCount-n)+" orders • cash change "+(cash-before);
 }
 void RivalSale(int k){
  var r=sim.rival;int price=Bid(Wants(k));
  if(r.stock<=0||price>Limit(k))return;
  int basis=r.book/r.stock;r.book-=basis;r.cost+=basis;
  r.stock--;r.sales++;r.cash+=price;r.revenue+=price;
 }
 void Competition(){
  // Buyers the player never reached still have a chance to shop across town.
  for(int k=served;k<Visitors;k++)if(Roll(798+k,100)<70)RivalSale(k);
  var r=sim.rival;if(r.cash<=0&&r.stock<=0)return;
  r.markup=Math.Clamp(r.markup+(r.sales==r.previous?-1:r.sales-r.previous>=3?1:0),2,13);
  r.previous=r.sales;
  r.ad=r.cash>=80&&Roll(608,3)==0?7:0;
  int expense=Math.Min(r.cash,4*r.branches+6*r.staff+r.ad);r.cost+=expense;r.cash-=expense;
  int count=Math.Max(0,Math.Min(14*r.branches-r.stock,r.cash/Index(10)));r.cash-=count*Index(10);r.stock+=count;r.book+=count*Index(10);
  if(r.cash>420&&r.branches<3){r.cash-=180;r.branches++;r.staff++;sim.alert="Eastside opened a branch";}
  if(r.cash==0&&r.stock==0)r.staff=0;
 }
 public int Expected(int role)=>Index(new[]{12,22,15}[role])+Math.Max(0,sim.employment-90)/3;
 public string Employ(int role){
  int wage=Expected(role);if(Worker(role)!=null||cash<35+wage||!(role==0?leased:role==1?studio:desk))return "Open company and fund hiring";
  Post(role+1,"Recruitment",-35,cost:35);var e=new Employee{role=role,wage=wage,owed=wage,name=new[]{"Dev","Isha","Kabir"}[role],skill=2+Roll(930+role,5)};
  sim.team.Add(e);if(role==0)staff=1;Advance(30);return e.name+" hired";
 }
}
