using UnityEngine;
using static RunState;
public partial class Town{
 string note="";
 string[] palette={"EFAD4F","71C8FA","F0695D","BC89F8","BF865B"};
 static string Money(int v)=>v<0?"−$"+(-v):"$"+v;
 void Sheet(string title,string sub){
  Card(25,54,670,1174);Txt(title,42,78,636,64,40,"FFDA53");
  Txt(sub,44,144,632,59,24,"E1EDFF");
 }
 void Row(int row,int y,int h,params string[] cells){
  Box(49,y,622,h-3,row<0?"0B1C36":row%2==0?"29476D":"243C60",8);
  float w=622f/cells.Length;
  for(int i=0;i<cells.Length;i++){
   string value=cells[i];string c=row<0?"FDD56D":value.StartsWith("−")||value=="Empty"||value=="Too high"?"FF9183":value=="Ready"?"6CEEC1":"FFFFFF";
   Txt(value,50+w*i,y,w-2,h-4,cells.Length>4?21:23,c);
  }
 }
 bool Tap(string label,int x,int y,int w,bool accent=false,int h=83){
  Card(x,y,w,h,accent);Txt(label,x+3,y,w-6,h-3,24,accent?"122440":"FFFFFF");
  return GUI.Button(new Rect(x,y,w,h),"",GUIStyle.none);
 }
 void Receipt(){
  int span=s.sim.minute==rules.dayStart&&s.day>1?2:1;
  int d=span==2?s.day-1:s.day;
  Sheet("Day "+d+"   /   Ledger",report==""?s.Calendar:report);
  Row(-1,210,60,"Account","Earned","Costs","Net");
  for(int i=0;i<4;i++){
   var a=s.Summary(span,i);if(span==2){var today=s.Summary(1,i);a[0]-=today[0];a[1]-=today[1];}
   if(i==1)foreach(var o in s.outlets){var branch=s.Summary(span,o.id);var now=s.Summary(1,o.id);for(int j=0;j<2;j++)a[j]+=branch[j]-(span==2?now[j]:0);}
   Row(i,271+75*i,75,i==1?"Sites + retail":firms[i],Money(a[0]),Money(a[1]),Money(a[0]-a[1]));
  }
  Row(-1,604,60,"Wallet","Stock","Loan","Worth");
  Row(0,666,71,Money(s.cash),Money(s.Value),Money(s.debt),Money(s.NetWorth));
  Txt("Net includes posted costs. Rent, wages and storage post at 22:00. Current daily overhead "+Money(s.DailyCost)+".",66,770,588,156,25);
  if(Tap("Journal",52,1062,290))Visit(57);
  if(Tap("Continue",355,1062,310,true))Open(-1);
 }
 void Goods(int page){
  bool buy=page==21,fill=page==22,price=page==23;
  Sheet(buy?"Supply depot":fill?"Shelf plan":price?"Set prices":"Inventory","Cash "+Money(s.cash)+"    /    Stock value "+Money(s.Value)+"    /    "+s.stock+" units");
  Row(-1,214,67,buy?"Item":fill?"Bay":"Product",buy?"Cost":price?"Cost":"Back",buy?"On hand":price?"Rival":"Shelf",buy?"Buy":price?"Price":fill?"Place":"Value");
  for(int i=0;i<5;i++){
   int y=282+i*92;Row(i,y,92,Products[i],buy||price?Money(s.UnitCost(i)):""+s.reserve[i],buy?""+(s.reserve[i]+s.rack[i]):price?Money(s.Bid(i)):s.rack[i]+"/"+s.Slots,page==17?Money(s.StockValue(i)):"");
   Box(49,y+10,8,67,palette[i],4);
   if(page!=17&&Tap(buy?"+1":fill?"Fill":Money(s.Ask(i)),520,y+4,144,true,79)){
    if(buy)note=s.Buy(i,1)?Products[i]+" delivered":"Check cash and lease";
    if(fill)note=s.Fill(i)+" units placed";
    if(price){
     if(s.indexedPrices)for(int j=0;j<5;j++)s.tags[j]=s.ListPrice(j);
     s.indexedPrices=s.match=false;s.tags[i]=s.tags[i]>=s.Index(Standard[i])+8?s.Index(Cost[i])-1:s.tags[i]+1;note=Products[i]+"   /   Margin "+Money(s.Ask(i)-s.UnitCost(i));}
    s.Save();return;
   }
  }
  Txt(note!=""?note:price?"Tap a price to raise it. After the maximum it resets to a clearance price.":fill?"Only shelf stock can sell. Back stock stays in storage.":buy?"Orders go to storage. A mixed case contains one of each product.":"Back stock is unshelved inventory.",60,750,600,85,23,"FFDA53");
  if(buy){
   if(Button("Mixed case   /   5 for "+Money(s.CasePrice(1)),852)){Act(16);return;}
   if(Button("Double case   /   10 for "+Money(s.CasePrice(2)),952,false)){Act(6);return;}
  }else if(fill){
   if(Button("Fill all shelves",850,false)){s.FillAll();s.Save();note=s.ShelfCount+" units displayed";return;}
   if(Button("Open doors   /   "+s.ShelfCount+" displayed",951)){Act(2);return;}
  }else if(price){
   if(Button("Adjust with inflation    "+(s.indexedPrices?"ON":"OFF"),956,false)){
    if(s.indexedPrices)for(int j=0;j<5;j++)s.tags[j]=s.ListPrice(j);
    s.indexedPrices=!s.indexedPrices;note=s.indexedPrices?"Standard prices follow the market index":"Current prices frozen";s.Save();
   }
   if(Button("Match lower offers    "+(s.match?"ON":"OFF"),858,false)){s.Apply(13);note="Prices capped at rival offer when enabled";s.Save();}
  }else if(!s.Inside&&Button("Visit supplier",855)){Go(6);return;}
  if(Button("Back",1060,false)){note="";Open(page==17?10:price?12:-1);}
 }
 void Counter(){
  Sheet("Checkout","Day "+s.day+"    /    "+s.News+"    /    "+s.Forecast+" waiting");
  Row(-1,219,67,"Wants","Budget","Price","Status");
  for(int i=0;i<5;i++){
   int k=s.served+i;if(k>=s.Visitors)break;
   int id=s.Wants(k);Row(i,287+i*67,67,Products[id],Money(s.Limit(k)),Money(s.QuoteRetail(k)),s.Reason(k));
  }
  Row(-1,642,62,"Sold","Revenue","Costs","Profit");
  Row(1,704,65,""+s.units,Money(s.gross),Money(s.cogs+s.Costs),Money(s.gross-s.cogs-s.Costs));
  Txt(note==""?"Projected result after daily overhead.":note,50,775,620,65,23,"FFDA53");
  if(s.Forecast>0){
   int k=s.served,extra=s.AddOn(k);
   string offer=Products[s.Wants(k)]+(extra>=0?" + "+Products[extra]:"")+"   "+Money(s.QuoteRetail(k)+(extra>=0?s.Ask(extra)-2:0));
   if(Button("Serve   /   "+offer,850)){note=s.Checkout();s.Save();Chime(true);return;}
   if(Button("Serve remaining queue",952,false)){while(s.Forecast>0)s.Checkout();note="Queue finished";s.Save();return;}
  }
  if(Button(s.Forecast>0?"Close early   /   lose waiting sales":"Close shop",1062,s.Forecast==0)){note="";Act(7);}
 }
 void Shop(){
  Sheet("My shop   /   Level "+(1+s.level),s.News+"    •    "+s.Visitors+" expected customers");
  Row(-1,215,61,"Item","Shelf","Back","Price","Margin");
  for(int i=0;i<5;i++)Row(i,276+55*i,55,Products[i],""+s.rack[i],""+s.reserve[i],Money(s.Ask(i)),Money(s.Ask(i)-s.UnitCost(i)));
  Row(-1,569,55,"Cash","Daily costs","Staff","Reputation");
  Row(0,625,56,Money(s.cash),Money(s.Costs),""+s.staff,s.rep+"/12");
  if(Button("Enter shop",700)){Act(10);return;}
  if(Tap("Supplier",74,799,275)){Go(6);return;}
  if(Tap("Prices & staff",361,799,285)){Open(12);return;}
  if(s.level<3&&Button("Upgrade   "+Money(80*(s.level+1)),897,false)){Act(8);return;}
  if(s.staff>0&&Button("Delegate 3 hours",993,false)){Act(15);return;}
  if(Button("Back",1090,false))Open(-1);
 }
}
