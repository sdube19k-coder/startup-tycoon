using UnityEngine;
using static RunState;
public partial class Town {
 string info="";
 void Visit(int page){info="";Open(page);}
 void Execute(int action,int i=0){
  int before=s.day;info=s.Venture(action,i);s.Save();
  if(s.day!=before){report=info;Visit(16);Chime(true);}
 }
 void Portfolio(){
  if(panel==40){
   Sheet("My startups","Day "+s.day+"    /    Cash "+Money(s.cash)+"    /    Net operations "+Money(s.VentureProfit));
   Row(-1,216,64,"Venture","Status","Profit");
   Row(0,280,64,"Retail",s.leased?"Open":"$200 lease",Money(s.total));
   Row(1,344,64,"Software",s.studio?"Open":"$80 setup",Money(s.softwareNet));
   Row(2,408,64,"Trading",s.desk?"Open":"$50 setup",Money(s.tradeNet));
   if(Button("Retail   /   Shop management",508,false))Visit(12);
   if(Button("Software   /   Client projects",607,false))Visit(41);
   if(Button("Trading   /   Wholesale market",706,false))Visit(42);
   if(Button("CRM   /   Customers & growth",805))Visit(43);
   if(Button("Investments",904,false))Visit(45);
   if(Button("Other industries",997,false))Visit(67);
  }else if(panel==41){
   Sheet("Software studio","Cash "+Money(s.cash)+"    •    "+s.delivered+" projects delivered");
   Row(-1,216,68,"Brief","Blocks","Fee","Dev cost");
   for(int i=0;i<3;i++){
    int y=284+95*i;
    Row(i,y,95,ProductsIT[s.scopes[i].type]+(s.PipelineStage(i)>0?" • "+s.PipelineStage(i):""),""+s.TimeNeeded(i),Money(s.project==i?s.projectFee:s.Offer(i)),Money(s.DevCost*s.TimeNeeded(i)));
    if(s.studio&&GUI.Button(new Rect(49,y,622,92),"",GUIStyle.none)){s.SelectBrief(i);s.Save();info="";return;}
   }
   if(s.studio&&Tap("Project planning",55,905,608)){leadPick=s.sim.lead;Visit(80);return;}
   if(!s.studio){
    Txt("Sign a brief and build in 3-hour blocks. After QA, invoice the client. Payment takes 1–3 days.",70,595,580,132);
    if(Button("Launch studio   $80",768))Execute(0);
   }else if(s.sim.buildStage==0){
    Txt("Tap a brief to qualify a lead. Fees are estimates, each block is 3 hours.",75,593,570,122);
    if(Button("Open CRM",763))Visit(44);
   }else{
    var m=s.sim;int stage=m.buildStage;
    string status=stage==1?"Discover requirements":stage==2||stage==3?"Budget "+Money(m.clientBudget)+"   /   Quote "+Money(m.priceOffer):stage==7?"Invoice "+Money(s.activeInvoice)+" due day "+m.nextPayment:"Progress "+s.progress+"/"+m.estimate+"   /   Due day "+m.deadline;
    Txt(Accounts[m.lead+5]+"   •   "+s.Stage+"\n"+status,61,576,598,104,25);
    if(stage!=7&&Button(new[]{"","Discovery meeting","Submit proposal","Accept counter","Build 3h   "+Money(s.DevCost),"Run QA   $5","Deploy & invoice","","Provide support"}[stage],692)){Execute(3);return;}
    if(stage==2&&Tap("Change quote",55,797,300))Execute(10);
    if(stage!=7&&Tap("Drop brief",365,797,300))Execute(11);
    if(stage==7&&Button("Wait one hour",693)){Command(0);return;}
   }
  }else if(panel==42){
   Sheet("Trading desk","Cash "+Money(s.cash)+"    •    Holdings at bid "+Money(s.Exposure));
   Row(-1,217,64,"Lot","Buy","Sell","Here + due","Cost total");
   for(int i=0;i<3;i++){
    int y=282+i*175;
    Row(i,y,68,AssetsList[i],Money(s.Rate(i,s.day)),Money(s.ExitPrice(i)),s.lots[i]+" + "+s.sim.transit[i],Money(s.basis[i]));
    if(s.desk){
     if(Tap("Buy + freight "+Money(s.Freight),54,y+73,291)){Execute(4,i);return;}
     if(Tap("Sell 1   /   1 hour",360,y+73,301,true)){Execute(5,i);return;}
    }
   }
   if(!s.desk){if(Button("Open desk   $50",814))Execute(1);}
   else {if(Tap("Next day",55,814,290))Execute(6);if(Tap("Buyer orders",360,814,300))Visit(61);}
  }else if(panel==43){
   Sheet("Growth","Customers "+s.CustomerCount+"    /    Sales include all businesses");
   Row(-1,212,58,"Day","Buyers","Revenue","Profit");
   int recent=0,prior=0;
   for(int i=0;i<s.historyCount;i++){
    Row(i,272+63*i,63,""+s.dates[i],""+s.clients[i],Money(s.revenues[i]),Money(s.profits[i]));
    if(i<3)recent+=s.revenues[i];else if(i<6)prior+=s.revenues[i];
   }
   Txt(s.historyCount<6?"Close six days for a growth comparison.":"Last 3 days   "+Money(recent)+"   /   Previous 3   "+Money(prior)+"\nRevenue change   "+(prior==0?Money(recent):((recent-prior)*100f/prior).ToString("+0.0;-0.0;0")+"%"),65,735,590,103);
   if(Button("Customer directory",871))Visit(44);
  }else if(panel==44){
   Sheet("Customers","Tap a client for history and follow-up");
   Row(-1,207,53,"Client","Orders","Spent","Last","Pitch");
   for(int i=0;i<10;i++){
    int y=262+65*i;
    Row(i,y,65,Accounts[i],""+s.orders[i],Money(s.spent[i]),s.lastSeen[i]==0?"Lead":"D"+s.lastSeen[i],i>=8?"Trade":s.follow[i]>=s.day?"Active":i<5?"Store":"Studio");
    if(GUI.Button(new Rect(49,y,622,63),"",GUIStyle.none)){client=i;timeline=0;Visit(60);return;}
   }
  }else if(panel==45){
   Sheet("Investments","Cash "+Money(s.cash)+"   /   Interest earned "+Money(s.returns));
   Row(-1,218,65,"Option","Cost","Benefit");
   Row(0,285,93,"30 days","$100","+"+Mathf.Max(1,s.sim.rate/3)+"%");
   Row(1,380,93,"Build tools","$90","Lower costs");
   Row(2,475,93,"Inventory","Market price","Variable");
   if(s.invested>0)Txt(Money(100+s.sim.depositRate)+" due day "+s.matures,58,594,604,76);
   else if(Button("Lock $100 for 30 days",594))Execute(7);
   if(!s.tools&&s.studio&&s.project<0&&Button("Buy studio tools   $90",695,false))Execute(8);
   if(Tap("Buy fund "+Money(s.sim.fundPrice),55,796,290))Execute(12);
   if(Tap("Sell 1 of "+s.sim.fundUnits,360,796,303))Execute(13);
  }
  if(panel==44){if(Button("Sales pipeline   /   "+s.DueCalls+" calls due",934))Visit(85);}
  else if(panel!=40&&panel!=43){
   string hint=panel==44?"A warm reply may improve the next offer.":panel==45?"Fund prices can fall. Tools cut block costs by $4.":panel==42?Dealers[s.supplier]+" • "+s.TransitTime/60+"h transit. Storage $1 per lot per night.":"Late delivery costs $10 per day. QA may require retests.";
   Txt(info==""?hint:info,62,panel==41?990:929,596,panel==41?81:108,21,"FFDB52");
  }
  if(Button("Back",panel==40?1095:1074,false))Visit(panel==40?10:panel==44?43:40);
 }
}
