using static RunState;
public partial class Town{
 int plannerClient,bookHour=10;
 void Planner(){
  if(panel==71){
   Sheet("Stock planner","Tomorrow • "+(s.demandDays==0?"Opening estimate":s.demandDays==1?"1 day of demand":s.demandDays+" days of demand"));
   Row(-1,215,60,"Product","Usable","Demand","Short","Cost");
   for(int i=0;i<5;i++){
    int need=s.ForecastUnits(i),have=s.UsableTomorrow(i),n=System.Math.Max(0,need-have);
    Row(i,275+i*64,64,Products[i],""+have,""+need,""+n,Money(n*s.UnitCost(i)));
   }
   Txt("Includes deliveries. Excludes expiring stock.",55,598,610,58,22);
   if(Tap("Bundles  "+(s.pairs?"ON":"OFF"),55,667,297,s.pairs)){s.pairs=!s.pairs;s.Save();}
   if(Tap("Rewards  "+(s.rewards?"ON":"OFF"),365,667,297,s.rewards)){s.rewards=!s.rewards;s.Save();}
   Txt("Bread + milk, apples + cereal, coffee + bread. Affordable pairs save $2 on the second item.",55,760,610,102,23);
   Txt("After 3 paid orders, save up to $3 on the next. One stamp per basket.",55,865,610,85,23);
   if(Button("Client calendar",960))Visit(72);
  }else{
   Sheet("Client calendar","Day "+s.day+"   •   "+s.TimeLabel+"   /   Call within the booked hour");
   Row(-1,213,53,"Client","Goal","Booking","Stamps");
   int start=plannerClient/5*5;
   for(int j=0;j<5;j++){
    int i=start+j;
    Row(j,267+j*61,61,Accounts[i],s.Intention(i),s.Slot(i),i<5?s.sim.people[i].stamps+" / 3":"—");
   }
   var c=s.sim.people[plannerClient];
   if(Tap("<",55,589,96)){plannerClient=(plannerClient+9)%10;info="";}
   if(Tap(">",569,589,96)){plannerClient=(plannerClient+1)%10;info="";}
   Txt(Accounts[plannerClient]+"   •   "+c.goalsMet+" goals met",155,589,410,82,24);
   if(c.meeting==0){
    if(Tap("Hour   "+bookHour+":00",55,694,290))bookHour=bookHour==18?9:bookHour+1;
    if(Tap("Book "+(bookHour>s.Hour?"today":"tomorrow"),359,694,306,true)){info=s.Schedule(plannerClient,bookHour);s.Save();}
   }else{
    if(Tap("Cancel",55,694,290)){info=s.CallClient(plannerClient,true);s.Save();}
    if(Tap("Call   30 min",359,694,306,s.Now>=c.meeting)){info=s.CallClient(plannerClient,false);s.Save();}
   }
   Txt(info==""?"Satisfaction "+c.satisfaction+"   /   Missed calls "+c.missedCalls:info,55,796,610,123,24,"FFDC61");
   if(Button("Stock planner",960))Visit(71);
  }
  if(Button("Back",1070,false))Visit(53);
 }
}
