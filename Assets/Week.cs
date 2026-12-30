using System;
public partial class RunState {
 public int price=18,staff,rep,profit,units,gross,fees,total,mode,deliveries,bonus,reportDay,late;
 public bool recovered,route,intro,quiet,large,reduce,eco,spanish,vibrate=true,week,won,match;
 public long lastUtc;
 public bool Own=>phase==5||phase==6;
 public bool Home=>phase==7;
 public int seed=Guid.NewGuid().GetHashCode() & 65535;
 public int Event=>new Random(seed+day).Next(4);
 public string News=>sim.news==""?"Market open":sim.news;
 public int Rival=>Index(10)+sim.rival.markup;
 public static readonly string[] Products={"Bread","Milk","Apples","Cereal","Coffee"};
 public static readonly int[] Cost={6,8,10,12,14}, Standard={11,14,18,21,26};
 public int[] reserve=new int[5],rack=new int[5],tags={11,14,18,21,26},sold=new int[5],income=new int[5];
 public int catalog,served,missed,cogs,opening,activityPay,activity,activityPenalty,closing,openedDay,jobCount,jobErrors;
 public string lastActivity="";
 public int Capacity=>5+level+staff*3+2*sim.run+(sim.marketingUntil>=day?sim.adLeads:0);
 public int Slots=>4+level;
 public int Costs=>Overhead;
 public int Visitors=>Math.Clamp(4+Event+rep/4+sim.mood/12+(sim.population-1000)/200+(day%7<2?2:0)+(day/30%4==3?2:0)+(sim.marketingUntil>=day?sim.adLeads:0)+(mode==1?2:mode==2?-1:0),1,Capacity);
 public int Forecast=>phase==6&&!OpenNow?0:Math.Max(0,Visitors-served);
 public int StockValue(int i){int v=0;foreach(var b in sim.lots)if(b.sku==i)v+=b.count*b.price;return v;}
 public int Value=>sim.book[1];
 public int ShelfCount=>Sum(rack);
 public bool indexedPrices;
 public int ListPrice(int i)=>indexedPrices?Index(Standard[i]):tags[i];
 public int Ask(int i)=>Math.Max(1,(match?Math.Min(ListPrice(i),Bid(i)):ListPrice(i))-(sim.discount?2:0));
 public int Shopper(int k)=>(Roll(31,5)+k*3)%5;
 public int Wants(int k){
  var p=sim.people[Shopper(k)];return Roll(45+k,100)<40?p.likes:(Roll(19,5)+k*3)%5;
 }
 public int Limit(int k){
  int id=Shopper(k);var p=sim.people[id];
  return Math.Min(Index(p.income),Math.Max(1,Index(Standard[Wants(k)])+2+(p.income-25)/6+sim.mood/9-p.sensitivity+(follow[id]>=day?3:0)+p.loyalty/4));
 }
 public string Goal=>week?(won?"Week won • grow the shop":recovered?"Recovered • grow the shop":"Recover • 10 points and $40 profit"):"Week 1   /   10 points and $40 business profit";
 public int staffAtClose;
 public void Init(){
  filings??=new();PrepareBookings();SetupClients();SetupPurchasing();
  if(demandHistory==null||demandHistory.Length!=35){demandHistory=new int[35];demandDays=0;}
  foreach(var site in outlets)if(site.permitUntil==0)site.permitUntil=day+rules.permitDays-1;
  foreach(var site in outlets)if(site.wage>0&&site.tenure==0&&site.morale==0){site.morale=80;site.stamina=100;site.outputAtDawn=site.output;}
  InitFirms();if(catalog>0){Bootstrap();RestoreCargo();UpgradeBooks();OpenMarket();return;}

  reserve=new int[5];rack=new int[5];tags=(int[])Standard.Clone();sold=new int[5];income=new int[5];
  for(int i=0;i<stock;i++)reserve[i%5]++;
  catalog=1;reportDay=0;Bootstrap();RestoreCargo();UpgradeBooks();OpenMarket();if(phase==6){FillAll();StartLedger();}
 }

