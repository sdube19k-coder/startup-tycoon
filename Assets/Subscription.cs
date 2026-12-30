using System;
public partial class RunState{
 public int subscribers,planFee=12,release,adSpend,acquired,lost,lastCampaign,uptime,cloudProfit,renewal,subGross,serviceCost;
 public int Hosting=>2+subscribers/8;
 public int Monthly=>subscribers*planFee;
 public string Cloud(int cmd){
  if(!studio||Inside)return "Open a studio first";
  if(cmd==0){
   if(release>0||delivered<1||FreeCapital<120)return "Deliver a project and reserve $120";
   release=1;uptime=90;renewal=day+30;CloudSpend("Product development",120);Advance(240);return "Product live";
  }
  if(release==0)return "Launch first";
  if(cmd==1){planFee=planFee==24?8:planFee+4;return "New monthly rate $"+planFee;}
  if(cmd==2&&lastCampaign!=day&&FreeCapital>=18){
   lastCampaign=day;CloudSpend("Subscription marketing",18);adSpend+=18;
   int n=Math.Clamp((uptime+sim.mood+sim.skill[3]+Roll(981,60)-planFee*4)/15,0,Math.Min(9,Math.Max(0,release*20-subscribers)));
   subscribers+=n;acquired+=n;Advance(90);return n+" new subscribers";
  }
  if(cmd==3&&FreeCapital>=28){
   CloudSpend("Product update",28);uptime=100;release++;Advance(150);return "Updated • +20 capacity";
  }
  if(cmd==4&&FreeCapital>=8){
   CloudSpend("Customer support",8);serviceCost+=8;uptime=Math.Min(100,uptime+24);Advance(60);return "Support cases cleared";
  }
  if(cmd==5){
   lost+=subscribers;subscribers=release=renewal=0;return "Service discontinued";
  }
  return "Check funds or daily campaign limit";
 }
 void CloudSpend(string memo,int cost){Post(2,memo,-cost,cost:cost);cloudProfit-=cost;}
 void CloudNight(){
  if(release==0)return;
  CloudSpend("Cloud hosting",Hosting);
  uptime=Math.Max(0,uptime-2-subscribers/10-(sim.funds[2]<0?3:0));
  if(subscribers>0&&(uptime<45||planFee>16||subscribers>release*16)){
   int churn=Math.Min(subscribers,uptime==0?subscribers:Roll(901,100)<Math.Clamp(55-uptime+planFee,5,98)?1+subscribers/12:0);
   lost+=churn;subscribers-=churn;
  }
  if(day>=renewal){
   int revenue=Monthly;
   if(revenue>0){Post(2,"Monthly subscriptions",revenue,earn:revenue);subGross+=revenue;cloudProfit+=revenue;}
   renewal+=30;
  }
 }
}
