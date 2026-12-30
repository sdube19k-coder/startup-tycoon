using System;
public partial class RunState {
 public string Operation(int action,int i=0){
  Init();var m=sim;
  if(Inside)return "Return to the street first";
  if(i<0||i>=10)return "Invalid choice";
  switch(action){
   case 0:Advance(60);return "One hour passed";
   case 1:Rest();return "New day";
   case 2:
    if(cash<Index(3))break;
    Post(0,"Meal",-Index(3),cost:Index(3));m.hunger=Math.Max(0,m.hunger-50);m.energy=Math.Min(100,m.energy+12);Advance(30);return "Meal finished";
   case 3:
    if(cash<10)break;
    Post(0,"Training",-10,cost:10);m.skill[i]+=2;Advance(90);return "Skill improved";
   case 4:
    if(!leased||protection>=day)break;
    m.autoBuy=!m.autoBuy;return m.autoBuy?"Staff use your order settings":"Manual restock";
   case 5:
    if(!OrderCase(1,true))break;Advance(15);return "Case due in about three hours";
   case 6:
    if(i>2)break;return Employ(i);
   case 7:case 8:case 9:case 10:case 11:{
    var e=Worker(i);if(e==null)return "Recruit first";
    if(action==7){if(cash<15||e.skill>=10)break;Post(i+1,"Training "+e.name,-15,cost:15);e.skill++;Advance(90);return "Training complete";}
    if(action==8){if(cash<8)break;Post(i+1,"Bonus "+e.name,-8,cost:8);e.morale=Math.Min(100,e.morale+18);return "Bonus paid";}
    if(action==9){e.start=e.start==540?720:540;return "Schedule updated";}
    if(action==10){e.leave=true;return "Rest of shift excused";}
    Post(i+1,"Final pay "+e.name,-e.owed,cost:e.owed);m.team.Remove(e);if(i==0)staff=0;return "Employment ended";
   }
   case 12:{
    if(!leased||i>2||m.marketingUntil>=day)return "Check shop or active campaign";
    int n=rules.marketingCost*(i+1);
    if(cash<n)break;
    Post(1,"Campaign",-n,cost:n);m.marketingUntil=day+2;m.marketingSpend=n;m.adType=i;
    m.marketingHits=m.marketingGross=m.adLeads=0;
    for(int k=0;k<5;k++){
     var p=m.people[k];int chance=15+10*i+rep+m.skill[3]-RivalAds+p.satisfaction/5;
     if(Roll(710+k,100)<chance){p.origin=i+1;p.called=day;follow[k]=day+2;m.adLeads++;}
    }
    m.skill[3]++;Advance(60);return m.adLeads+" leads reached";
   }
   case 13:
    if(!leased)break;m.discount=!m.discount;return m.discount?"$2 discount per unit":"Standard pricing";
   case 14:
    if(debt<=0||late==0)return "Only available after default";
    due=day+5;late=0;debt+=8;m.interest+=8;Post(0,"Restructure",0,owed:8,cost:8);return "Five more days • $8 fee";
   case 15:
    if(!leased||!studio||m.skill[5]<2||m.run>0||cash<18)break;
    Post(2,"Internal POS work",-18,cost:18);Transfer(1,2,Math.Min(15,Math.Max(0,m.funds[1])));
    m.run=1;Advance(180);return "POS live • two more shoppers";
   case 16:
    if(!leased||!desk||lots[0]<1||m.transit[0]!=0||Held+2>rules.capacity)break;
    int cost=basis[0]/lots[0];grade[0]-=Quality(0);basis[0]-=cost;lots[0]--;
    Record(3,"Transfer stock",0,goods:-cost,capital:-cost);
    Record(1,"Receive stock",0,goods:cost,capital:cost);
    for(int j=0;j<2;j++)m.lots.Add(new BatchLot{sku=4,price=(cost+j)/2,count=1,expires=day+90});
    reserve[4]+=2;stock+=2;Advance(45);return "Two drink packs stocked";
   case 17:
    if(!leased||stock==0)break;
    var b=m.lots.Find(g=>g.arrival==0);int v=b.count*b.price;
    int q=Math.Min(reserve[b.sku],b.count);reserve[b.sku]-=q;rack[b.sku]-=b.count-q;stock-=b.count;m.lots.Remove(b);
    Post(1,"Liquidate stock",v/2,goods:-v,cost:v-v/2);return "Recovered $"+v/2;
  }
  return "Check funds, capacity or requirements";
 }

}
