using System;
public partial class RunState {
 public int supplier;
 public int[] grade=new int[3],deal=new int[3],expiresDeal=new int[3],negotiated=new int[3],dealerDay=new int[3];
 public static string[] Dealers={"Local","Co-op","Express"};
 public int Freight=>Math.Max(1,(Working(2)?1:3)+(supplier==2?2:0)-(vehicle?1:0));
 public int TransitTime=>supplier==0?120:supplier==1?420:60;
 public int BidOrder(int i)=>sim.market[i]+3+Roll(i+828,9)+sim.mood/8;
 public int Quality(int i)=>lots[i]==0?0:CargoAt(i)?.grade??0;
 public string Tender(int i,int action){
  if(!desk||Inside||i<0||i>2)return "Open the trading desk";
  if(action==0){supplier=(supplier+1)%3;return Dealers[supplier];}
  if(action==1){
   if(deal[i]>0||dealerDay[i]>=day)return "One offer per day";
   dealerDay[i]=day;deal[i]=BidOrder(i);expiresDeal[i]=day+2;negotiated[i]=0;
   Sign(8+i%2,3,AssetsList[i],deal[i]*2);LogClient(8+i%2,3,"Order x2 "+AssetsList[i],2*deal[i]);Advance(30);return "Deliver two lots in three days";
  }
  if(deal[i]==0)return "Accept a buyer order first";
  if(action==2){
   if(negotiated[i]>0)return "Terms already set";
   negotiated[i]=1;
   int delta=Roll(711+i,100)<Math.Min(90,45+sim.skill[1]*2)?4:-2;
   deal[i]+=delta;sim.skill[1]++;Advance(45);return delta>0?"Buyer raised price":"Price reduced";
  }
  if(lots[i]<2||sim.transit[i]>0)return "Need two settled lots";
  int amount=deal[i]*2+CargoAt(i).grade+CargoAt(i,1).grade,holding=CargoAt(i).storage+CargoAt(i,1).storage;
  int b=ReleaseCargo(i)+ReleaseCargo(i);
  FinishAgreement(8+i%2,AssetsList[i],"Sold",amount);
  Post(3,"Buyer contract",amount,goods:-b,earn:amount,cost:b);Contact(8+i%2,amount,3,"Wholesale x2");
  trades+=2;deal[i]=0;Advance(60);return "Margin $"+(amount-b-holding);
 }
 void ExpireDeals(){
  for(int i=0;i<3;i++)if(deal[i]>0&&day>=expiresDeal[i]){
   FinishAgreement(8+i%2,AssetsList[i],"Expired",0);
   Post(3,"Order default",-12,cost:12);deal[i]=0;LogClient(8+i%2,3,"Missed order",-12);
   sim.alert="Missed wholesale order • $12 penalty";
  }
 }
}
