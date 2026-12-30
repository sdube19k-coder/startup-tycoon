using System;
[Serializable] public class Stay{
 public int guest,price,arrival,room;
}
public partial class RunState{
 public void RefreshTables(){
  foreach(var o in outlets){
   if(o.closed||o.kind!=1)continue;
   o.used=0;
   for(int i=0;i<3;i++){
    if(o.tableUntil[i]>Now)o.used++;
    else o.tableUntil[i]=o.tableGuest[i]=0;
   }
  }
 }
 public void PrepareBookings(){
  foreach(var o in outlets){
   o.stays??=new();
   o.tableUntil??=new int[3];o.tableGuest??=new int[3];
  }
 }
 public int AvailableRoom(Outlet o){
  for(int n=1;n<=4;n++)if(!o.stays.Exists(x=>x.room==n))return n;
  return 0;
 }
}
public partial class Town {
 void HospitalityPanel(){
  int ix=s.Site(sector);
  if(ix<0||sector!=1&&sector!=10){Visit(67);return;}
  var o=s.outlets[ix];bool cafe=sector==1;
  Sheet(cafe?"Dining room":"Guest register",s.TimeLabel+"   /   Day "+s.day+"   /   "+Money(s.sim.funds[o.id])+" available");
  if(cafe){
   Row(-1,215,60,"Table","Guest","Status","Free in");
   for(int i=0;i<3;i++){
    bool busy=o.tableUntil[i]>s.Now;
    Row(i,277+i*75,74,""+(i+1),busy?RunState.Accounts[o.tableGuest[i]]:"—",busy?"Dining":"Free",busy?(o.tableUntil[i]-s.Now)+" min":"Now");
   }
   Row(-1,546,60,"Portions","Ready","Hygiene","Sold");
   Row(0,608,72,""+o.resource,""+o.work,o.quality+"%",""+o.sold);
  }else{
   Row(-1,215,60,"Room","Guest","Arrival","Rate","Status");
   for(int i=1;i<=4;i++){
    var a=o.stays.Find(x=>x.room==i);
    Row(i-1,277+(i-1)*75,74,""+i,a==null?"—":RunState.Accounts[a.guest],a==null?"—":"D"+a.arrival,a==null?"—":Money(a.price),a==null?"Empty":a.arrival<s.day?"Due":"In use");
   }
   Txt(o.resource+" clean   /   "+Money(o.clients)+" due at checkout",55,609,610,74,25);
  }
  if(Tap(cafe?"Seat guest":"Book room",55,734,295,true))Managed(s.Operate(sector,cafe?2:1));
  if(Tap(cafe?"Sanitize $5":"Check out",363,734,298))Managed(s.Operate(sector,cafe?3:2));
  if(Button("Wait 30 minutes",836,false)){s.Advance(30);Managed(s.TimeLabel);}
  Txt(info==""?(cafe?"Tables turn over after 90 minutes. Food expires at closing.":"Bookings retain the agreed price. Settle stays the next morning."):info,55,928,610,115,23,"FFDC61");
  if(Button("Back",1065,false))Visit(68);
 }
}
