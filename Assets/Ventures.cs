using System;
public partial class RunState{
 public bool studio,desk,tools;
 public int companyVersion,project=-1,progress,projectFee,delivered,trades,softwareNet,tradeNet,invested,matures,returns;
 public int[] lots=new int[3],basis=new int[3],orders=new int[10],spent=new int[10],lastSeen=new int[10],follow=new int[10];
 public int[] dates=new int[7],revenues=new int[7],profits=new int[7],clients=new int[7];
 public int extraRevenue,extraCost,extraCash,redemption,historyCount,clientDay;
 public string division="";
 public static readonly string[] Accounts={"Asha","Kabir","Riya","Neel","Tara","Bloom Café","Metro Gym","Orbital","Nova Parts","East Mart"};
 public static readonly string[] Brief={"Web page","Booking app","CRM build"}, AssetsList={"Coffee","Cotton","Copper"};
 public static readonly int[] Quotes={76,138,208};
 public void InitFirms(){
  InitScopes();
  if(companyVersion>0)return;
  companyVersion=1;project=-1;
  lots=new int[3];basis=new int[3];orders=new int[10];spent=new int[10];lastSeen=new int[10];follow=new int[10];
  dates=new int[7];revenues=new int[7];profits=new int[7];clients=new int[7];
 }
 public int CustomerCount{get{int c=0;foreach(int n in orders)if(n>0)c++;return c;}}
 public int Rate(int i,int when)=>Math.Max(2,sim.market[i]+(Working(2)?1:3)+(supplier==1?-4:supplier==2?3:0));
 public int ExitPrice(int i)=>Spot(i,0);
 public int TimeNeeded(int i)=>sim.lead==i&&sim.buildStage>=2?sim.estimate:backlog.Find(x=>x.lead==i&&x.stage>=2)?.estimate??Estimate(i);
 public int Offer(int i)=>ProjectQuote(i);
 public int DevCost=>(tools?10:14)+OutputPenalty*2;
 public int VentureProfit{get{int sum=total+softwareNet+tradeNet;foreach(var o in outlets)sum+=sim.net[o.id];return sum;}}
 public int Effort=>sales+delivered*5+Math.Min(6,trades*2)+Math.Min(5,(sim.skill[0]+sim.skill[5]+sim.skill[6])/3);
 public int Exposure{get{int n=0;for(int i=0;i<3;i++)n+=Mark(i);return n;}}
 public void Contact(int i,int amount,int unit=-1,string memo="Payment"){
  LogClient(i,unit<0?(i<5?1:i<8?2:3):unit,memo,amount);
  if(amount<=0)return;
  if(sponsor[i]>0){if(follow[i]>=day)converted[sponsor[i]-1]++;sponsor[i]=0;}
  if(lastSeen[i]!=day)clientDay++;
  lastSeen[i]=day;orders[i]++;spent[i]+=amount;
 }
 void LogDay(){
  for(int i=6;i>0;i--){dates[i]=dates[i-1];revenues[i]=revenues[i-1];profits[i]=profits[i-1];clients[i]=clients[i-1];}
  var summary=Summary(1);dates[0]=day;revenues[0]=summary[0];profits[0]=summary[0]-summary[1];clients[0]=clientDay;
  historyCount=Math.Min(7,historyCount+1);clientDay=0;
 }

