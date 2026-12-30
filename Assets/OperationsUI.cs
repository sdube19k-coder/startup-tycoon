using UnityEngine;
using static RunState;
public partial class Town {
 int teamRole,period,skillPick,account=-1,journalPage;
 readonly string[] skills={"Sales","Negotiation","Finance","Marketing","Leadership","Development","Operations","Investing","Communication","Strategy"};
 readonly string[] firms={"Personal","Retail","Software","Trading"};
 readonly int[] periods={1,7,30,365};
 void Command(int a,int i=0){
  info=s.Operation(a,i);s.Save();Chime(false);
 }
 void Operations(){
  if(panel==94){PerformancePanel();return;}
  if(panel==93){HousingPanel();return;}
  if(panel==90){BankingPanel();return;}
  if(panel==91){TaxHistory();return;}
  if(panel==89){RivalPanel();return;}
  if(panel==88){HospitalityPanel();return;}
  if(panel==87){AwayPanel();return;}
  if(panel==85){ClientBoard();return;}
  if(panel==86){ProfileCard();return;}
  if(panel==84){CampaignPanel();return;}
  if(panel==83){ShiftPanel();return;}
  if(panel==82){CargoPanel();return;}
  if(panel==81){ProductPanel();return;}
  if(panel==80){DealPanel();return;}
  if(panel==79){Payables();return;}
  if(panel==78){ReportsPanel();return;}
  if(panel==77){Purchasing();return;}
  if(panel==76){RecoveryPanel();return;}
  if(panel==75){Markets();return;}
  if(panel==74){TeamPanel();return;}
  if(panel==73){SitePanel();return;}
  if(panel==71||panel==72){Planner();return;}
  if(panel==69){Board();return;}
  if(panel>=67){IndustryPanel();return;}
  if(panel>=65){Office();return;}
  if(panel>=62){CareerPanel();return;}
  if(panel==61){TradePanel();return;}
  if(panel>=58){NetworkPanel();return;}
  var m=s.sim;if(account>=m.funds.Length)account=-1;
  string cash=Money(s.cash);
  if(panel==50){
   Sheet("Day "+s.day+"   /   "+s.TimeLabel,s.Calendar+"    •    "+cash);
   Row(-1,217,56,"Energy","Hunger","Stress","Health");Row(0,274,67,""+m.energy,""+m.hunger,""+m.stress,""+m.health);
   if(Tap("Workforce",55,364,298))Visit(51);
   if(Tap("Finance",367,364,298))Visit(52);
   if(Tap("Marketing",55,466,298))Visit(53);
   if(Tap("Competition",367,466,298))Visit(54);
   if(Tap("Skills",55,568,298))Visit(55);
   if(Tap("Supply",367,568,298))Visit(56);
   if(Tap("Eat   "+Money(s.Index(3)),55,670,298))Command(2);
   if(Tap("Wait 1h",367,670,298))Command(0);
   if(Tap("Branches",55,771,298))Visit(58);
   if(Tap("Rest",367,771,298)){Command(1);info="Day "+s.day+" • "+s.News;}
  }else if(panel==51){
   Sheet("Workforce",s.TimeLabel+"    /    "+cash+"    •    Choose a role");
   Row(-1,220,55,"Role","Name","Wage","Morale");
   for(int i=0;i<3;i++){
    var a=s.Worker(i);int y=277+80*i;
    Row(i,y,80,new[]{"Cashier","Developer","Buyer"}[i],a==null?"Vacant":a.name,Money(a==null?s.Expected(i):a.wage),a==null?"—":""+a.morale);
    if(GUI.Button(new Rect(49,y,622,78),"",GUIStyle.none)){teamRole=i;info="";}
   }
   var e=s.Worker(teamRole);
   Txt(firms[teamRole+1]+"    /    "+(e==null?"Recruit for $35":e.name+"   •   Skill "+e.skill+"   •   "+(s.Working(teamRole)?"On duty":"Off duty")),55,529,610,68);
   if(e==null){if(Button("Hire   /   "+Money(s.Expected(teamRole))+" per day",640))Command(6,teamRole);if(Button("Recruit candidates",744,false))Visit(65);}
   else{
    if(Tap("Train $15",55,616,295))Command(7,teamRole);
    if(Tap("Bonus $8",362,616,295))Command(8,teamRole);
    if(Tap("Shift "+(e.start/60)+"–"+(e.start/60+8),55,713,295))Command(9,teamRole);
    if(Tap("Give leave",362,713,295))Command(10,teamRole);
    if(Button("Review & promotion",811,false))Visit(65);
   }
  }else if(panel==52){
   Sheet("Finance","Net worth "+Money(s.NetWorth)+"   /   Credit "+s.Credit+"/100");
   Row(-1,213,54,"Account","Cash","Assets¹","Due","Equity");
   int start=account<4?0:4+(account-4)/4*4;
   for(int i=start;i<Mathf.Min(start+4,m.funds.Length);i++)Row(i,268+(i-start)*61,61,s.AccountName(i),Money(m.funds[i]),Money(m.plant[i]+m.book[i]+m.ar[i]),Money(m.owed[i]),Money(m.equity[i]));
   Txt("¹ Noncash assets include "+Money(m.ar[2])+" receivable. Tax paid "+Money(m.tax),56,518,608,60,21);
   int span=periods[period];var z=s.Summary(span,account);
   Row(-1,588,54,"Revenue","Costs","Profit","Cash flow");
   Row(0,643,65,Money(z[0]),Money(z[1]),Money(z[0]-z[1]),Money(z[2]));
   if(Tap(span+(span==1?" day":" days")+"   /   Change",56,729,290))period=(period+1)%4;
   if(Tap("Journal",365,729,290)){journalPage=0;Visit(57);}
   if(Tap(account<0?"All firms":s.AccountName(account),56,832,290))account=account==m.funds.Length-1?-1:account+1;
   if(Tap("Statements",365,832,290))Visit(78);
   if(s.late>0&&Tap("Extend loan 5d • $8",365,920,290))Command(14);
  }else if(panel==53){
   Sheet("Local outreach",cash+"    /    Retail marketing");
   Row(-1,216,64,"Leads","Orders","Margin","Spend");
   Row(0,280,72,""+m.adLeads,""+m.marketingHits,Money(m.marketingGross),Money(m.marketingSpend));
   Txt("Attributed margin less spend   "+Money(m.marketingGross-m.marketingSpend),64,350,590,45);
   if(Button("Campaigns & results",520))Visit(84);
   Txt(m.marketingUntil>=s.day?"Campaign active through day "+m.marketingUntil:"Choose a channel, audience, duration and budget.",60,632,600,114,24);
   if(Tap("Stock planner",55,395,296))Visit(71);
   if(Tap("Calendar",365,395,300))Visit(72);
   if(Button(m.discount?"Remove discount":"Reduce shelf prices by $2",819))Command(13);
  }else if(panel==54){
   Sheet("Competition",s.News+"    /    Lifetime retail orders");
   Row(-1,210,56,"Shop","Orders","Stock","Staff","Sites");
   Row(0,268,60,"Mine",""+m.customerSales,""+s.stock,""+s.staff,""+(s.leased?1:0));
   for(int j=0;j<3;j++){
    var r=s.Competitor(j);
    Row(j+1,329+j*61,61,r.name.Split(' ')[0],""+r.sales,""+r.stock,""+r.staff,r.closed?"Closed":""+r.branches);
   }
   int share=m.customerSales*100/Mathf.Max(1,m.customerSales+s.RivalOrders);
   Txt("Home shop share   "+share+"%",55,520,610,60);
   Box(70,592,580,24,"0A1630");if(share>0)Box(70,592,5.8f*share,24,"36D89C");
   Row(-1,641,56,"Shop","Cash","Net","Ads","Quality");
   for(int j=0;j<3;j++){
    var r=s.Competitor(j);
    Row(j,699+j*60,60,r.name.Split(' ')[0],Money(r.cash),Money(r.revenue-r.cost),Money(r.ad),r.quality+" / 6");
   }
  }else if(panel==55){
   Sheet("Skills","Select a skill to train");
   for(int i=0;i<10;i++)if(Tap(skills[i]+"  "+m.skill[i],52+i%2*311,240+i/2*98,302,i==skillPick))skillPick=i;
   if(Button("Train 90 min   /   $10",770))Command(3,skillPick);
  }else if(panel==56){
   Sheet("Supply & operations","Warehouse "+s.Held+"/"+rules.capacity+"  •  Losses "+Money(m.stockLoss));
   Row(-1,210,52,"Item","Spot","3h","Supply","Due");
   for(int i=0;i<5;i++){var pending=m.lots.Find(b=>b.sku==i&&b.arrival>0);
    Row(i,265+i*57,57,Products[i],Money(s.UnitCost(i)),Money(s.UnitCost(i,true)),""+m.available[i],pending==null?"—":pending.count+" pcs");}
   if(Tap("Order 5   "+Money(s.CasePrice(1,true)),56,572,300))Command(5);
   if(Tap(m.autoBuy?"Auto buy ON":"Auto buy OFF",364,572,297))Command(4);
   if(Tap("Retail POS $18",55,681,296))Command(15);
   if(Tap("Purchase orders",364,681,297))Visit(77);
   if(Button("Use coffee lot for two retail packs",785,false))Command(16);
  }else if(panel==57){
   int pages=Mathf.Max(1,(m.journal.Count+7)/8);
   journalPage=Mathf.Clamp(journalPage,0,pages-1);
   Sheet("Journal","All accounts    /    Page "+(journalPage+1)+" of "+pages);
   Row(-1,208,56,"Day","Account","Activity","Cash","Net");
   for(int i=0;i<8;i++){
    int idx=m.journal.Count-1-journalPage*8-i;if(idx<0)break;
    var e=m.journal[idx];string label=e.memo.Replace("Transfer from ","From ").Replace("Transfer to ","To ");
    for(int j=0;j<m.funds.Length;j++)label=label.Replace("From "+j,"From "+s.AccountName(j)).Replace("To "+j,"To "+s.AccountName(j));
    Row(i,265+i*69,69,""+e.day,s.AccountName(e.unit),label,Money(e.cash),Money(e.earn-e.cost));
   }
   if(journalPage>0&&Tap("Newer",56,826,290))journalPage--;
   if(journalPage+1<pages&&Tap("Older",365,826,290))journalPage++;
   if(Button("Liquidate oldest lot at half cost",930,false))Command(17);
  }
  if(panel==50){if(Tap("Personal life",55,913,297))Visit(64);if(Tap("Credit & tax",365,913,297))Visit(66);}
  else if(panel==54){if(Button("Compare stores",931,false))Visit(89);}
  else if(panel!=57&&!(panel==52&&s.late>0))Txt(info!=""?info:m.alert!=""?m.alert:"Daily overhead "+Money(s.DailyCost)+"    •    "+s.News,60,909,600,112,23,"FFDC61");
  if(Button("Back",1070,false))Visit(panel==50?10:panel==57?52:50);
 }
}
