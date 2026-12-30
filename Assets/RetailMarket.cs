using System;
public partial class RunState{
 public RivalFirm west,north;
 public void OpenMarket(){
  west??=new RivalFirm{name="West Value",region=1,markup=5,quality=1,cash=165,book=150,stock=15};
  north??=new RivalFirm{name="North Select",region=2,markup=10,quality=5,cash=320,book=200,stock=20};
  for(int i=0;i<3;i++){
   var r=Competitor(i);r.Prepare();
   if(r.startingCash==0){
    r.startingCash=i==0?245:i==1?165:320;
    r.strategy=i==0?"Balanced":i==1?"Budget":"Premium";
    r.adBudget=i==0?7:i==1?5:9;
   }
  }
 }
 public RivalFirm Competitor(int i)=>i==0?sim.rival:i==1?west:north;
 public int RivalOrders=>sim.rival.sales+west.sales+north.sales;
 public int RivalAds=>Math.Max(sim.rival.ad,Math.Max(west.ad,north.ad));
 int Offer(RivalFirm r,int sku)=>Math.Max(1,Index(Cost[sku])+r.markup-(r.ad>0?2:0));
 bool Ready(RivalFirm r,int sku)=>!r.closed&&r.staff>0&&r.inventory[sku]>0;
 public int Bid(int sku){
  int v=int.MaxValue;
  for(int i=0;i<3;i++){var r=Competitor(i);if(Ready(r,sku))v=Math.Min(v,Offer(r,sku));}
  return v==int.MaxValue?ListPrice(sku):v;
 }
 public int BestAlternative(int k,out int edge){
  int sku=Wants(k),buyer=Shopper(k),winner=-1,limit=Limit(k),mine=QuoteRetail(k);
  var p=sim.people[buyer];edge=int.MinValue;
  for(int j=0;j<3;j++){
   var r=Competitor(j);int quote=Offer(r,sku);if(!Ready(r,sku)||quote>limit)continue;
   // A customer may be near work, home or the player's shop on this trip.
   int neighbourhood=Roll(604+buyer*13+k,4);
   int distance=neighbourhood==r.region?7:neighbourhood==3?-4:-1;
   // A nearby shop with an equal or better price can win a quick trip.
   if(mine>=quote&&neighbourhood==r.region)distance+=2;
   int score=(mine-quote)*Math.Max(1,p.sensitivity)/3+r.reputation/3+Roll(350+k+j*191,10)+r.ad/3+(r.quality-2)/2+distance+
    Math.Min(3,r.staff-1)+r.relationships[buyer]/8-rep/3-level-p.loyalty/6-(p.satisfaction-50)/25-Math.Min(3,sim.skill[6]/12);
   if(score>edge){winner=j;edge=score;}
  }
  return winner;
 }
 void RivalSale(int k){
  int idx=BestAlternative(k,out _);if(idx<0)return;
  var r=Competitor(idx);int sku=Wants(k),buyer=Shopper(k),price=Offer(r,sku);
  int amount=r.values[sku]/r.inventory[sku];r.inventory[sku]--;r.values[sku]-=amount;
  r.stock--;r.book-=amount;r.cost+=amount;r.cash+=price;r.revenue+=price;r.sales++;
  for(int j=0;j<3;j++){var c=Competitor(j);if(idx!=j&&c.relationships[buyer]==1)c.lostBuyers++;c.relationships[buyer]=Math.Clamp(c.relationships[buyer]+(idx==j?2:-1),0,12);}
 }
 public int CustomerBase(int j){int n=0;foreach(int value in Competitor(j).relationships)if(value>0)n++;return n;}
 public int Share(int j){
  int units=j<0?sim.customerSales:Competitor(j).sales;
  return units*100/Math.Max(1,sim.customerSales+RivalOrders);
 }
 void WinBack(int buyer){
  for(int j=0;j<3;j++){
   var r=Competitor(j);
   if(r.relationships[buyer]==1)r.lostBuyers++;
   if(r.relationships[buyer]>0)r.relationships[buyer]--;
  }
 }
#if UNITY_EDITOR
 public void SimulateRivalsForTest()=>Competition();
#endif
 void Competition(){
  for(int k=served;k<Visitors;k++)if(Roll(798+k,100)<70)RivalSale(k);
  for(int j=0;j<3;j++){
   var r=Competitor(j);if(r.closed)continue;
   int volume=r.sales-r.previous;r.previous=r.sales;
   r.slowDays=volume==0?r.slowDays+1:0;
   r.markup=Math.Clamp(r.markup+(volume==0?-1:volume>=3?1:0),j==2?6:j==1?3:4,j==1?9:14);
   if(volume>=3)r.reputation=Math.Min(10,r.reputation+1);
   if(r.slowDays>1)r.reputation=Math.Max(1,r.reputation-1);
   int overhead=4*r.branches+6*r.staff;

   r.ad=r.cash>overhead+55&&(r.slowDays==2||Roll(608+31*j,4)==0)?r.adBudget:0;
   r.adSpend+=r.ad;
   int expense=Math.Min(r.cash,overhead+r.ad);
   r.cost+=expense;r.cash-=expense;r.unpaid=expense<overhead?r.unpaid+1:0;
   if(r.unpaid>=3||r.cash<Index(6)&&r.stock==0){
    r.closed=true;r.staff=r.ad=0;r.cost+=r.book;r.stock=r.book=0;
    Array.Clear(r.relationships,0,5);Array.Clear(r.inventory,0,5);Array.Clear(r.values,0,5);
    sim.alert=r.name+" closed";continue;
   }
   if(r.cash<55&&r.branches>1){r.branches--;r.staff--;}
   if(volume>=3&&r.cash>430&&r.branches<3){
    r.cash-=180;r.cost+=180;r.branches++;r.staff++;r.hireCount++;sim.alert=r.name+" opened a branch";
   }
   if(volume>1&&r.cash>170&&r.quality<6&&day%7==0){r.cash-=24;r.cost+=24;r.quality++;}
   for(int n=0;n<5;n++){
    int i=(n+j+day)%5,cost=Math.Max(2,Index(Cost[i])+(sim.supply<80?2:0));
    int qty=Math.Max(0,Math.Min(3*r.branches-r.inventory[i],Math.Min(sim.available[i],(r.cash-overhead)/cost)));
    sim.available[i]-=qty;r.restocked+=qty;
    r.cash-=qty*cost;r.stock+=qty;r.book+=qty*cost;r.inventory[i]+=qty;r.values[i]+=qty*cost;
   }
  }
 }
}
