using System;
public partial class RunState{
 public int sharePrice=48,shares,shareBasis,bondDay,bondFace,bondYield,bondRate,salesTaxPaid;
 public int BondBid=>bondFace==0?0:Math.Max(1,bondFace+bondYield*Math.Clamp(day-bondDay,0,rules.bondDays)/rules.bondDays+(bondRate-sim.rate)*Math.Max(0,bondDay+rules.bondDays-day)/rules.bondDays-2);
 public int MarketWorth=>NetWorth+shares*sharePrice-shareBasis+BondBid-bondFace+sim.fundUnits*sim.fundPrice-sim.marketFund;
 void ClosePosition(string memo,int sale,int basis){
  int margin=sale-basis;
  Record(0,memo,sale,goods:-basis,earn:Math.Max(0,margin),cost:Math.Max(0,-margin));
  returns+=margin;
 }
 public string Security(int action){
  if(Inside)return "Leave work first";
  if(action==0&&sim.funds[0]>=sharePrice&&shares<100){
   shares++;shareBasis+=sharePrice;Record(0,"Harbor shares",-sharePrice,goods:sharePrice);return "Bought one share";
  }
  if(action==1&&shares>0){
   int cost=shareBasis/shares;shareBasis-=cost;shares--;
   ClosePosition("Harbor sale",sharePrice,cost);return "Realized $"+(sharePrice-cost);
  }
  if(action==2&&bondFace==0&&sim.funds[0]>=100){
   bondDay=day;bondRate=sim.rate;bondFace=100;bondYield=rules.bondCoupon;
   Record(0,"City bond",-100,goods:100);return "Matures on day "+(day+rules.bondDays);
  }
  if(action==3&&bondFace>0){
   int bid=BondBid;ClosePosition("Bond sale",bid,bondFace);bondFace=0;return "Sold for $"+bid;
  }
  return "Check personal cash and holdings";
 }
 void CloseMarket(){
  if(bondFace>0&&day>=bondDay+rules.bondDays){
   ClosePosition("Bond maturity",bondFace+bondYield,bondFace);bondFace=0;
  }
  int risk=Math.Clamp(rules.shareSwing,1,30);
  sharePrice=Math.Clamp(sharePrice+Roll(9174,2*risk+1)-risk+sim.mood/9+(6-sim.rate)/3,4,400);
 }
 void RetailTax(int u){
  if(u!=1&&(u<4||outlets[u-4].kind!=0))return;
  int receipts=0;
  for(int i=sim.journal.Count-1;i>=0;i--){
   var e=sim.journal[i];if(e.day<=day-30)break;
   if(e.unit==u&&e.earn>0&&e.memo.StartsWith("Sale ",StringComparison.Ordinal))receipts+=e.earn;
  }
  int rate=Math.Clamp(rules.salesRate,0,40),due=receipts*rate/(100+rate);
  if(due>0){Assess(u,due,0,0);Post(u,"Retail sales tax",-due,cost:due);sim.tax+=due;salesTaxPaid+=due;}
 }
 public string Renew(int index){
  var o=outlets[index];
  if(o.closed||o.kind==11||o.kind==0)return "Industry sites only";
  if(o.permitUntil>day+7)return "Renew during the final week";
  if(sim.funds[o.id]<rules.permitFee)return "Deposit operating cash first";
  Record(o.id,"License renewal",-rules.permitFee,cost:rules.permitFee);
  o.permitUntil=Math.Max(o.permitUntil,day-1)+rules.permitDays;return "Licensed through day "+o.permitUntil;
 }
}
public partial class Town{
 void Markets(){
  Sheet("Securities","Personal "+Money(s.sim.funds[0])+"    /    Market net worth "+Money(s.MarketWorth));
  Row(-1,212,60,"Harbor","Shares","Basis","Open P/L");
  Row(0,273,67,Money(s.sharePrice),""+s.shares,Money(s.shareBasis),Money(s.shares*s.sharePrice-s.shareBasis));
  if(Tap("Buy one",55,358,298))Managed(s.Security(0));
  if(Tap("Sell one",365,358,298))Managed(s.Security(1));
  Row(-1,465,55,"City bond","Term","Coupon","Early bid");
  Row(0,522,67,"$100",RunState.rules.bondDays+" days",Money(s.bondFace>0?s.bondYield:RunState.rules.bondCoupon),s.bondFace>0?Money(s.BondBid):"—");
  if(Button(s.bondFace>0?"Sell early   /   Due D"+(s.bondDay+RunState.rules.bondDays):"Buy bond $100",610))Managed(s.Security(s.bondFace>0?3:2));
  Txt("Share prices move daily. Higher rates lower the early bond bid. Holding to maturity pays face value plus coupon.",55,710,610,140,23);
  Txt("Retail tax paid "+Money(s.salesTaxPaid)+"    /    "+RunState.rules.salesRate+"% included in price",55,853,610,72,22);
  Txt(info,56,931,610,99,22,"FFDC61");
  if(Button("Back",1065,false))Visit(66);
 }
}
