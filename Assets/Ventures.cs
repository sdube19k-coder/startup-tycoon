using System;
public partial class RunState{
 public bool studio,desk,tools;
 public int companyVersion,project=-1,progress,projectFee,delivered,trades,softwareNet,tradeNet,invested,matures,returns;
 public int[] lots=new int[3],basis=new int[3],orders=new int[10],spent=new int[10],lastSeen=new int[10],follow=new int[10];
 public int[] dates=new int[7],revenues=new int[7],profits=new int[7],clients=new int[7];
 public int extraRevenue,extraCost,extraCash,redemption,historyCount,clientDay;
 public string division="";
 public static readonly string[] Accounts={"Asha","Kabir","Riya","Neel","Tara","Bloom Café","Metro Gym","Orbital","Nova Parts","East Mart"};
 public static readonly string[] Brief={"Web page","Booking app","CRM build"}, AssetsList={"Tea","Cotton","Copper"};
 public static readonly int[] Quotes={76,138,208};
 public void InitFirms(){
  if(companyVersion>0)return;
  companyVersion=1;project=-1;
  lots=new int[3];basis=new int[3];orders=new int[10];spent=new int[10];lastSeen=new int[10];follow=new int[10];
  dates=new int[7];revenues=new int[7];profits=new int[7];clients=new int[7];
 }
 public int CustomerCount{get{int c=0;foreach(int n in orders)if(n>0)c++;return c;}}
 public int Rate(int i,int when)=>new[]{25,44,68}[i]+new Random(seed+i*317+when*113).Next(-10,12);
 public int ExitPrice(int i)=>Rate(i,day)-2;
 public int TimeNeeded(int i)=>Math.Max(1,i+1-(tools?1:0));
 public int Offer(int i)=>Quotes[i]+(follow[i+5]>=day?15:0)+Math.Min(20,orders[5+i]*4);
 public int DevCost=>tools?13:18;
 public int VentureProfit=>total+softwareNet+tradeNet;
 public int Effort=>sales+delivered*5+trades*2;
 public int Exposure{get{int n=0;for(int i=0;i<3;i++)n+=lots[i]*ExitPrice(i);return n;}}
 public void Contact(int i,int amount){
  if(lastSeen[i]!=day)clientDay++;
  lastSeen[i]=day;orders[i]++;spent[i]+=amount;
 }
 void LogDay(){
  redemption=0;
  if(invested>0&&day>=matures){redemption=invested+8;cash+=redemption;returns+=8;invested=matures=0;}
  for(int i=6;i>0;i--){dates[i]=dates[i-1];revenues[i]=revenues[i-1];profits[i]=profits[i-1];clients[i]=clients[i-1];}
  dates[0]=day;revenues[0]=gross+extraRevenue;profits[0]=profit+extraRevenue-extraCost;clients[0]=clientDay;
  historyCount=Math.Min(7,historyCount+1);clientDay=0;
 }
 public string Venture(int action,int i=0){
  Init();if(Inside)return "Finish your shift first";
  if(i<0||i>=10)return "Invalid selection";
  switch(action){
   case 0:
    if(studio||cash<80)break;
    cash-=80;studio=true;return "Software studio launched";
   case 1:
    if(desk||cash<50)break;
    cash-=50;desk=true;return "Trading desk opened";
   case 2:
    if(!studio||project>=0||i>2)break;
    project=i;progress=0;projectFee=Offer(i);return "Contract signed";
   case 3:
    if(!studio||project<0||cash<DevCost)break;
    StartLedger();division="Software";extraCost=DevCost;extraCash=-DevCost;
    if(++progress>=TimeNeeded(project)){
     extraRevenue=projectFee;extraCash+=projectFee;Contact(5+project,projectFee);
     follow[project+5]=0;delivered++;project=-1;progress=0;
    }
    softwareNet+=extraCash;cash+=extraCash;return SettleDay(project<0?"App delivered":"Development",0);
   case 4:
    if(!desk||i>2||cash<Rate(i,day))break;
    int buy=Rate(i,day);cash-=buy;basis[i]+=buy;lots[i]++;return AssetsList[i]+" purchased";
   case 5:
    if(!desk||i>2||lots[i]==0)break;
    StartLedger();division="Trading";
    extraCost=basis[i]/lots[i];basis[i]-=extraCost;lots[i]--;
    extraRevenue=ExitPrice(i);extraCash=extraRevenue;cash+=extraCash;tradeNet+=extraRevenue-extraCost;
    Contact(8+i%2,extraRevenue);trades++;return SettleDay(AssetsList[i]+" sold",0);
   case 6:
    if(!desk)break;return SettleDay("Market close",0);
   case 7:
    if(cash<100||invested>0)break;cash-=100;invested=100;matures=day+2;return "$108 paid at close of day "+matures;
   case 8:
    if(!studio||tools||cash<90)break;cash-=90;tools=true;return "Build tools installed";
   case 9:
    if(i>=8||cash<5||follow[i]>=day||(i>=5&&project==i-5))break;
    cash-=5;follow[i]=day+2;return "Follow-up active through day "+follow[i];
  }
  return "Check cash, stock or eligibility";
 }
}
