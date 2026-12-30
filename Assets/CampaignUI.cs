using UnityEngine;
public partial class Town {
 int adChannel,adGroup,adDays=3,adTier=1,adPage;
 void CampaignPanel(){
  var m=s.sim;bool active=m.marketingUntil>=s.day;
  Sheet("Retail campaigns",active?"Campaign runs through day "+m.marketingUntil:"Shop budget   /   "+Money(s.cash));
  if(s.Latest!=null){
   adPage=Mathf.Clamp(adPage,0,s.campaigns.Count-1);
   var c=s.campaigns[s.campaigns.Count-1-adPage];
   if(Tap("‹",55,204,84))adPage=Mathf.Min(s.campaigns.Count-1,adPage+1);
   Txt(RunState.RetailChannels[c.channel]+"   /   D"+c.start+" – "+c.end,142,204,436,78,25);
   if(Tap("›",580,204,84))adPage=Mathf.Max(0,adPage-1);
   Row(-1,296,52,"Reached","Leads","Buyers","Converted");
   Row(0,350,60,""+c.reached,""+c.leads,""+c.buyers,c.Conversion+"%");
   Row(-1,415,52,"Spend","New","Cost/new","Net","Return");
   Row(0,469,60,Money(c.budget),""+c.newBuyers,c.newBuyers==0?"—":Money(c.Acquisition),Money(c.Net),c.ReturnPct+"%");
  }else Txt("Reach local customers. Only completed sales count toward campaign returns.",55,242,610,180,28);
  if(!active){
   if(Tap(RunState.RetailChannels[adChannel],55,565,295))adChannel=(adChannel+1)%RunState.RetailChannels.Length;
   if(Tap(RunState.Audiences[adGroup],363,565,299))adGroup=(adGroup+1)%RunState.Audiences.Length;
   if(Tap(adDays==1?"1 day":adDays+" days",55,660,295))adDays=adDays==7?1:adDays+1;
   if(Tap("Budget ×"+adTier,363,660,299))adTier=adTier%3+1;
   if(Button("Launch   "+Money(s.CampaignFee(adChannel,adDays,adTier)),757)){adPage=0;Managed(s.StartCampaign(adChannel,adGroup,adDays,adTier));}
   string hint=adChannel switch{6=>"Email requires past orders.",7=>"Referrals need a happy repeat buyer.",9=>"Networking targets past visitors.",10=>"A retail employee must be hired.",_=>"Tap channel and audience to cycle options."};
   Txt(info==""?hint:info,55,866,610,115,24,"FFDC61");
  }else{
   var c=s.Latest;
   if(c!=null){
    Row(-1,570,53,"Audience","Orders","Margin");
    Row(0,625,60,RunState.Audiences[c.audience],""+c.orders,Money(c.margin));
    Txt("Current campaign leads",55,710,610,55,25);
    string names="";for(int i=0;i<5;i++)if((c.leadMask&(1<<i))!=0)names+=RunState.Accounts[i]+"   ";
    Txt(names==""?"No responses yet":names,55,776,610,100,24,"FFDC61");
   }
   if(Button("Customer records",925,false))Visit(44);
  }
  if(Button("Back",1065,false))Visit(53);
 }
}
