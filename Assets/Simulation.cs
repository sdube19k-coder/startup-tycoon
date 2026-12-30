using System;
using System.Collections.Generic;

[Serializable] public class Rules {
 public int depreciationMonths=12;
 public int bondDays=30,bondCoupon=5,shareSwing=7,salesRate=5,permitDays=90,permitFee=12;
 public int allowance=500,personalTax=5,propertyTax=3;
 public int dayStart=420,dayEnd=1320,shopStart=540,shopEnd=1200,offlineHours=8,realMinutesPerHour=60;
 public int living=3,taxPct=10,capacity=60,marketingCost=12,loan=100,lease=200;
 public int[] shelfLife={3,4,7,90,180};
}
[Serializable] public class Entry {
 public int owner,id,day,minute,unit,cash,goods,plant,ar,liability,earn,cost,capital;
 public string memo;
}
[Serializable] public class ContactCard {
 public int meeting,missedCalls,stamps,goalsMet;
 public int id,income,likes,sensitivity,loyalty,patience,interval,satisfaction=55,visits,complaints,called,origin;
 public string name;
}
[Serializable] public class RivalFirm {
 public string name="Eastside Foods";
 public int startingCash,adBudget=7,adSpend,restocked,hireCount,lostBuyers;
 public string strategy,storeType="Grocer";
 public int region,quality=2,unpaid,slowDays;
 public int[] inventory,values,relationships;
 public bool closed;
 public void Prepare(){
  if(inventory!=null&&values!=null&&relationships!=null)return;
  inventory=new int[5];values=new int[5];relationships=new int[5];
  int left=book;
  for(int n=stock;n>0;n--){int v=left/n;inventory[(n-1)%5]++;values[(n-1)%5]+=v;left-=v;}
 }
 public int cash=245,stock=22,book=220,staff=1,markup=7,reputation=5,ad,sales,revenue,cost,branches=1,previous;
}
[Serializable] public class Employee {
 public System.Collections.Generic.List<ShiftRecord> shifts=new();
 public int reviewed,reviewCount;
 public int id,communication,loyalty,promotions,lifetimeOutput;public string name;public int role,skill,wage,morale=75,stamina=100,days,output,absences,start=540,owed;
 public bool present=true,leave;
}
[Serializable] public class BatchLot {
 public int sku,count,price,expires,arrival,orderId,source;
}
[Serializable] public class Simulation {
 public int minute,priceIndex=1000,mood=10,rate=6,employment=90,population=1000,supply=100,trend=1;
 public int energy=100,hunger,stress,health=100,run,training,customerSales,interest,depositRate,principal;
 public int[] skill=new int[10],funds=new int[4],plant=new int[4],ar=new int[4],owed=new int[4],book=new int[4],equity=new int[4],net=new int[4];
 public int[] purchases=new int[5],visited=new int[5],lastPrice=new int[3],market=new int[3],priceHistory=new int[21];
 public int[] loyalty=new int[10],stockSpent=new int[5],available=new int[5];
 public int tax,arrears,marketingUntil,marketingHits,marketingGross,marketingSpend,nextPayment,invoiceClient,approval,estimate,deadline,attempt,buildStage,quality,maintenance,projectDays;
 public int freight,stockLoss,autoCount,developerDays,clientDue,priceOffer,clientBudget,pitch,lead,marketOrders,weeklyTax;
 public int[] transit=new int[3],dueAt=new int[3],sourcing=new int[3];
 public int marketFund,fundUnits,fundPrice=100,adType,adLeads,invCount,miss,loss,energyCost;
 public bool autoBuy,activeShop,leave,discount;
 public string news="",alert="";
 public List<Entry> journal=new();
 public List<BatchLot> lots=new();
 public List<Employee> team=new();
 public List<ContactCard> people=new();
 public RivalFirm rival=new();
}
public partial class RunState{
 public static Rules rules=new();
 public Simulation sim;
 public int Now=>day*1440+sim.minute;
 public int Hour=>sim.minute/60;
 public string TimeLabel=>string.Format("{0:00}:{1:00}",Hour,sim.minute%60);
 public string Calendar=>new[]{"Mon","Tue","Wed","Thu","Fri","Sat","Sun"}[(day-1)%7]+" "+TimeLabel+"   /   Month "+((day-1)/30+1);
 public int Roll(int key,int range)=>new Random(unchecked(seed*7411+day*31013+key*1777)).Next(range);
 public int Index(int x)=>Math.Max(1,(x*sim.priceIndex+500)/1000);
 public int Credit=>Math.Max(0,Math.Min(100,55-10*defaults-5*delinquent+sim.skill[2]+rep*2-late*15+(cash<0?-20:0)));
 public int NetWorth=>cash+Sum(sim.book)+Sum(sim.plant)+Sum(sim.ar)-Sum(sim.owed);
 static int Sum(int[] a){int n=0;foreach(int x in a)n+=x;return n;}
 public void Bootstrap(){
  if(sim!=null)return;
  sim=new Simulation{minute=rules.dayStart,principal=Math.Min(100,debt),interest=Math.Max(0,debt-100),depositRate=invested>0?8:0};
  for(int i=0;i<10;i++)sim.people.Add(new ContactCard{id=1000+i,name=Accounts[i],income=20+Roll(i+90,42),likes=Roll(11+i,5),sensitivity=Roll(400+i,6),patience=8+Roll(600+i,28),interval=1+Roll(201+i,3)});
  if(staff>0)sim.team.Add(new Employee{name="Dev",role=0,skill=3,wage=12});
  for(int i=0;i<5;i++){
   int n=reserve[i]+rack[i];
   if(n>0)sim.lots.Add(new BatchLot{sku=i,count=n,price=Cost[i],expires=day+rules.shelfLife[i]});
   sim.book[1]+=n*Cost[i];sim.available[i]=14;
  }
  sim.book[3]=Sum(basis);sim.book[0]=invested;sim.owed[0]=debt;
  sim.plant[1]=leased?200+40*level*(level+1):0;sim.plant[2]=(studio?80:0)+(tools?90:0);sim.plant[3]=desk?50:0;
  sim.funds[0]=cash;
  for(int i=0;i<4;i++)sim.equity[i]=sim.funds[i]+sim.book[i]+sim.plant[i]-sim.owed[i];
  if(project>=0){sim.buildStage=4;sim.estimate=Math.Max(progress+1,project+1);sim.deadline=day+5;sim.lead=project;}
  if(Own)sim.activeShop=true;
  version=2;Economy(false);
 }
 void Record(int u,string title,int money,int goods=0,int plant=0,int ar=0,int owed=0,int earn=0,int cost=0,int capital=0){
  if(money+goods+plant+ar!=owed+earn-cost+capital)throw new InvalidOperationException("Unbalanced "+title);
  var m=sim;
  m.journal.Add(new Entry{owner=u<4?0:outlets[u-4].kind==11?u:outlets[u-4].parent,id=m.journal.Count+1,day=day,minute=m.minute,unit=u,memo=title,cash=money,goods=goods,plant=plant,ar=ar,liability=owed,earn=earn,cost=cost,capital=capital});
  cash+=money;m.funds[u]+=money;m.book[u]+=goods;m.plant[u]+=plant;m.ar[u]+=ar;m.owed[u]+=owed;
  m.net[u]+=earn-cost;m.equity[u]+=capital+earn-cost;
 }
 public void Transfer(int from,int to,int amount){
  if(amount<=0||from==to||sim.funds[from]<amount)return;
  Record(from,"Transfer to "+to,-amount,capital:-amount);Record(to,"Transfer from "+from,amount,capital:amount);
 }
 void Post(int u,string title,int money,int goods=0,int plant=0,int ar=0,int owed=0,int earn=0,int cost=0){
  int needed=u>=4&&outlets[u-4].isolated?0:-money-sim.funds[u];
  for(int i=0;i<sim.funds.Length&&needed>0;i++)if(i!=u&&sim.funds[i]>0&&(i<4||!outlets[i-4].isolated)){
   int move=Math.Min(needed,sim.funds[i]);Transfer(i,u,move);needed-=move;
  }
  Record(u,title,money,goods,plant,ar,owed,earn,cost);
  if(u==1)total+=earn-cost;
  if(u==2)softwareNet+=earn-cost;
  if(u==3)tradeNet+=earn-cost;
 }
 public int[] Summary(int period,int unit=-1){
  var a=new int[4];
  for(int i=sim.journal.Count-1;i>=0;i--){
   var e=sim.journal[i];if(e.day<=day-period)break;
   if(unit>=0?e.unit!=unit:e.unit==0)continue;
   a[0]+=e.earn;a[1]+=e.cost;a[2]+=e.cash;a[3]+=e.capital;
  }
  return a;
 }
 public bool Balanced(){
  if(sim==null||cash!=Sum(sim.funds)||debt+levy!=sim.owed[0]||line+Payable!=sim.owed[1]||stock!=Sum(reserve)+Sum(rack))return false;
  if(sim.funds.Length!=4+outlets.Count)return false;
  foreach(var o in outlets){int v=0;for(int j=0;j<5;j++){if(o.shelf[j]<0)return false;v+=o.shelf[j]*o.cost[j];}if(v!=sim.book[o.id])return false;}
  for(int i=0;i<sim.funds.Length;i++)if(sim.funds[i]+sim.book[i]+sim.plant[i]+sim.ar[i]!=sim.owed[i]+sim.equity[i]||sim.book[i]<0||sim.ar[i]<0)return false;
  int value=0;int[] q=new int[5];foreach(var b in sim.lots){value+=b.count*b.price;if(b.arrival==0)q[b.sku]+=b.count;}
  for(int i=0;i<5;i++)if(reserve[i]<0||rack[i]<0||q[i]!=reserve[i]+rack[i])return false;
  return value==sim.book[1]&&CargoBalanced()&&Sum(basis)==sim.book[3]&&savings>=0&&sim.book[0]==savings+invested+sim.marketFund+bondFace+shareBasis;
 }
 void Economy(bool advance){
  var m=sim;
  if(advance){
   m.trend=Math.Clamp((m.trend*3+Roll(10,21)-10)/4,-9,9);
   m.mood=Math.Clamp(m.mood+m.trend+Roll(312,9)-4,-35,35);
   m.priceIndex=Math.Clamp(m.priceIndex+Roll(8,5)-1+(m.supply<80?2:0),900,1800);
   m.employment=Math.Clamp(89+m.mood/5,72,98);
   m.population=Math.Clamp(m.population+m.trend,700,1600);
   m.rate=Math.Clamp(4+(m.priceIndex-1000)/100+m.mood/10,2,16);
   m.supply=Roll(7,6)==0?58:90+Roll(9,25);
   m.fundPrice=Math.Clamp(m.fundPrice+Roll(311,17)-8+m.mood/12,25,500);
   m.news=m.supply<80?"Short supply • wholesale premium":m.mood< -12?"Slowdown • cautious buyers":m.mood>14?"Strong demand":"Stable demand";
  }
  for(int i=0;i<5;i++)m.available[i]=Math.Max(2,m.supply/8+Roll(i+50,5)-3);
  for(int i=0;i<3;i++){
   int v=Index(new[]{25,44,68}[i])+m.mood/4+(100-m.supply)/4+Roll(88+i,19)-9;
   m.lastPrice[i]=m.market[i];m.market[i]=Math.Max(9,v);
   for(int j=6;j>0;j--)m.priceHistory[i*7+j]=m.priceHistory[i*7+j-1];
   m.priceHistory[i*7]=m.market[i];
  }
 }
}
