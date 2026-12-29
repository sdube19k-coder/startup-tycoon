using System;
public partial class RunState {
 public int price=18,staff,rep,profit,units,gross,fees,total,mode,deliveries,bonus,reportDay,late;
 public bool recovered,route,intro,quiet,large,reduce,eco,spanish,vibrate=true,week,won,match;
 public long lastUtc;
 public bool Own=>phase==5||phase==6;
 public bool Home=>phase==7;
 public int seed=Guid.NewGuid().GetHashCode() & 65535;
 public int Event=>new Random(seed+day).Next(4);
 public string News=>Event==0?"Market fair +2":Event==1?"Tour group +1":Event==2?"Quiet street":"Lunchtime rush +3";
 public int Rival=>day%3==0?15:day%2==0?19:21;
 public static readonly string[] Products={"Bread","Milk","Apples","Cereal","Coffee"};
 public static readonly int[] Cost={6,8,10,12,14}, Standard={11,14,18,21,26};
 public int[] reserve=new int[5],rack=new int[5],tags={11,14,18,21,26},sold=new int[5],income=new int[5];
 public int catalog,served,missed,cogs,opening,activityPay,activity,activityPenalty,closing,openedDay,jobCount,jobErrors;
 public string lastActivity="";
 public int Capacity=>5+level+staff*3;
 public int Slots=>4+level;
 public int Costs=>6+staff*12+(mode==2?4:0);
 public int Visitors=>Math.Min(Capacity,5+Event+rep/3+(day%7==0?3:0)+(mode==1?2:mode==2?-1:0));
 public int Forecast=>Math.Max(0,Visitors-served);
 public int Value{get{int v=0;for(int i=0;i<5;i++)v+=(reserve[i]+rack[i])*Cost[i];return v;}}
 public int ShelfCount=>rack[0]+rack[1]+rack[2]+rack[3]+rack[4];
 public int Bid(int i)=>Standard[i]+Rival-18;
 public int Ask(int i)=>match?Math.Min(tags[i],Bid(i)):tags[i];
 public int Wants(int k)=>((seed%5+day%5+k*3)%5);
 public int Limit(int k)=>(follow[Wants(k)]>=day?4:0)+Bid(Wants(k))+3+((seed%7+k*7+day*3)%4)+rep/4;
 public string Goal=>week?(won?"Week won • grow the shop":recovered?"Recovered • grow the shop":"Recover • 10 points and $40 profit"):"Week 1   /   10 points and $40 business profit";
 public int staffAtClose;
 public void Init(){
  InitFirms();
  if(catalog!=0)return;
  reserve=new int[5];rack=new int[5];tags=(int[])Standard.Clone();sold=new int[5];income=new int[5];
  for(int i=0;i<stock;i++)reserve[i%5]++;
  catalog=1;reportDay=0;if(phase==6){FillAll();StartLedger();}
 }
 public bool Buy(int i,int count){
  Init();if(!leased||Inside||count<1||count>10||stock+count>10000||cash<count*Cost[i])return false;
  cash-=count*Cost[i];reserve[i]+=count;stock+=count;return true;
 }
 public int Fill(int i){
  int count=Math.Min(reserve[i],Slots-rack[i]);rack[i]+=count;reserve[i]-=count;return count;
 }
 public void FillAll(){for(int i=0;i<5;i++)Fill(i);}
 void StartLedger(){
  if(openedDay==day)return;
  openedDay=day;extraRevenue=extraCost=extraCash=redemption=0;division="";opening=cash;served=missed=units=gross=cogs=0;
  Array.Clear(sold,0,5);Array.Clear(income,0,5);reportDay=0;
 }
 public string Reason(int k){
  int i=Wants(k);return rack[i]==0?"Empty":Ask(i)>Limit(k)?"Too high":"Ready";
 }
 public string Checkout(){
  if(phase!=6||Forecast<=0)return "Queue finished";
  int k=served++,i=Wants(k);string reason=Reason(k);
  if(reason!="Ready"){missed++;return Products[i]+"  /  "+reason;}
  int amount=Ask(i);Contact(i,amount);rack[i]--;stock--;sold[i]++;sales++;units++;
  income[i]+=amount;gross+=amount;cash+=amount;cogs+=Cost[i];
  return Products[i]+"  +$"+amount;
 }
 void CloseDay(){
  day++;if(debt>0&&day>due&&late<3){late++;debt+=5;}
  if(day>7&&!week){week=true;won=Effort>=10&&VentureProfit>=40;}
  if(week&&!won&&Effort>=10&&VentureProfit>=40)recovered=true;
 }
 string SettleDay(string title,int pay){
  StartLedger();lastActivity=title;activityPay=pay;
  reportDay=day;staffAtClose=leased?staff:0;fees=leased?Costs:0;
  profit=gross-cogs-fees;total+=profit;cash+=pay-fees;LogDay();closing=cash;
  if(leased)rep=Math.Max(0,Math.Min(12,rep+(units>=5?1:0)-(missed>=2?1:0)));
  if(Own){phase=0;x=698;y=670;}
  CloseDay();return title;
 }
 public string Offline(long now){
  Init();long hours=lastUtc<=0?0:Math.Min(8,Math.Max(0,(now-lastUtc)/TimeSpan.TicksPerHour));
  lastUtc=Math.Max(now,lastUtc);
  if(!leased||staff==0||Inside||hours==0)return "";
  FillAll();phase=6;StartLedger();
  for(int i=0;i<hours&&Forecast>0;i++)Checkout();
  return SettleDay("Staff • "+hours+"h offline",0);
 }
 public string Apply(int a){
  Init();
  if(a==20&&!Inside){phase=7;x=350;y=690;return "Home";}
  if(Home&&a==21){phase=0;x=512;y=675;intro=true;return "Welcome to Market Street";}
  if(Home)return "";
  if(Own&&a==22){if(served>0){missed+=Forecast;return SettleDay("Closed early",0);}phase=0;x=698;y=670;return "Left shop";}
  if(phase==5&&a==2){phase=6;StartLedger();return "Shop open";}
  if(phase==6&&a==7){missed+=Forecast;return SettleDay("Retail sales",0);}
  if(Inside&&(Own||a!=phase))return "";
  if(a==4&&phase==4){phase=0;shifts++;x=340;y=570;return SettleDay("SuperMart shift",50);}
  if(a>=0&&a<=5)return Legacy(a);
  if(a==6||a==16){
   int count=a==6?2:1;if(!leased||cash<50*count||stock+5*count>10000)return "Check lease and cash";
   for(int i=0;i<5;i++)Buy(i,count);return "Mixed order delivered";
  }
  if(a==8||a==9){
   if(a==9&&debt>0){if(cash<debt)return "Need $"+debt;cash-=debt;debt=due=late=0;return "Loan closed";}
   return Legacy(a);
  }
  if(a==10&&leased){phase=5;x=360;y=905;return "Arrange your display";}
  if(a==11&&leased&&staff==0&&cash>=35){cash-=35;staff=1;return "Assistant hired";}
  if(a==13){match=!match;return "Offer updated";}
  if(a==14&&route){route=false;deliveries++;return SettleDay("Courier run",40+Math.Min(15,deliveries*5));}
  if(a==15&&staff>0&&leased){phase=6;FillAll();StartLedger();while(Forecast>0)Checkout();return SettleDay("Staff shift",0);}
  if(a==17&&staff==1){staff=0;return "Returned to manual service";}
  if(a>=30&&a<=32&&activity==a&&jobCount==3){
   int pay=new[]{60,65,75}[a-30]-Math.Min(30,jobErrors*5);
   activity=jobCount=jobErrors=0;return SettleDay(new[]{"Barista","Bank audit","Property agent"}[a-30],pay);
  }
  return "Check funds and stock";
 }
}


