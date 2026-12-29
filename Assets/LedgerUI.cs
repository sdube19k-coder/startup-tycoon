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
  Sheet("Day "+s.reportDay+"   /   "+s.lastActivity,s.Goal);
  Row(-1,211,52,"Product","Sold","Sales","Cost","Margin");
  for(int i=0;i<5;i++)Row(i,263+49*i,49,Products[i],s.sold[i].ToString(),Money(s.income[i]),Money(s.sold[i]*Cost[i]),Money(s.income[i]-s.sold[i]*Cost[i]));
  Row(-1,511,56,"Total",""+s.units,Money(s.gross),Money(s.cogs),Money(s.gross-s.cogs));
  Row(0,584,58,"Rent","Utilities","Wages","Missed");
  Row(1,642,58,Money(s.fees>0?-4:0),Money(s.fees>0?4+12*s.staffAtClose-s.fees:0),Money(-12*s.staffAtClose),""+s.missed);
  Box(49,715,622,74,s.profit<0?"792F3A":"11584E",14);
  Txt((s.profit<0?"Operating loss    ":"Shop profit    ")+Money(s.profit),52,715,616,72,32);
  Row(-1,806,54,"At open","Job pay","Shop cash","At close");
  Row(0,860,55,Money(s.opening),Money(s.activityPay),Money(s.gross-s.fees),Money(s.closing));
  Txt("Stock purchases are paid before trading. Only sold items count toward cost of sales.",65,924,590,83,22);
  if(Tap("Missions",52,1062,290))Open(13);
  if(Tap("Continue",355,1062,310,true))Open(-1);
 }
 void Goods(int page){
  bool buy=page==21,fill=page==22,price=page==23;
  Sheet(buy?"Supply depot":fill?"Shelf plan":price?"Set prices":"Inventory","Cash "+Money(s.cash)+"    /    Stock value "+Money(s.Value)+"    /    "+s.stock+" units");
  Row(-1,214,67,buy?"Item":fill?"Bay":"Product",buy?"Cost":price?"Cost":"Back",buy?"On hand":price?"Rival":"Shelf",buy?"Buy":price?"Price":fill?"Place":"Value");
  for(int i=0;i<5;i++){
   int y=282+i*92;Row(i,y,92,Products[i],buy||price?Money(Cost[i]):""+s.reserve[i],buy?""+(s.reserve[i]+s.rack[i]):price?Money(s.Bid(i)):s.rack[i]+"/"+s.Slots,page==17?Money(Cost[i]*(s.reserve[i]+s.rack[i])):"");
   Box(49,y+10,8,67,palette[i],4);
   if(page!=17&&Tap(buy?"+1":fill?"Fill":Money(s.tags[i]),520,y+4,144,true,79)){
    if(buy)note=s.Buy(i,1)?Products[i]+" delivered":"Check cash and lease";
    if(fill)note=s.Fill(i)+" units placed";
    if(price){s.match=false;s.tags[i]=s.tags[i]>=Standard[i]+8?Cost[i]-1:s.tags[i]+1;note=Products[i]+"   /   Margin "+Money(s.tags[i]-Cost[i]);}
    s.Save();return;
   }
  }
  Txt(note!=""?note:price?"Tap a price to raise it. After the maximum it resets to a clearance price.":fill?"Only shelf stock can sell. Back stock stays in storage.":buy?"Orders go to storage. A mixed case contains one of each product.":"Back stock is unshelved inventory.",60,750,600,85,23,"FFDA53");
  if(buy){
   if(Button("Mixed case   /   5 for $50",852)){Act(16);return;}
   if(Button("Double case   /   10 for $100",952,false)){Act(6);return;}
  }else if(fill){
   if(Button("Fill all shelves",850,false)){s.FillAll();s.Save();note=s.ShelfCount+" units displayed";return;}
   if(Button("Open doors   /   "+s.ShelfCount+" displayed",951)){Act(2);return;}
  }else if(price){
   if(Button("Match lower offers    "+(s.match?"ON":"OFF"),858,false)){s.Apply(13);note="Prices capped at rival offer when enabled";s.Save();}
  }else if(!s.Inside&&Button("Visit supplier",855)){Go(6);return;}
  if(Button("Back",1060,false)){note="";Open(page==17?10:price?12:-1);}
 }
 void Counter(){
  Sheet("Checkout","Day "+s.day+"    /    "+s.News+"    /    "+s.Forecast+" waiting");
  Row(-1,219,67,"Wants","Budget","Price","Status");
  for(int i=0;i<5;i++){
   int k=s.served+i;if(k>=s.Visitors)break;
   int id=s.Wants(k);Row(i,287+i*67,67,Products[id],Money(s.Limit(k)),Money(s.Ask(id)),s.Reason(k));
  }
  Row(-1,642,62,"Sold","Revenue","Costs","Profit");
  Row(1,704,65,""+s.units,Money(s.gross),Money(s.cogs+s.Costs),Money(s.gross-s.cogs-s.Costs));
  Txt(note==""?"Costs include sold goods and daily overhead.":note,50,775,620,65,23,"FFDA53");
  if(s.Forecast>0){
   if(Button("Serve next   /   "+Products[s.Wants(s.served)],850)){note=s.Checkout();s.Save();Chime(true);return;}
   if(Button("Serve remaining queue",952,false)){while(s.Forecast>0)s.Checkout();note="Queue finished";s.Save();return;}
  }
  if(Button(s.Forecast>0?"Close early   /   lose waiting sales":"Close day",1062,s.Forecast==0)){note="";Act(7);}
 }
 void Shop(){
  Sheet("My shop   /   Level "+(1+s.level),s.News+"    •    "+s.Visitors+" expected customers");
  Row(-1,215,61,"Item","Shelf","Back","Price","Margin");
  for(int i=0;i<5;i++)Row(i,276+55*i,55,Products[i],""+s.rack[i],""+s.reserve[i],Money(s.Ask(i)),Money(s.Ask(i)-Cost[i]));
  Row(-1,569,55,"Cash","Daily costs","Staff","Reputation");
  Row(0,625,56,Money(s.cash),Money(s.Costs),""+s.staff,s.rep+"/12");
  if(Button("Enter shop",700)){Act(10);return;}
  if(Tap("Supplier",74,799,275)){Go(6);return;}
  if(Tap("Prices & staff",361,799,285)){Open(12);return;}
  if(s.level<3&&Button("Upgrade   "+Money(80*(s.level+1)),897,false)){Act(8);return;}
  if(s.staff>0&&Button("Run staff shift",993,false)){Act(15);return;}
  if(Button("Back",1090,false))Open(-1);
 }
}
