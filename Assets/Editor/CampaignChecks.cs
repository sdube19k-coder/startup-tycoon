using System;
using UnityEngine;
public static class CampaignChecks {
 static void Test(bool ok,string note){if(!ok)throw new Exception("Campaign check "+note);}
 static RunState Store(int seed){
  var s=new RunState{cash=5000,seed=seed};s.Init();s.Apply(5);return s;
 }
 public static void Run(){
  for(int ch=0;ch<RunState.RetailChannels.Length;ch++){
   int total=0;
   for(int sample=0;sample<4;sample++){
   var s=Store(310+ch+sample*97);s.Employ(0);
   for(int i=0;i<5;i++){s.orders[i]=2;s.sim.people[i].satisfaction=90;s.sim.people[i].visits=1;}
   int cash=s.cash;s.StartCampaign(ch,2,5,2);var c=s.Latest;
   Test(c!=null&&c.budget==cash-s.cash&&c.end==s.day+4,"budget "+ch);
   s.StartCampaign(0,0,1,1);Test(s.campaigns.Count==1,"overlap");
   for(int j=0;j<4;j++)s.Rest();
   total+=c.leads;Test(c.reached>=c.leads&&c.reached<=5&&c.Net<0&&s.Balanced(),"funnel "+ch);
   if(c.leads>0)Test(s.history.Exists(h=>h.unit==1&&(c.leadMask&(1<<h.customer))!=0),"contact");
   }
   Test(total>0,"no response "+ch);
  }
  var empty=Store(20);empty.StartCampaign(6,1,2,1);empty.Rest();
  Test(empty.Latest.reached==0&&empty.Latest.ReturnPct==-100,"failed targeting");
  bool matched=false,excluded=false;
  for(int seed=1;seed<100&&(!matched||!excluded);seed++){
   var s=Store(seed);s.Apply(6);s.FillAll();s.StartCampaign(1,1,3,1);
   s.Apply(10);s.Apply(2);int id=s.Shopper(0),sku=s.Wants(0);
   for(int k=0;k<3;k++)s.Competitor(k).closed=true;
   s.tags[sku]=7;var p=s.sim.people[id];p.income=80;p.sensitivity=0;p.interval=1;
   int book=s.Value;s.Checkout();if(s.units!=1)continue;
   var c=s.Latest;Test(s.history.Exists(h=>h.customer==id&&h.amount==7&&h.reason.Contains(RunState.Products[sku])),"receipt");
   if((c.leadMask&(1<<id))==0){excluded=true;Test(c.orders==0&&c.margin==0,"unrelated");}
   else{matched=true;Test(c.newBuyers==1&&c.orders==1&&c.Acquisition==c.budget&&c.Net==7-(book-s.Value)-c.budget&&c.Conversion==100/c.leads,"attribution");}
  }
  Test(matched&&excluded,"sale coverage");
  Debug.Log("Campaign channels and receipt attribution passed");
 }
}
