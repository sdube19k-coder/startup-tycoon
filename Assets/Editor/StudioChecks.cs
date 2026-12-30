using System;
using UnityEngine;
public static class StudioChecks{
 static void Verify(bool ok,string label){if(!ok)throw new Exception("Studio check failed • "+label);}
 static RunState Fresh(int seed){
  var s=new RunState{cash=15000,seed=seed};s.Init();s.Venture(0);return s;
 }
 public static void Run(){
  for(int j=0;j<8;j++){
   var a=Fresh(j+14);
   a.orders[5]=1;a.hostTrust[11]=16;a.delivered=1;
   for(int i=0;i<20&&a.sim.buildStage==0;i++)a.Prospect(0,j);
   Verify(a.sim.buildStage==1&&a.scopes[0].source==j&&a.scopes[0].leads>0&&a.history.Count>=2&&a.Balanced(),"channel "+j);
  }
  for(int type=0;type<10;type++){
   var a=Fresh(500+type);var p=a.scopes[0];p.type=type;p.billing=type%4;p.features=3;
   int estimate=a.Estimate(0);p.features++;Verify(a.Estimate(0)>estimate,"feature estimate");
   a.Venture(2);a.Venture(3);a.sim.priceOffer=a.sim.clientBudget;
   int cash=a.cash;int sales=a.Summary(1,2)[0];a.Venture(3);
   Verify(a.sim.buildStage==4&&a.Summary(1,2)[0]==sales&&a.cash==cash+p.prepaid&&a.sim.owed[2]==p.prepaid,"deferred advance");
   if(p.billing==3)Verify(p.prepaid==a.projectFee/4,"deposit amount");
   a.ProjectStep(0,3);Verify(p.revision==1,"revision");
   a.Venture(3);a.ProjectStep(0,0);Verify(p.review==1,"review");
   while(a.sim.buildStage==4)a.Venture(3);
   if(p.billing==2)Verify(p.prepaid==a.projectFee/3,"milestone");
   for(int k=0;k<20&&a.sim.buildStage==5;k++){
    a.Venture(3);if(p.defects>0)a.ProjectStep(0,1);
   }
   a.ProjectStep(0,2);Verify(p.demonstrated==1,"demo");
   int billed=p.billing==1?p.blocks*(a.projectFee/a.sim.estimate):a.projectFee;
   billed=Math.Max(0,billed-10*Math.Max(0,a.day-a.sim.deadline));
   a.Venture(3);
   Verify(a.sim.buildStage==7&&a.Summary(30,2)[0]==billed&&a.sim.owed[2]==0&&a.libraries[type]==1,"invoice once "+type);
   Verify(a.DueFor(5)>a.day&&a.Receivable(5)==a.activeInvoice&&a.WeightedSales(5)==0&&a.agreements[0].earned==billed,"CRM invoice");
   for(int d=0;d<5&&a.sim.buildStage==7;d++)a.Rest();
   Verify(a.spent[5]==billed&&a.orders[5]==1&&a.DueFor(5)==0&&a.sim.ar[2]==0&&a.Summary(30,2)[0]==billed,"collection once");
   a.Venture(3);Verify(p.nextService>0&&a.Balanced(),"support");
  }
  var cancel=Fresh(121);cancel.scopes[0].billing=3;cancel.Venture(2);cancel.Venture(3);cancel.sim.priceOffer=cancel.sim.clientBudget;
  int wallet=cancel.cash;cancel.Venture(3);cancel.Venture(11);
  Verify(cancel.agreements[0].status=="Cancelled"&&cancel.cash==wallet&&cancel.sim.owed[2]==0&&cancel.Balanced(),"refund");
  var product=Fresh(65);product.Cloud(0);Verify(product.release==0,"launch gate");
  product.delivered=1;product.Cloud(0);product.Cloud(2);
  Verify(product.subscribers>0&&product.subGross==0,"no upfront earnings");
  for(int d=0;d<31;d++){if(product.uptime<80)product.Cloud(4);product.Rest();}
  Verify(product.subGross>0&&product.serviceCost>0&&product.cloudProfit<product.subGross&&product.Balanced(),"monthly service");
  for(int d=0;d<60;d++)product.Rest();
  Verify(product.subscribers==0&&product.lost>0&&product.Balanced(),"neglect churn");
  Debug.Log("Studio verified • 8 lead channels, 10 scopes, 4 billing modes, cancellation and subscription lifecycle");
 }
}
