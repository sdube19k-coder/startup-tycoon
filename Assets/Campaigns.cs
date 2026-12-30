using System;
using System.Collections.Generic;
[Serializable] public class Campaign {
 public int channel,audience,start,end,budget,reached,leads,buyers,newBuyers,orders,margin,reachMask,leadMask,buyerMask,last;
 public int Net=>margin-budget;
 public int ReturnPct=>budget==0?0:100*Net/budget;
 public int Conversion=>leads==0?0:buyers*100/leads;
 public int Acquisition=>newBuyers==0?0:(budget+newBuyers-1)/newBuyers;
}
public partial class RunState {
 public static readonly string[] RetailChannels={"Flyers","Social media","Street event","Local ad","Digital ads","Search ads","Email","Referrals","Sponsorship","Networking","Sales rep"};
 public static readonly string[] Audiences={"Everyone","Prospects","Returning","Price sensitive","Lapsed"};
 public List<Campaign> campaigns=new();
 public Campaign Latest=>campaigns==null||campaigns.Count==0?null:campaigns[campaigns.Count-1];
 public int CampaignFee(int channel,int days,int spend)=>rules.marketingCost*new[]{1,2,3,1,2,2,1,1,3,2,3}[channel]*days*spend/3;
 public bool MatchesAudience(int id,int group){
  switch(group){
   case 1:return orders[id]==0;
   case 2:return orders[id]>0;
   case 3:return sim.people[id].sensitivity>=3;
   case 4:return orders[id]>0&&day-lastSeen[id]>=7;
   default:return true;
  }
 }
 public string StartCampaign(int channel,int group,int days,int spend){
  if(Inside||!leased||sim.marketingUntil>=day)return "Check shop or active campaign";
  if(channel<0||channel>=RetailChannels.Length||group<0||group>=Audiences.Length||days<1||days>7||spend<1||spend>3)return "Check campaign settings";
  int charge=CampaignFee(channel,days,spend);
  if(charge<=0||cash<charge)return "Need funds for the full campaign";
  var c=new Campaign{channel=channel,audience=group,start=day,end=day+days-1,budget=charge};
  campaigns??=new();campaigns.Add(c);
  Post(1,"Campaign "+RetailChannels[channel],-charge,cost:charge);
  sim.marketingUntil=c.end;sim.marketingSpend=charge;sim.adType=channel;
  sim.marketingHits=sim.marketingGross=sim.adLeads=0;
  ReachCustomers();sim.skill[3]++;Advance(60);return c.leads+" leads reached";
 }
 void ReachCustomers(){
  var c=Latest;if(c==null||c.end<day||c.last>=day)return;
  c.last=day;
  int ch=c.channel,tier=c.budget/Math.Max(1,CampaignFee(ch,c.end-c.start+1,1));
  for(int k=0;k<5;k++){
   int bit=1<<k;var p=sim.people[k];
   if(!MatchesAudience(k,c.audience)||(c.leadMask&bit)!=0)continue;
   if(ch==6&&orders[k]==0||ch==9&&p.visits==0||ch==10&&Worker(0)==null)continue;
   int source=-1;
   if(ch==7){
    for(int j=0;j<5;j++)if(j!=k&&orders[j]>=2&&sim.people[j].satisfaction>=70){source=j;break;}
    if(source<0)continue;
   }
   int reach=new[]{42,60,70,48,62,45,88,90,77,48,60}[ch]+(tier-1)*9;
   var rng=new Random(unchecked(seed*7213+day*19087+k*k*3299+ch*5281));
   if(rng.Next(100)>=reach)continue;
   if((c.reachMask&bit)==0){c.reached++;c.reachMask|=bit;}
   int fit=ch switch{
    0=>p.sensitivity*3,1=>p.visits==0?12:0,2=>day%7<2?20:0,3=>p.interval<=2?12:0,
    4=>p.income/5,5=>rack[p.likes]>0?24:-12,6=>p.loyalty,7=>18,8=>rep/2,
    9=>sim.skill[8],_=>Worker(0).communication*2
   };
   int score=12+fit+rep+sim.skill[3]-RivalAds+p.satisfaction/5+(tier-1)*7+(c.audience==0?0:9);
   if(rng.Next(100)>=Math.Clamp(score,2,94))continue;
   c.leads++;c.leadMask|=bit;p.origin=ch+1;p.called=day;follow[k]=Math.Max(follow[k],c.end);
   LogClient(k,1,source>=0?"Referral "+Accounts[source]:RetailChannels[ch]+" lead");
  }
  sim.adLeads=c.leads;
 }
 void AttributeBasket(int id,int margin,bool primary){
  if(day>sim.marketingUntil)return;
  var c=Latest;int bit=1<<id;
  if(c==null){
   var p=sim.people[id];if(p.called<day-2||p.origin==0)return;
  }else{
   if(c.end<day||(c.leadMask&bit)==0)return;
   c.margin+=margin;
   if(primary){
    c.orders++;
    if((c.buyerMask&bit)==0){c.buyerMask|=bit;c.buyers++;if(orders[id]==0)c.newBuyers++;}
   }
  }
  if(primary)sim.marketingHits++;sim.marketingGross+=margin;
 }
}