 public string Stage=>new[]{"Browse leads","Discovery","Proposal","Counteroffer","Development","Review & QA","Deploy","Await payment","Support"}[sim.buildStage];
 public string Venture(int action,int i=0){
  Init();if(Inside)return "Finish your shift first";
  if(i<0||i>=10)return "Invalid selection";
  var m=sim;
  switch(action){
   case 0:
    if(studio||cash<80)break;
    Post(2,"Studio equipment",-80,plant:80);studio=true;Advance(60);return "Studio launched";
   case 1:
    if(desk||cash<50)break;
    Post(3,"Trading licence",-50,plant:50);desk=true;Advance(60);return "Desk opened";
   case 2:
    if(!studio||project>=0||i>2||PipelineStage(i)!=0||m.nextPayment!=0||m.buildStage!=0)break;
    LogClient(i+5,2,"Qualified");m.lead=i;m.buildStage=1;Advance(30);return "Client qualified";
   case 3:return Develop();
   case 4:
    if(!desk||i>2||m.transit[i]!=0||lots[i]>=12||m.available[i]<=0)break;
    int buy=Rate(i,day)+Freight;if(cash<buy)break;
    Post(3,"Freight and "+AssetsList[i],-buy,goods:buy);
    cargo.Add(new Shipment{sku=i,source=supplier,cost=buy,ordered=day,freight=Freight,grade=supplier==1?-2:supplier==2?3:0});
    if(Working(2))Worker(2).output++;
    m.available[i]--;basis[i]+=buy;m.transit[i]=1;m.dueAt[i]=Now+TransitTime;grade[i]+=supplier==1?-2:supplier==2?3:0;Advance(30);return "Transit "+TransitTime/60+"h from order";
   case 5:
    if(!desk||i>2||lots[i]==0||m.transit[i]!=0)break;
    StartLedger();division="Trading";
    int sale=ExitPrice(i),margin=SpotMargin(i),cost=ReleaseCargo(i);
    Post(3,"Wholesale "+AssetsList[i],sale,goods:-cost,earn:sale,cost:cost);
    Contact(8+i%2,sale,3,"Spot "+AssetsList[i]);trades++;m.skill[7]++;Advance(60);return "Margin "+margin+" after storage";
   case 6:
    if(!desk)break;Rest();return "Next session";
   case 7:
    if(cash<100||invested>0)break;
    Post(0,"Term deposit",-100,goods:100);invested=100;matures=day+29;m.depositRate=Math.Max(1,m.rate/3);return "Matures day "+matures;
   case 8:
    if(!studio||tools||cash<90||project>=0)break;
    Post(2,"Build tools",-90,plant:90);tools=true;Advance(60);return "Tools installed";
   case 9:
    if(i>=8||cash<5||follow[i]>=day||(i>=5&&project==i-5))break;
    Post(i<5?1:2,"Follow up "+Accounts[i],-5,cost:5);m.people[i].called=day;
    m.skill[8]++;Advance(30);
    if(Roll(145+i,100)>Relationship(i)+m.skill[8]/2){follow[i]=day;return "No reply • try another day";}
    follow[i]=day+2;return "Warm lead through day "+follow[i];
   case 10:if(m.buildStage==2){m.priceOffer+=5;if(m.priceOffer>m.clientBudget+35)m.priceOffer=Math.Max(10,m.clientBudget-30);return "Quote adjusted";}break;
   case 11:
    if(m.buildStage==7)break;
    if(m.buildStage>=4)FinishAgreement(5+m.lead,ProductsIT[scopes[m.lead].type],"Cancelled",0);
    Refund(m.lead);project=-1;m.buildStage=0;progress=0;Advance(30);return "Contract closed";
   case 12:
    if(cash<m.fundPrice)break;Post(0,"Fund purchase",-m.fundPrice,goods:m.fundPrice);m.marketFund+=m.fundPrice;m.fundUnits++;return "Unit purchased";
   case 13:
    if(m.fundUnits==0)break;int b=m.marketFund/m.fundUnits;m.marketFund-=b;m.fundUnits--;
    int delta=m.fundPrice-b;Post(0,"Fund redemption",m.fundPrice,goods:-b,earn:Math.Max(0,delta),cost:Math.Max(0,-delta));return "Realised "+delta;
  }
  return "Check eligibility, supply and cash";
 }
 string Develop(){
  var m=sim;int i=m.lead;if(!studio)return "Open a studio";
  var scope=scopes[i];
  switch(m.buildStage){
   case 1:
    m.clientBudget=Math.Max(25,Offer(i)+Roll(i+500,35)-15);
    m.priceOffer=Math.Max(20,Offer(i));m.estimate=TimeNeeded(i);m.deadline=day+2+m.estimate/2-(scope.source==7?1:0);
    m.buildStage=2;Advance(60);return "Budget and scope discovered";
   case 2:
    if(m.priceOffer>m.clientBudget+15){m.buildStage=0;Advance(90);return "Bid rejected • qualify another lead";}
    if(m.priceOffer>m.clientBudget){m.buildStage=3;m.priceOffer=m.clientBudget;Advance(45);return "Client countered";}
    goto case 3;
   case 3:
    Sign(i+5,2,ProductsIT[scope.type],m.priceOffer);LogClient(i+5,2,"Signed",m.priceOffer);project=i;projectFee=m.priceOffer;scope.blocks=scope.revision=scope.demonstrated=scope.review=0;if(scope.billing==3)Prepayment(i,projectFee/4);progress=0;m.quality=0;m.buildStage=4;Advance(30);return "Agreement signed";
   case 4:
    if(cash<DevCost)return "Need funds to build";
    Post(2,"Development",-DevCost,cost:DevCost);
    var dev=Worker(1);progress++;scope.blocks++;
    if(!scope.solo&&Working(1)){progress+=dev.skill/4;dev.output++;m.quality+=dev.skill;}
    m.skill[5]++;m.quality+=10+Math.Min(5,m.skill[5])-OutputPenalty;
    if(scope.billing==2&&progress*2>=m.estimate)Prepayment(i,projectFee/3);
    if(progress>=m.estimate)m.buildStage=5;
    Advance(180);return "Development block logged";
   case 5:
    if(cash<5)return "Need $5 for QA";
    Post(2,"QA",-5,cost:5);m.quality+=10;
    if(m.quality<m.estimate*8+Roll(650,15)+scope.defects*2){scope.defects=Math.Min(4,scope.defects+1);Advance(90);return "Regression found • retest";}
    m.buildStage=6;Advance(60);return "QA passed";
   case 6:
    int billed=scope.billing==1?Math.Max(1,scope.blocks)*Math.Max(1,projectFee/Math.Max(1,m.estimate)):projectFee;
    int delay=Math.Max(0,day-m.deadline);
    int fee=Math.Max(0,billed-10*delay);
    if(delay>0)m.people[i+5].satisfaction=Math.Max(0,m.people[i+5].satisfaction-5*delay);
    if(scope.prepaid>fee){int diff=scope.prepaid-fee;Post(2,"Advance refund",-diff,owed:-diff);scope.prepaid=fee;}
    FinishAgreement(i+5,ProductsIT[scope.type],"Delivered",fee);
    retainedAdvance[i]=scope.prepaid;
    if(scope.prepaid>0){Post(2,"Earned advance",0,owed:-scope.prepaid,earn:scope.prepaid);fee-=scope.prepaid;scope.prepaid=0;}
    libraries[scope.type]++;delivered++;m.buildStage=7;
    activeInvoice=fee;LogClient(i+5,2,"Invoice",fee);m.invoiceClient=i+5;m.nextPayment=day+1+Roll(409,3);Post(2,"Invoice",0,ar:fee,earn:fee);
    project=-1;progress=0;Advance(30);return "Invoiced $"+fee;
   case 7:return "Collection due day "+m.nextPayment;
   case 8:
    if(cash<5)return "Support needs $5";
    Post(2,"Support labour",-5,cost:5);int value=m.quality>=15?21:0;
    Post(2,"Support fee",value,earn:value);if(value>0)Contact(i+5,value,2,"Support fee");m.buildStage=0;m.maintenance++;scope.nextService=day+7;scope.retainerUntil=day+28;Advance(90);return "Support complete";
  }
  return "Select a client";
 }
}