 public int UnitCost(int i,bool delayed=false)=>Math.Max(2,Index(Cost[i])+(sim.supply<80?2:0)-(delayed?(SupplierTerms?2:1):0)-(sim.skill[1]>=8?1:0));
 public int CasePrice(int n,bool delayed=false){int v=0;for(int i=0;i<5;i++)v+=UnitCost(i,delayed)*n;return v;}
 public int Held{get{int n=0;foreach(var b in sim.lots)n+=b.count;return n;}}
 bool Acquire(int i,int n,bool delayed,int source=0,bool onCredit=false){
  int unit=delayed?ContractCost(i,source):UnitCost(i);
  if(!leased||n<1||(onCredit?VendorLimit:FreeCapital)<unit*n||Held+n>rules.capacity||sim.available[i]<n)return false;
  if(delayed)purchaseNo++;
  if(onCredit){
   bills.Add(new VendorBill{number=purchaseNo,supplier=source,sku=i,units=n,balance=unit*n,due=day+3,feeDay=day+3});
   Post(1,"Invoice #"+purchaseNo+" "+Products[i],0,goods:unit*n,owed:unit*n);
  }else Post(1,(delayed?"PO "+purchaseNo+" "+Distributor[source]+" ":"Buy ")+Products[i],-unit*n,goods:unit*n);sim.available[i]-=n;
  sim.lots.Add(new BatchLot{count=n,price=unit,sku=i,expires=day+rules.shelfLife[i],arrival=delayed?Now+LeadMinutes[source]:0,source=source,orderId=delayed?purchaseNo:0});
  if(!delayed){reserve[i]+=n;stock+=n;}return true;
 }
 public bool Buy(int i,int count){
  Init();if(Inside||i<0||i>4||count>10)return false;
  if(!Acquire(i,count,false))return false;Advance(10);return true;
 }
 public bool OrderCase(int n,bool delayed){
  if(!leased||n<1||n>2||Held+5*n>rules.capacity||FreeCapital<CasePrice(n,delayed))return false;
  for(int i=0;i<5;i++)if(sim.available[i]<n)return false;
  for(int i=0;i<5;i++)Acquire(i,n,delayed);return true;
 }
 void ExpireStock(){
  for(int j=sim.lots.Count-1;j>=0;j--){
   var b=sim.lots[j];if(b.expires>day+1)continue;
   int v=b.count*b.price;sim.stockLoss+=v;Post(1,"Spoilage "+Products[b.sku],0,goods:-v,cost:v);
   if(b.arrival==0){int i=b.sku;stock-=b.count;int from=Math.Min(reserve[i],b.count);reserve[i]-=from;rack[i]-=b.count-from;}
   sim.lots.RemoveAt(j);
  }
 }
 public int Fill(int i){
  int count=Math.Min(reserve[i],Slots-rack[i]);rack[i]+=count;reserve[i]-=count;return count;
 }
 public void FillAll(){for(int i=0;i<5;i++)Fill(i);}
 void StartLedger(){
  if(openedDay==day)return;
  openedDay=day;activityPay=0;sim.stockSpent=new int[5];extraRevenue=extraCost=extraCash=redemption=0;division="";opening=cash;served=missed=units=gross=cogs=0;
  Array.Clear(sold,0,5);Array.Clear(income,0,5);reportDay=0;
 }

