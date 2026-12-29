using UnityEngine;
using static RunState;
public partial class Town {
 string info="";
 void Visit(int page){info="";Open(page);}
 void Execute(int action,int i=0){
  int before=s.day;info=s.Venture(action,i);s.Save();
  if(s.day!=before){Visit(16);Chime(true);}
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
   Txt("Setup costs reduce cash separately from operating profit.",56,994,608,54,21);
  }else if(panel==41){
   Sheet("Software studio","Cash "+Money(s.cash)+"    •    "+s.delivered+" projects delivered");
   Row(-1,216,68,"Brief","Days","Fee","Dev cost");
   for(int i=0;i<3;i++){
    int y=284+95*i;
    Row(i,y,95,Brief[i],""+s.TimeNeeded(i),Money(s.project==i?s.projectFee:s.Offer(i)),Money(s.DevCost*s.TimeNeeded(i)));
    if(s.studio&&s.project<0&&GUI.Button(new Rect(49,y,622,92),"",GUIStyle.none)){Execute(2,i);return;}
   }
   if(!s.studio){
    Txt("Choose a client brief and spend workdays building it. The client pays on delivery.",70,595,580,132);
    if(Button("Launch studio   $80",768))Execute(0);
   }else if(s.project<0){
    Txt("Tap a brief to sign. Follow up in CRM before signing to raise the fee by $15.",75,606,570,130);
    if(Button("Open CRM",763))Visit(44);
   }else{
    Txt(Accounts[5+s.project]+"   /   "+Brief[s.project]+"\n"+s.progress+" of "+s.TimeNeeded(s.project)+" days   •   "+Money(s.projectFee)+" on delivery",67,590,586,130);
    if(Button("Build one day   "+Money(s.DevCost),760))Execute(3);
   }
  }else if(panel==42){
   Sheet("Trading desk","Cash "+Money(s.cash)+"    •    Holdings at bid "+Money(s.Exposure));
   Row(-1,217,64,"Lot","Buy","Sell","Held","Cost total");
   for(int i=0;i<3;i++){
    int y=282+i*175;
    Row(i,y,68,AssetsList[i],Money(s.Rate(i,s.day)),Money(s.ExitPrice(i)),""+s.lots[i],Money(s.basis[i]));
    if(s.desk){
     if(Tap("Buy 1",54,y+73,291)){Execute(4,i);return;}
     if(Tap("Sell 1   /   End day",360,y+73,301,true)){Execute(5,i);return;}
    }
   }
   if(!s.desk){if(Button("Open desk   $50",814))Execute(1);}
   else if(Button("Wait for tomorrow’s prices",814,false))Execute(6);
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
   Sheet("Customers","Tap a retail or studio lead for a $5 follow-up");
   Row(-1,207,53,"Client","Orders","Spent","Last","Pitch");
   for(int i=0;i<10;i++){
    int y=262+65*i;
    Row(i,y,65,Accounts[i],""+s.orders[i],Money(s.spent[i]),s.lastSeen[i]==0?"Lead":"D"+s.lastSeen[i],i>=8?"Trade":s.follow[i]>=s.day?"Active":i<5?"Store":"Studio");
    if(i<8&&GUI.Button(new Rect(49,y,622,63),"",GUIStyle.none)){Execute(9,i);return;}
   }
  }else if(panel==45){
   Sheet("Investments","Cash "+Money(s.cash)+"   /   Interest earned "+Money(s.returns));
   Row(-1,218,65,"Option","Cost","Benefit");
   Row(0,285,93,"3-day deposit","$100","$108 back");
   Row(1,380,93,"Build tools","$90","Lower costs");
   Row(2,475,93,"Inventory","Market price","Variable");
   if(s.invested>0)Txt("$108 due at close of day "+s.matures,58,594,604,76);
   else if(Button("Lock $100 for 3 days",594))Execute(7);
   if(!s.tools&&s.studio&&s.project<0&&Button("Buy studio tools   $90",695,false))Execute(8);
   if(Button("Trade commodities",796,false))Visit(42);
  }
  if(panel!=40&&panel!=43){
   string hint=panel==44?"3 days: +$4 retail budget or +$15 project fee":panel==45?"Tools save $5 per day and shorten multi-day projects. Buy between contracts.":panel==42?"Quotes change daily. Selling below your cost realizes a loss.":"Development costs apply even before payment.";
   Txt(info==""?hint:info,62,929,596,108,23,"FFDB52");
  }
  if(Button("Back",1074,false))Visit(panel==40?10:panel==44?43:40);
 }
 void CompanyReport(){
  Sheet("Day "+s.reportDay+"   /   "+s.lastActivity,"Combined operating results");
  Row(-1,221,68,"Venture","Revenue","Costs","Profit");
  Row(0,290,80,"Retail",Money(s.gross),Money(s.cogs+s.fees),Money(s.profit));
  Row(1,371,80,s.division==""?"Other":s.division,Money(s.extraRevenue),Money(s.extraCost),Money(s.extraRevenue-s.extraCost));
  Row(-1,454,76,"Combined",Money(s.gross+s.extraRevenue),Money(s.cogs+s.fees+s.extraCost),Money(s.profit+s.extraRevenue-s.extraCost));
  Row(0,567,60,"Opening","Job pay","Deposit","Closing");
  Row(1,628,77,Money(s.opening),Money(s.activityPay),Money(s.redemption),Money(s.closing));
  Txt("Inventory costs are paid on purchase. Deposit payouts include the $100 principal.",73,730,574,120,24);
  if(Button("View growth",890,false))Visit(43);
  if(Button("Continue",1060))Visit(-1);
 }
}
