using System;
using System.IO;
using UnityEngine;
using UnityEditor;
public static class SimulationTests {
 static void Check(bool condition,string key){if(!condition)throw new Exception("Simulation failure • "+key);}
 static RunState New(int seed=17,int cash=100){var s=new RunState{seed=seed,cash=cash};s.Init();return s;}
 static void Shift(RunState s){for(int i=0;i<=4;i++)s.Apply(i);}
 static void Audit(RunState s){
  Check(s.Balanced(),"equity or inventory");
  Check(s.stock>=0&&s.ShelfCount>=0&&s.sim.rival.cash>=0&&s.sim.rival.stock>=0,"quantities");
  for(int j=0;j<3;j++){
   var rival=s.Competitor(j);int qty=0,cost=0;
   for(int n=0;n<5;n++){qty+=rival.inventory[n];cost+=rival.values[n];}
   Check(qty==rival.stock&&cost==rival.book&&rival.cash>=0,"rival reconciliation");
  }
 }
 public static void Run(){
  RunState.LoadRules();
  ProgressionChecks.Run();
  LifeChecks.Run();
  BankChecks.Run();
  RivalChecks.Run();
  AwayChecks.Run();
  HospitalityChecks.Run();
  ClientChecks.Run();
  CampaignChecks.Run();
  DeskChecks.Run();
  Verification.Retail();
  BusinessDay.Run();
  StudioChecks.Run();
  {
   var t=New(11,800);t.Schedule(0,9);t.Schedule(1,9);
   Check(t.sim.people[1].meeting==0,"overlap");
   t.Schedule(1,10);t.Advance(120);t.CallClient(0,false);
   Check(t.follow[0]>t.day&&t.sim.people[0].meeting==0,"follow-up");
   t.Advance(90,true);Check(t.sim.people[1].missedCalls==1,"offline missed call");
   var r=New(11,800);r.Apply(5);r.Apply(6);r.Apply(10);r.FillAll();r.Apply(2);
   for(int i=0;i<5;i++)r.tags[i]=6;
   r.rewards=r.pairs=true;int client=r.Shopper(0);r.sim.people[client].stamps=3;
   int before=r.cash,items=r.stock;
   Check(r.AddOn(0)>=0&&r.Reason(0)=="Ready","bundle eligible");
   r.Checkout();
   Check(r.cash==before+7&&r.stock==items-2&&r.orders[client]==1&&r.sim.people[client].stamps==0,"basket settlement");
   Audit(r);r.Apply(7);r.Rest();Check(r.demandDays==1&&r.ForecastUnits(0)+r.ForecastUnits(1)+r.ForecastUnits(2)+r.ForecastUnits(3)+r.ForecastUnits(4)>0,"demand history");
   Audit(r);Debug.Log("Planning checks passed");
  }
  var a=New();Shift(a);a.Apply(4);Check(a.day==1&&a.cash==150&&a.Hour==11,"A wage");
  Shift(a);a.Apply(5);Check(a.leased&&a.cash==0&&a.sim.skill[6]==2,"A lease");Audit(a);
  var b=New(11,700);b.Apply(5);b.Apply(6);b.Apply(10);b.Apply(2);
  while(b.Forecast>0)b.Checkout();b.Apply(7);b.Rest();Check(b.sim.net[1]<0&&b.stock==10,"B unshelved");
  for(int i=0;i<5;i++)b.tags[i]=100;
  b.Apply(10);b.FillAll();b.Apply(2);while(b.Forecast>0)b.Checkout();b.Apply(7);
  Check(b.stock==10&&b.sim.rival.sales>0,"B lost sales");b.Rest();
  for(int i=0;i<5;i++)b.tags[i]=5;
  b.Apply(11);b.Apply(15);Check(b.stock<10&&b.sim.net[1]<0,"B automation");Audit(b);
  var c=New(88,1500);c.Venture(0);c.Employ(1);c.Venture(2,1);c.Venture(3);
  c.sim.priceOffer=c.sim.clientBudget+5;c.Venture(3);Check(c.sim.buildStage==3,"C counter");c.Venture(3);
  for(int i=0;i<14&&c.sim.buildStage<7;i++)c.Venture(3);
  Check(c.sim.ar[2]>0&&c.delivered==1,"C invoice");
  for(int i=0;i<5&&c.sim.nextPayment!=0;i++)c.Rest();
  Check(c.sim.ar[2]==0&&c.sim.buildStage==8,"C collection");c.Venture(3);Check(c.sim.maintenance==1,"C service");Audit(c);
  bool win=false,loss=false;
  for(int seed=1;seed<=60;seed++){
   var t=New(seed,600);t.Venture(1);t.Venture(4);Check(t.sim.transit[0]==1&&t.lots[0]==0,"D transport");
   t.Rest();t.Advance(180);t.Venture(5);win|=t.tradeNet>0;loss|=t.tradeNet<0;Audit(t);
  }
  Check(win&&loss,"D two outcomes");
  c.Apply(5);c.Apply(6);c.Apply(11);c.Venture(1);c.Venture(4);c.Rest();c.Advance(240);
  Check(c.leased&&c.desk&&c.studio&&c.sim.team.Count==2,"E portfolio");Audit(c);
  var f=New();f.Apply(9);f.Apply(5);f.Rest();Check(f.cash<0&&f.debt>0,"F distress");Shift(f);Check(f.cash>0,"F recovery");Audit(f);
  int changed=0;
  for(int i=0;i<40;i++){
   var g=New(i,400);g.Apply(5);g.Apply(6);g.FillAll();g.sim.rival.markup=1;var r=g.Reason(0);
   g.sim.rival.markup=20;if(g.Reason(0)!=r)changed++;
  }
  Check(changed>0,"G price choice");Debug.Log("Scenarios A-G passed; changed buyer choices "+changed);
  var inv=New(42,1000);inv.Apply(5);inv.Operation(5);
  Check(inv.stock==0&&inv.Held==5,"supplier transit");inv.Advance(180);
  Check(inv.stock==5,"supplier arrival");inv.Operation(17);Check(inv.stock==4,"liquidation");Audit(inv);
  inv.Operation(12,1);int wallet=inv.cash;inv.Operation(12,1);Check(inv.cash==wallet&&inv.sim.marketingSpend==24,"campaign duplicate");
  inv.Operation(6);inv.Operation(10);inv.Advance(130);Check(!inv.Working(0),"leave");inv.Operation(11);Check(inv.staff==0,"dismissal");Audit(inv);
  var bank=New(91,1000);bank.Venture(7);bank.Venture(7);Check(bank.cash==900&&bank.invested==100,"single term");
  bank.Venture(12);int afterBuy=bank.cash;bank.Venture(13);bank.Venture(13);
  Check(bank.cash==900&&afterBuy<900&&bank.sim.fundUnits==0,"fund settlement");
  for(int i=0;i<29;i++)bank.Rest();
  Check(bank.invested==100,"early redemption");bank.Rest();
  Check(bank.invested==0&&bank.returns==bank.sim.depositRate,"term settlement");Audit(bank);
  int[][] jobsBySector={null,new[]{0,1,2},new[]{0,1,2},new[]{0,1,2},new[]{0,1,2},new[]{0,0,1,2,2,2,2},new[]{0,2},new[]{0,1,2},new[]{0,1,2,2,3},new[]{0,1,1,2},new[]{0,1,-1,2}};
  for(int k=1;k<=10;k++){
   int withSales=0;
   for(int n=1;n<=8;n++){
    var business=New(n,5000);business.Launch(k);business.Advance(180);
    Check(business.Summary(1)[0]==0&&business.Site(k)==0,"no automatic sales");
    foreach(int cmd in jobsBySector[k]){if(cmd==-1)business.Rest();else business.Operate(k,cmd);Audit(business);}
    if(business.Summary(7)[0]>0)withSales++;
    business.Rest();business.WindDown(0);Audit(business);
   }
   Check(withSales>0,"industry "+k);Debug.Log("Industry "+k+" sales paths "+withSales+"/8");
  }
  var mixed=New(919,45000);mixed.Apply(5);mixed.Venture(0);mixed.Venture(1);
  for(int i=1;i<=10;i++){mixed.Launch(i);mixed.Operate(i,0);}
  mixed.Expand(1,false);mixed.Direct(10,0);mixed.Direct(10,1);
  for(int i=0;i<365;i++){mixed.Rest();Audit(mixed);}
  Check(mixed.sim.funds.Length==15&&mixed.sim.journal.Count>4000,"mixed portfolio");
  Debug.Log("Mixed 15 account year passed • cash "+mixed.cash+" • entries "+mixed.sim.journal.Count);
  for(int k=1;k<=15;k++){
   var plan=new FloorPlan(k);
   var route=new System.Collections.Generic.List<Vector3>();
   for(int i=0;i<5;i++){
    Check(plan.Path(plan.Stand(i),plan.Queue,route),"visitor to reception "+k);
    Check(plan.Clear(plan.Stand(i)),"obstructed station "+k+"."+i);
    Check(plan.Path(new Vector3(0,0,-3.62f),plan.Stand(i),route),"no route "+k+"."+i);
    for(int j=0;j<5;j++){
     Check(plan.Path(plan.Stand(i),plan.Stand(j),route),"station route");
     Vector3 from=plan.Stand(i);foreach(var point in route){
      for(int l=1;l<=12;l++)Check(plan.Clear(Vector3.Lerp(from,point,l/12f)),"clipping "+k+"."+i+" to "+j);
      from=point;
     }
    }
   }
   Check(plan.Clear(plan.SecondQueue)&&Vector3.Distance(plan.SecondQueue,plan.Queue)>.6f&&plan.Path(new Vector3(.65f,0,-4.49f),plan.SecondQueue,route),"waiting line "+k);
   Check(plan.Clear(plan.Queue)&&plan.Path(new Vector3(0,0,-4),plan.Queue,route),"queue "+k);
  }
  Debug.Log("75 stations and 375 station routes passed");
  var venues=New(777,9000);venues.Launch(1);
  int paid=0;
  for(int i=0;i<14;i++){
   venues.Rest();venues.Advance(180);
   venues.AtStation(1,4,0,0,-1);int beforeTrust=venues.hostTrust[1];venues.AtStation(1,4,0,0,-1);
   Check(venues.hostTrust[1]==beforeTrust,"duplicate meeting");
   if(i==0){venues.outlets[0].quality=25;venues.AtStation(1,0,0,0,-1);venues.AtStation(1,1,0,0,-1);Check(venues.outlets[0].work==0,"unsafe kitchen");}
   venues.AtStation(1,3,0,0,-1);
   venues.AtStation(1,0,0,0,-1);venues.AtStation(1,1,0,0,-1);
   int n=venues.orders[3],openingGuest=venues.cash;venues.AtStation(1,2,0,0,3);
   if(venues.orders[3]>n){paid++;Check(venues.cash-openingGuest==venues.outlets[0].price,"guest charge");}
   else Check(venues.cash==openingGuest,"no charge on rejection");Audit(venues);
  }
  Debug.Log("Venue purchases "+paid+" of "+venues.outlets[0].visits);Check(venues.outlets[0].visits==14&&paid>0&&paid<14,"customer choices");
  var office=New(13,3000);office.Apply(5);office.Advance(180);office.DeskService(11,-1);office.DeskService(11,-1);Check(office.studio&&office.Worker(1)!=null,"office management");
  office.DeskService(12,-1);int after=office.sim.minute;office.DeskService(12,-1);Check(office.sim.minute==after,"supplier retry guard");
  office.AtStation(13,0,-1,0,-1);Check(office.debt>0,"bank counter");Audit(office);
  office.currentVenue=11;office.venueItem=2;office.CheckIn(11);
  var holding=New(104,8000);holding.Launch(2);holding.Launch(9);holding.Group(0,0);holding.Group(2,0);
  var worth=holding.NetWorth;var beforeGroup=holding.GroupResult(30);int beforeHQ=holding.sim.funds[6];holding.Group(3,0);var afterGroup=holding.GroupResult(30);Check(holding.sim.funds[6]==beforeHQ+50&&holding.NetWorth==worth&&afterGroup[2]==beforeGroup[2]&&beforeGroup[0]==afterGroup[0]&&beforeGroup[1]==afterGroup[1]&&beforeGroup[3]==afterGroup[3],"intercompany elimination");
  holding.Group(1,0);holding.Group(1,0);Check(holding.outlets.Count==4&&holding.outlets[3].parent==6,"acquisition");Audit(holding);
  {
   var books=New(310,6000);books.Apply(5);books.Expand(0,false);books.Launch(1);books.Group(0,0);
   books.Rest();books.Group(2,0);int joined=books.GroupResult(30)[1];
   books.Rest();int during=books.GroupResult(30)[1];
   books.Group(2,0);Check(books.GroupResult(30)[1]==during&&during-joined==18,"historic ownership");
   books.Rest();Check(books.GroupResult(30)[1]==during+12,"released accounts");
   int netBefore=books.NetWorth;
   books.SiteBank(0,0);Check(books.sim.owed[4]==25&&books.NetWorth==netBefore,"local debt");
   books.WindDown(0);Check(!books.outlets[0].closed,"unsettled credit");
   books.SiteBank(0,1);Check(books.sim.owed[4]==0&&books.NetWorth==netBefore,"repayment");
   books.SiteBank(0,2);int local=books.sim.funds[4];
   books.Venture(1);books.Venture(4,0);books.Advance(180);
   int cashBefore=books.cash,bookBefore=books.sim.book[3];
   books.SiteBank(0,5);Check(books.outlets[0].shelf[4]==1&&books.sim.book[4]==bookBefore&&books.sim.book[3]==0&&books.cash==cashBefore&&books.sim.funds[4]==local-bookBefore,"coffee transfer");
   books.SiteBank(0,0);for(int j=0;j<8;j++)books.Rest();
   Check(books.sim.owed[4]==0,"credit maturity");Audit(books);
   Debug.Log("Ownership, principal, maturity and inventory checks passed");
  }
  for(int sector=1;sector<=10;sector++){
   var firm=New(77+sector,4000);firm.Launch(sector);
   if(sector==3){firm.Operate(3,0);firm.SiteBank(0,3);firm.SiteBank(0,3);}
   firm.Staffing(0,0);var site=firm.outlets[0];int start=firm.Now;
   firm.Advance(360,true);
   Check(firm.Now==start+360&&site.output>0,"productive shift "+sector);
   int count=site.output;firm.Staffing(0,1);firm.Advance(120);
   Check(site.output==count,"leave "+sector);firm.Rest();
   Check(firm.sim.journal.Exists(e=>e.unit==4&&e.memo.StartsWith("Wages ")&&e.cost==site.wage),"industry payroll");
   Audit(firm);
  }
  Debug.Log("Ten industry shifts passed");
  {
   var portfolioTest=New(121,2500);int openingWorth=portfolioTest.NetWorth;
   portfolioTest.Security(0);portfolioTest.Security(2);Check(portfolioTest.NetWorth==openingWorth&&portfolioTest.bondFace==100&&portfolioTest.shares==1,"security purchases");
   int quote=portfolioTest.BondBid;portfolioTest.sim.rate+=2;Check(portfolioTest.BondBid<quote,"rate exposure");
   portfolioTest.Rest();portfolioTest.Security(1);Check(portfolioTest.shareBasis==0&&portfolioTest.shares==0,"share settlement");
   for(int j=0;j<RunState.rules.bondDays;j++){portfolioTest.Rest();Audit(portfolioTest);}
   Check(portfolioTest.bondFace==0&&portfolioTest.sim.journal.Exists(e=>e.memo=="Bond maturity"&&e.earn==RunState.rules.bondCoupon),"bond maturity");
   portfolioTest.Launch(1);var cafeSite=portfolioTest.outlets[0];cafeSite.permitUntil=portfolioTest.day-1;
   portfolioTest.Operate(1,0);Check(cafeSite.resource==0,"expired license");portfolioTest.Renew(0);portfolioTest.Operate(1,0);
   Check(cafeSite.resource==4,"renewed license");Audit(portfolioTest);
   var taxShop=New(811,5000);taxShop.Apply(5);taxShop.Apply(11);taxShop.Apply(6);
   for(int i=0;i<5;i++)taxShop.tags[i]=7;
   for(int j=0;j<30;j++){if(taxShop.stock<5)taxShop.Apply(6);taxShop.Rest();}
   Check(taxShop.salesTaxPaid>0,"retail tax paid");Audit(taxShop);
   Debug.Log("Markets, licenses and sales tax passed");
  }
  {
   var court=New(516,2000);court.Launch(1);court.SiteBank(0,2);court.SiteBank(0,0);court.SiteBank(0,0);
   for(int n=0;n<3;n++)court.SiteBank(0,4);
   for(int n=0;n<24;n++)court.Rest();
   Check(court.outlets[0].arrears>0,"site missed principal");
   court.Reorganize(0,false);Check(court.restructured==1&&court.sim.owed[4]>0,"site restructuring");
   for(int n=0;n<15;n++)court.Rest();
   int prior=court.NetWorth,courtLoss=court.sim.plant[4]-court.Recovery(court.outlets[0]);
   court.Reorganize(0,true);
   Check(court.outlets[0].closed&&court.sim.owed[4]==0&&court.sim.funds[4]==0&&court.NetWorth==prior-courtLoss&&court.failures==1,"bankruptcy accounting");
   Audit(court);int afterCourt=court.cash;Shift(court);Check(court.cash>afterCourt,"employment after bankruptcy");
   var market=New(891,1500);market.north.cash=0;market.north.markup=300;market.north.staff=0;market.Rest();market.Rest();market.Rest();
   Check(market.north.closed,"insolvent competitor");Audit(market);
   Debug.Log("Restructuring, bankruptcy and rival failure passed");
  }
  {
   var roster=New(118,1800);roster.Launch(1);roster.Staffing(0,0);
   var person=roster.outlets[0];person.morale=30;roster.Staffing(0,5);roster.Staffing(0,5);
   Check(person.morale==44,"daily bonus cap");
   roster.SiteBank(0,2);person.morale=16;person.stamina=0;
   roster.Rest();Check(person.wage==0&&person.lastTask=="Resigned","specialist resignation");Audit(roster);
  }
  var credit=New(310,2500);credit.Apply(5);credit.FinanceAction(0);Check(credit.line==25,"secured advance");
  credit.Personal(2);credit.Recruit(0,0,0);credit.Recruit(0,1,1);credit.wageOffer=30;credit.Recruit(0,4,1);
  Check(credit.staff==1&&credit.Worker(0).name!=null,"interview hire");
  for(int d=0;d<8;d++)credit.Rest();
  Check(credit.line==0&&credit.paidLine==1,"scheduled payment");credit.Recruit(0,5,0);Check(credit.Worker(0).promotions==1,"promotion");
  for(int d=0;d<22;d++)credit.Rest();
  Check(credit.levy==3,"property tax");credit.FinanceAction(2);Check(credit.levy==0&&credit.lastFiled>0,"filing");Audit(credit);
  var jobs=New(201,2000);Shift(jobs);jobs.route=true;jobs.Apply(14);
  for(int i=30;i<=32;i++){jobs.activity=i;jobs.jobCount=3;jobs.Apply(i);jobs.Rest();}
  for(int i=0;i<5;i++)Check(jobs.experience[i]==1,"job "+i);
  jobs.Personal(2);jobs.Personal(3);jobs.Personal(4);jobs.Personal(5);Check(jobs.apartment&&jobs.furnished&&!jobs.vehicle,"assets");Audit(jobs);
  var supplier=New(202,1500);supplier.Venture(1);supplier.Tender(0,0);supplier.Tender(0,1);
  for(int i=0;i<2;i++){supplier.Venture(4);supplier.Advance(420);}
  supplier.Tender(0,2);supplier.Tender(0,3);Check(supplier.lots[0]==0&&supplier.deal[0]==0&&supplier.trades==2,"tender");Audit(supplier);
  var studio=New(417,4000);studio.Venture(0);
  for(int j=0;j<3;j++){studio.SelectBrief(j);studio.Venture(3);studio.sim.priceOffer=studio.sim.clientBudget;studio.Venture(3);}
  Check(studio.backlog.Count==2,"parallel agreements");
  for(int j=0;j<3;j++){studio.SelectBrief(j);studio.sim.deadline=studio.day+7;for(int k=0;k<30&&studio.sim.buildStage<7;k++)studio.Venture(3);Check(studio.sim.buildStage==7,"parallel invoice");Audit(studio);}
  for(int j=0;j<5;j++)studio.Rest();
  Check(studio.sim.ar[2]==0&&studio.orders[5]==1&&studio.orders[6]==1&&studio.orders[7]==1,"parallel collections");Audit(studio);
  var group=New(109,6000);group.Apply(5);
  for(int i=0;i<3;i++){group.Expand(i,i==1);group.Direct(i,0);group.Direct(i,1);}
  for(int i=0;i<90;i++){group.Rest();Audit(group);}
  Check(group.outlets.Count==3&&group.history.Count>0&&group.sim.funds.Length==7,"branches");
  int net=0;foreach(var o in group.outlets){Check(o.sold>0,"branch demand");net+=group.sim.net[o.id];}
  int[] all=group.Summary(100);Check(all[0]-all[1]==net+group.total,"consolidation");
  group.CRM(8,0);group.CRM(8,3);Check(group.reminders[8]==0&&group.follow[8]>=group.day,"trade follow");
  Directory.CreateDirectory("Build/Sim/Checks");var path=Path.Combine("Build/Sim/Checks",Guid.NewGuid()+".json");RunState.testPath=path;
  try{
   Verification.Persistence();
   var planner=New(435,750);
   planner.Apply(5);planner.Rest();planner.Schedule(3,12);planner.pairs=planner.rewards=true;
   planner.sim.people[3].stamps=2;planner.Save();
   if(Application.platform==RuntimePlatform.WindowsEditor){
    using(var handle=File.Open(path,FileMode.Open,FileAccess.Read,FileShare.Read)){
     var release=new System.Threading.Thread(()=>{System.Threading.Thread.Sleep(60);handle.Dispose();});
     release.Start();planner.Save();release.Join();
    }
    Check(File.Exists(path+".bak")&&!File.Exists(path+".tmp"),"locked save recovery");
    Debug.Log("Temporary Windows lock recovery passed");
   }
   var restored=RunState.Load();
   Check(restored.sim.people[3].stamps==2&&restored.pairs&&restored.rewards&&restored.demandDays==1&&restored.sim.people[3].meeting==planner.day*1440+720,"restore planner");
   restored.CallClient(3,true);restored.Advance(400);
   Check(restored.sim.people[3].missedCalls==0&&restored.sim.people[3].meeting==0,"cancel planner");
   var empty=New(11,800);empty.Apply(5);empty.Apply(6);empty.Apply(10);empty.FillAll();empty.Apply(2);
   empty.rewards=empty.pairs=true;
   int first=empty.Shopper(0);empty.sim.people[first].stamps=3;empty.tags[empty.Wants(0)]=100;
   empty.Checkout();Check(empty.stock==10&&empty.sim.people[first].stamps==3&&empty.orders[first]==0,"reward preserved after refusal");Audit(empty);
   Debug.Log("Planner restoration and refusal checks passed");
   var preserved=New(90,1200);preserved.Rest();preserved.Save();
   var resumedMarket=RunState.Load();
   Check(resumedMarket.west.cash==preserved.west.cash&&resumedMarket.north.stock==preserved.north.stock,"market persistence");
   Audit(resumedMarket);
   holding.Save();var company=RunState.Load();
   Check(company.register.Count>=2&&company.GroupResult(30)[1]==holding.GroupResult(30)[1],"control save");
   office.Save();var resumed=RunState.Load();Check(resumed.currentVenue==11&&resumed.venueItem==2&&resumed.hostTrust[11]==8,"venue restoration");
   mixed.Save();var allReload=RunState.Load();Check(allReload.outlets.Count==11&&allReload.cash==mixed.cash&&allReload.sim.journal.Count==mixed.sim.journal.Count,"year save");Audit(allReload);
   group.Save();var loaded=RunState.Load();Check(loaded.outlets.Count==3&&loaded.history.Count==group.history.Count,"branch restore");Audit(loaded);
   loaded.WindDown(1);Audit(loaded);Check(loaded.outlets[1].closed&&loaded.sim.plant[5]==0,"closure");
   Debug.Log("Network, CRM, consolidated statements and 90 day portfolio restore passed");
   var s=New(43,500);s.Apply(5);s.Apply(6);s.Apply(11);s.lastUtc=DateTime.UtcNow.Ticks;s.Save();
   long now=s.lastUtc+TimeSpan.FromHours(5).Ticks;s.Offline(now);s.Save();
   var reload=RunState.Load();int count=reload.sim.journal.Count;
   Check(count==s.sim.journal.Count&&reload.Offline(now)==""&&reload.Offline(now-1)==""&&reload.sim.journal.Count==count,"H duplicate");Audit(reload);
   c.Save();var portfolio=RunState.Load();Audit(portfolio);
   Check(portfolio.studio&&portfolio.desk&&portfolio.leased&&portfolio.cash==c.cash&&portfolio.sim.team.Count==2&&portfolio.sim.journal.Count==c.sim.journal.Count,"portfolio restore");
   s.Save();s.Save();
   File.Copy(path,path+".tmp");File.WriteAllText(path,"broken");
   Check(RunState.Load().sim.journal.Count==count,"H temporary file");File.Delete(path+".tmp");
   Check(RunState.Load().cash==s.cash,"H backup");
   string json="{\"version\":1,\"day\":4,\"cash\":137,\"stock\":8,\"leased\":true}";
   File.WriteAllText(path,JsonUtility.ToJson(new Fixture{data=json,check=Hash128.Compute(json).ToString()}));
   var legacy=RunState.Load();Check(legacy.version==2&&legacy.cash==137&&legacy.stock==8&&legacy.leased,"H v1");Audit(legacy);
  }finally{RunState.testPath=null;foreach(var suffix in new[]{"",".tmp",".bak"})File.Delete(path+suffix);}
  Debug.Log("Scenario H migration, interrupted save and offline checks passed");
  Directory.CreateDirectory("Reports");
  using(var file=new StreamWriter("Reports/economy.csv")){
   file.WriteLine("policy,elapsed_ms_including_audit,seed,days,cash,net_worth,retail_profit,units,rival_sales,price_index,spoilage,entries");
   foreach(bool matching in new[]{true,false})
   foreach(int seed in new[]{7,73,741,1019}){
    var timer=System.Diagnostics.Stopwatch.StartNew();
    var t=New(seed,900);t.Apply(5);t.Apply(11);t.sim.autoBuy=true;t.match=matching;t.indexedPrices=true;
    for(int day=1;day<=365;day++){

     if(t.cash<120)Shift(t);
     if(t.staff==0&&t.cash>150)t.Apply(11);
     if(t.stock<3&&t.cash>100)t.Apply(16);
     t.Rest();Audit(t);Check(t.day==day+1,"I clock");
     if(day==7||day==30||day==90||day==365)file.WriteLine(string.Join(",",matching?"match":"indexed",timer.ElapsedMilliseconds,seed,day,t.cash,t.NetWorth,t.total,t.sales,t.RivalOrders,t.sim.priceIndex,t.sim.stockLoss,t.sim.journal.Count));
    }
   }
  }
  Debug.Log("Scenario I accounting and quantity invariants passed");
 }
 [Serializable]class Fixture{public string data,check;}
}
