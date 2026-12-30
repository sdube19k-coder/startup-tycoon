using static RunState;
public partial class Town{
 int leadPick,sourcePick;
 bool retireProduct;
 void DealPanel(){
  int i=leadPick;var p=s.scopes[i];int stage=s.PipelineStage(i);
  Sheet("Project planning",Accounts[i+5]+"    /    "+(stage==0?"Open prospect":stage.ToString()+" • "+ProductsIT[p.type]));
  if(Tap("Next client",55,209,296)){leadPick=(i+1)%3;info="";return;}
  if(Tap("Subscription app",365,209,297)){retireProduct=false;Visit(81);return;}
  Row(-1,307,55,"Blocks","Quote¹","Defects","Advance");
  Row(0,364,64,""+s.TimeNeeded(i),Money(s.Offer(i)),""+p.defects,Money(p.prepaid));
  if(stage==0){
   if(Tap(ProductsIT[p.type],55,452,297)){p.type=(p.type+1)%ProductsIT.Length;s.Save();}
   if(Tap(p.features+" features",365,452,297)){p.features=p.features%6+1;s.Save();}
   if(Tap(Terms[p.billing],55,550,297)){p.billing=(p.billing+1)%4;s.Save();}
   if(Tap(p.solo?"Solo":"Assign developer",365,550,297)){p.solo=!p.solo;s.Save();}
   if(Button("Source   /   "+Channels[sourcePick]+"   "+Money(s.ProspectCost(sourcePick)),651,false))sourcePick=(sourcePick+1)%Channels.Length;
   if(Button("Pitch "+Accounts[i+5],757))Managed(s.Prospect(i,sourcePick));
  }else{
   if(Button("Select project   /   "+Terms[p.billing],449,false)){s.SelectBrief(i);Visit(41);return;}
   if(Tap("Code review $6",55,549,297))Managed(s.ProjectStep(i,0));
   if(Tap("Fix defect $5",365,549,297))Managed(s.ProjectStep(i,1));
   if(Tap("Client demo",55,648,297))Managed(s.ProjectStep(i,2));
   if(Tap("Change +$20",365,648,297))Managed(s.ProjectStep(i,3));
   Txt("Lead via "+Channels[p.source]+"    /    "+p.blocks+" blocks worked",54,766,610,68,23);
  }
  string hint=p.billing switch{1=>"Hourly bills actual three-hour blocks at the quoted block rate.",2=>"A third is paid halfway through the build.",3=>"25% is paid on signing.",_=>"Fixed prices lock on signature."};
  Txt(info==""?"¹ Estimated fee. "+hint+" Late delivery costs $10 per day.":info,55,862,610,165,23,"FFDC61");
  if(Button("Studio",1064,false))Visit(41);
 }
 void ProductPanel(){
  Sheet("Subscription app","Studio   /   "+Money(s.cash)+" cash   /   "+s.delivered+" delivered");
  Row(-1,211,56,"Users","Capacity","Monthly","Health");
  Row(0,269,65,""+s.subscribers,""+s.release*20,Money(s.Monthly),s.uptime+"%");
  Row(-1,347,56,"Acq. cost","Churn¹","Support","Net");
  Row(1,405,65,s.acquired==0?"—":Money(s.adSpend/s.acquired),""+s.lost,Money(s.serviceCost),Money(s.cloudProfit));
  if(s.release==0){
   Txt("Deliver a project to unlock your own product. Attract subscribers, update the app and fund hosting. Poor service loses users.",58,503,603,186,24);
   if(Button("Launch   /   $120",731))Managed(s.Cloud(0));
  }else{
   if(Tap("Rate "+Money(s.planFee),55,499,297))Managed(s.Cloud(1));
   if(Tap("Campaign $18",365,499,297))Managed(s.Cloud(2));
   if(Tap("Update $28",55,597,297))Managed(s.Cloud(3));
   if(Tap("Support $8",365,597,297))Managed(s.Cloud(4));
   if(Button(retireProduct?"Confirm loss of all users":"Stop hosting",704,false)){if(retireProduct)Managed(s.Cloud(5));retireProduct=!retireProduct;}
   Txt("Billing D"+s.renewal+"   /   Hosting "+Money(s.Hosting)+" daily",53,803,618,66,23);
  }
  Txt(info==""?"¹ Lifetime cancellations. Monthly revenue is projected until the billing date.":info,57,876,605,146,23,"FFDC61");
  if(Button("Back",1064,false)){retireProduct=false;Visit(80);}
 }
}
