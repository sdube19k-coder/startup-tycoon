using UnityEngine;
public partial class Town {
 int commodity;
 void TradePanel(){
  int i=commodity;var m=s.sim;
  Sheet("Wholesale",s.News+"   •   "+s.TimeLabel);
  for(int n=0;n<3;n++)if(Tap(RunState.AssetsList[n],54+205*n,205,198,i==n))commodity=n;
  int max=1;
  for(int j=0;j<7;j++)max=Mathf.Max(max,m.priceHistory[i*7+j]);
  for(int j=0;j<7;j++){
   int v=m.priceHistory[i*7+6-j],h=v*116/max;
   if(v>0){Box(69+j*85,466-h,59,h,"408DEA",4);Txt(Money(v),58+j*85,426-h,81,38,21);}
   Txt(j==6?"Now":"−"+(6-j),58+j*85,467,81,38,20);
  }
  Row(-1,513,54,"Supplier","Freight","Transit","Grade Δ");
  Row(0,568,57,RunState.Dealers[s.supplier],Money(s.Freight),s.TransitTime/60+"h",""+s.Quality(i));
  if(Tap("Switch supplier",55,632,294))Managed(s.Tender(i,0));
  if(Tap("Buy "+Money(s.Rate(i,s.day)+s.Freight),362,632,296))Managed(s.Venture(4,i));
  Txt("2 × "+RunState.AssetsList[i]+" at "+Money(s.deal[i]>0?s.deal[i]:s.BidOrder(i))+" each + grade   /   "+(s.deal[i]>0?"Due D"+s.expiresDeal[i]:"3 days"),55,728,613,70,24);
  if(Tap(s.deal[i]>0?"Negotiate":"Accept order",55,805,294))Managed(s.Tender(i,s.deal[i]>0?2:1));
  if(Tap("Deliver 2 / "+s.lots[i]+" held",362,805,296))Managed(s.Tender(i,3));
  Txt(info==""?"Local grade 0, co-op −2, express +3. Missed deliveries cost $12.":info,55,912,610,118,23,"FFDC61");
  if(Tap("Back",55,1065,294))Visit(42);
  if(Tap("Shipment ledger",362,1065,296,true)){cargoPage=0;Visit(82);}
 }
 int cargoPage;
 void CargoPanel(){
  int i=commodity,n=s.lots[i]+s.sim.transit[i];
  cargoPage=Mathf.Clamp(cargoPage,0,Mathf.Max(0,(n-1)/5));
  Sheet("Shipment ledger",RunState.AssetsList[i]+"   /   Oldest stock sells first");
  Row(-1,209,54,"Spot","7d range","Supply","Net next");
  Row(0,265,64,Money(s.ExitPrice(i)),Money(s.Spread(i)),""+s.sim.available[i],s.lots[i]>0?Money(s.SpotMargin(i)):"—");
  Row(-1,350,54,"Vendor","Cost","Freight","Stored","Grade");
  for(int j=0;j<5;j++){
   int k=cargoPage*5+j;var c=s.CargoAt(i,k);if(c==null)break;
   Row(j,405+j*63,62,c.source<0?"Legacy":RunState.Dealers[c.source],Money(c.cost),Money(c.freight),Money(c.storage),""+c.grade);
  }
  if(n==0)Txt("Buy a shipment in Wholesale to track it here.",60,454,600,125,26);
  if(Tap("Previous",55,738,294))cargoPage=Mathf.Max(0,cargoPage-1);
  if(Tap("Next",362,738,296)&&n>(cargoPage+1)*5)cargoPage++;
  string risk=s.sim.transit[i]>0?"In transit • trading paused":s.lots[i]==0?"No exposure":s.SpotMargin(i)<0?"Loss at current bid":"Check storage before holding";
  Txt(info==""?risk+"\nCost includes freight. Storage costs $1 per lot nightly.":info,55,828,610,131,24,"FFDC61");
  if(Tap("Back",55,1020,294))Visit(61);
  if(Tap("Sell oldest",362,1020,296,true))Managed(s.Venture(5,i));
 }
}