 public string Reason(int k){
  int i=Wants(k);var p=sim.people[Shopper(k)];
  if(day%p.interval!=0&&p.satisfaction<25&&Roll(k+519,3)==0)return "Skipped";
  if(rack[i]==0)return "Empty";
  if(QuoteRetail(k)>Limit(k))return "Too high";
  if(k*3>p.patience+staff*10+(Worker(0)?.communication??0)+sim.skill[0]/4)return "Left";
  return BestAlternative(k,out int edge)>=0&&edge>10?"Rival":"Ready";
 }
 string Serve(){
  int k=served++,i=Wants(k),id=Shopper(k);var p=sim.people[id];string reason=Reason(k);p.visits++;
  if(reason!="Ready"){
   missed++;p.satisfaction=Math.Max(0,p.satisfaction-5);OpenCase(id,1,"Lost • "+reason);
   if(reason!="Skipped")RivalSale(k);
   return Products[i]+" / "+reason;
  }
  int amount=QuoteRetail(k),extra=AddOn(k),discount=Reward(k);
  var goal=Intention(id);
  if(discount>0)p.stamps-=3;
  else if(rewards)p.stamps=Math.Min(3,p.stamps+1);
  if(discount>0||goal=="Buy "+Products[i]||goal=="Find savings"&&amount<Index(Standard[i]))p.goalsMet++;
  SellItem(id,i,amount,true);
  string basket=Products[i];
  if(extra>=0){int add=Ask(extra)-2;SellItem(id,extra,add,false);amount+=add;basket+=" + "+Products[extra];}
  Contact(id,amount,1,basket+(discount>0?" • reward":""));sim.customerSales++;WinBack(id);
  p.satisfaction=Math.Min(100,p.satisfaction+4);p.loyalty=Math.Min(12,p.loyalty+1);
  return basket+"  +$"+amount;
 }
 void SellItem(int id,int i,int amount,bool primary){
  var p=sim.people[id];
  BatchLot b=null;foreach(var lot in sim.lots)if(lot.sku==i&&lot.arrival==0&&(b==null||lot.expires<b.expires))b=lot;
  if(b==null)throw new InvalidOperationException("Missing inventory");
  if(--b.count==0)sim.lots.Remove(b);
  Post(1,"Sale "+p.name+" • "+Products[i],amount,goods:-b.price,earn:amount,cost:b.price);
  AttributeBasket(id,amount-b.price,primary);
  rack[i]--;stock--;sold[i]++;purchased[i]++;sales++;units++;
  sim.stockSpent[i]+=b.price;income[i]+=amount;gross+=amount;cogs+=b.price;profit=gross-cogs-Overhead;
 }
 public string Checkout(){
  if(phase!=6||Forecast<=0||!OpenNow)return "Queue finished";
  string msg=Serve();Advance(10);return msg;
 }
 public string Apply(int a){
  Init();
  if(a==20&&!Inside){phase=7;x=350;y=690;return "Home";}
  if(Home&&a==21){phase=0;x=512;y=675;intro=true;return "Welcome to Market Street";}
  if(Home)return "";
  if(Own&&(a==22||a==7)){
   if(phase==6){for(int k=served;k<Visitors;k++)RivalSale(k);missed+=Forecast;served=Visitors;rep=Math.Clamp(rep+(units>=4?1:missed>=3?-1:0),0,12);}
   phase=0;x=698;y=670;profit=gross-cogs-Overhead;return "Shop closed";
  }
  if(phase==5&&a==2){if(sim.minute>=ShopHour)return "Closed • return tomorrow";if(!OpenNow)Advance(rules.shopStart-sim.minute);phase=6;StartLedger();return "Shop open";}
  if(Inside&&(Own||a!=phase))return "";
  if(a==4&&phase==4){phase=0;shifts++;x=340;y=570;return Finish("SuperMart shift",50,240,6);}
  if(a>=0&&a<=3)return Legacy(a);
  if(a==5&&!leased&&cash>=rules.lease){leased=true;Post(1,"Shop fitout",-rules.lease,plant:rules.lease);Advance(30);return "Stall leased";}
  if(a==6||a==16){if(!OrderCase(a==6?2:1,false))return "Check supply, capacity and cash";Advance(20);return "Mixed order delivered";}
  int priceUp=80*(level+1);
  if(a==8&&leased&&level<3&&cash>=priceUp){level++;Post(1,"Display bays",-priceUp,plant:priceUp);Advance(60);return "Display upgraded";}
  if(a==9){
   if(debt>0){if(cash<debt)return "Need $"+debt;if(late==0)completedLoans++;Post(0,"Loan repaid",-debt,owed:-debt);debt=due=late=sim.principal=sim.interest=0;sim.skill[2]++;return "Loan closed";}
   if(!CanBorrow)return "Low credit • work to recover";
   sim.principal=rules.loan;sim.interest=LoanInterest;debt=sim.principal+sim.interest;due=day+7;
   Post(0,"Credit draw",sim.principal,owed:debt,cost:sim.interest);return "Loan approved";
  }
  if(a==10&&leased){if(sim.minute>=ShopHour||Forecast==0)return "Closed today • rest at home";phase=5;x=360;y=905;return "Arrange your display";}
  if(a==11)return Employ(0);
  if(a==13){match=!match;return "Offer updated";}
  if(a==14&&route){route=false;deliveries++;return Finish("Courier run",40+Math.Min(15,deliveries*5),vehicle?120:180,1);}
  if(a==15&&staff>0&&leased){Advance(180);return "Three hours delegated";}
  if(a==17&&staff==1){var e=Worker(0);Post(1,"Final wages",-e.owed,cost:e.owed);sim.team.Remove(e);staff=0;return "Returned to manual service";}
  if(a>=30&&a<=32&&activity==a&&jobCount==3){
   int pay=new[]{60,65,75}[a-30]-Math.Min(30,jobErrors*5);
   int errors=jobErrors;activity=jobCount=jobErrors=0;return Finish(new[]{"Barista","Bank audit","Property agent"}[a-30],pay,240,new[]{8,2,0}[a-30],errors);
  }
  return "Check funds and stock";
 }
}
