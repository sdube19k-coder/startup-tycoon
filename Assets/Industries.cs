using System;
public partial class RunState {
 public static string[] Industries={"Retail","Café","Logistics","Property","Factory","Builder","Fashion","Fitness","Garage","Tech","Hotel","HQ"};
 public static int[] Setup={0,230,320,760,450,390,255,380,340,480,720},Running={0,9,8,6,12,8,7,10,8,14,16,12},QuotesLocal={0,16,38,18,23,180,29,32,55,40,35,0};
 public static string[] Measures={"","Ingredients|Prepared|Tables free|Hygiene","Fuel|Parcels|Distance|Van health","Units|Occupied|Rent days|Condition","Metal|Widgets|Batch size|Machine","Cement|Build %|Days left|Safety","Basics|Seasonal|Trend|Appeal","Members|Visits|Renewals|Equipment","Parts|Repair %|Quote|Tools","Features|Defects|Subscribers|Uptime","Clean|Occupied|Dirty|Rating"};
 public static string[] Actions={"","Buy 4 portions $20|Cook two|Seat a guest|Sanitize $5","Fuel +6 $12|Load route|Deliver route|Service $14","Buy unit $240|List for rent $5|Collect rent|Renovate $18","Source metal $24|Run batch|Sell batch|Maintain $10","Buy cement $22|Bid project|Build 25%|Inspect $8","Buy basics $28|Buy seasonal $40|Sell outfit|Run show $12","Advertise $10|Lead class|Renew member|Repair $15","Buy parts $24|Diagnose|Repair 50%|Return vehicle","Develop $16|Fix bugs $6|Launch update|Scale servers $12","Clean room $4|Take booking|Check out|Improve room $12"};
 public int Site(int kind)=>outlets.FindIndex(o=>o.kind==kind&&!o.closed);
 public string Launch(int kind){
  if(Inside||kind<1||kind>10||Site(kind)>=0)return "Already trading";
  if(FreeCapital<Setup[kind]+150||late>0||protection>=day)return "Need setup plus $150 reserve and current credit";
  return Incorporate(kind%3,false,Setup[kind],kind);
 }
 public int[] MeasuresAt(Outlet o){
  int z=o.kind switch{1=>Math.Max(0,3-o.used),2=>o.contract,3=>Math.Max(0,o.until-day),4=>Math.Min(3,o.resource),5=>Math.Max(0,o.until-day),6=>day/7%2,7=>o.clients,8=>o.contract,9=>o.clients,10=>4-o.resource-Math.Max(o.work,o.stays.Count),_=>0};
  return new[]{o.resource,o.work,z,o.quality};
 }
 int SectorDemand(Outlet o)=>o.kind switch{
  1=>Hour>=12&&Hour<15?12:-4,2=>(100-sim.supply)/3,3=>(sim.population-1000)/20-sim.rate,
  4=>sim.trend*2,5=>sim.employment-90,6=>day%7>=5?10:-3,7=>sim.health/10-5,8=>sim.population/150-6,
  9=>sim.trend+o.clients/3,10=>day%7>=5?14:-6,_=>0};
 public int Chance(Outlet o)=>Math.Clamp(42+SectorDemand(o)+o.quality/4+o.reputation/4+sim.mood/2+(Index(QuotesLocal[o.kind])-o.price)*3,3,96);
 public string Operate(int kind,int cmd)=>ProcessSite(kind,cmd,false);
 string ProcessSite(int kind,int cmd,bool worker){
  int idx=Site(kind);if(idx<0||(!worker&&Inside)||cmd<0||cmd>4)return "Open company first";
  var o=outlets[idx];int u=o.id;
  if(o.permitUntil<day)return "License expired • renew in Accounts";
  if(cmd==4){o.price=o.price>=Index(QuotesLocal[kind])*3/2?Index(QuotesLocal[kind])/2:o.price+1;return "Quote updated";}
  bool Pay(int n,string title){
   if((worker||o.isolated?sim.funds[u]:FreeCapital)<n)return false;Post(u,title,-n,cost:n);return true;
  }
  string End(string msg,int minutes=60){o.quality=Math.Clamp(o.quality,0,100);if(worker){
    o.nextTask=Now+Math.Max(60,minutes-(o.skill-1)*30);o.output++;
   }else Advance(minutes);return msg;}
  int buyerId=-1;
  bool Buyer(){
   o.visits++;int id=!worker&&visitingCustomer>=0?visitingCustomer:GuestFor(kind,o.visits);
   buyerId=id;var p=sim.people[id];int premium=Math.Max(0,o.price-Index(QuotesLocal[kind]));
   return Roll(3000+u*117+o.kind*8191+o.visits*o.visits*107+day*day*37,100)<Math.Clamp(Chance(o)+guestLoyalty[id]+(follow[id]>=day?5:0)-premium*p.sensitivity/2,2,98);
  }
  string Lost(){o.missed++;return End("No conversion • review price and quality",45);}
  void Sale(int amount,string label,int payer=-1){
   Post(u,label,amount,earn:amount);o.sold++;o.reputation=Math.Min(100,o.reputation+1);
   int id=payer>=0?payer:buyerId>=0?buyerId:o.customerKey>0?o.customerKey-1:GuestFor(kind,o.visits);
   if(lastGuestDay[id]!=day){lastGuestDay[id]=day;guestLoyalty[id]=Math.Min(6,guestLoyalty[id]+1);}
   Contact(id,amount,u,label);
  }
  switch(kind){
   case 1:
    if(cmd==0&&o.resource<=8&&Pay(20,"Produce")){o.resource+=4;return End("Use today",30);}
    if(cmd==1&&o.resource>=2&&o.quality>=40){o.resource-=2;o.work+=2;o.quality-=10;return End("Two meals prepared");}
    if(cmd==2&&o.work>0&&o.used<3&&o.quality>=35&&Hour>=9&&Hour<21){if(!Buyer())return Lost();int seat=Array.IndexOf(o.tableUntil,0);o.tableUntil[seat]=Now+90;o.tableGuest[seat]=buyerId;o.work--;o.used++;Sale(o.price,"Meal");return End("Table occupied for this sitting",30);}
    if(cmd==3&&Pay(5,"Hygiene")){o.quality=100;return End("Kitchen sanitized",30);}break;
   case 2:
    if(cmd==0&&o.resource<=12&&Pay(12,"Diesel")){o.resource+=6;return End("Refueled",30);}
    if(cmd==1&&o.work==0){if(!Buyer())return Lost();o.customerKey=buyerId+1;o.contract=2+Roll(301+u+o.visits,5);o.work=1+o.contract/2;o.until=Now+420;o.clients=o.price;return End("Deliver within 7 hours",30);}
    if(cmd==2&&o.work>0&&o.resource>=o.contract&&o.quality>=20){int duration=30*o.contract;o.resource-=o.contract;o.quality-=14;Sale((Now+duration>o.until?o.clients/2:o.clients)+o.work*3,"Route");o.work=o.contract=0;return End("Delivered",duration);}
    if(cmd==3&&Pay(14,"Vehicle service")){o.quality=100;return End("Van ready",120);}break;
   case 3:
    if(cmd==0&&(o.isolated?sim.funds[u]:FreeCapital)>=240&&o.resource<4){Post(u,"Unit purchase",-240,plant:240);o.resource++;return End("Unit available",120);}
    if(cmd==1&&o.work==0&&o.resource>0&&Pay(5,"Listings")){if(!Buyer())return Lost();o.customerKey=buyerId+1;o.work=1+Roll(u+43,o.resource);o.contract=o.price;o.until=day+7;return End("Seven day lease signed");}
    if(cmd==2&&o.work>0&&o.last!=day){o.last=day;o.quality-=3;if(o.quality<25)return End("Repairs required • payment withheld");Sale(o.work*o.contract,"Rental");return End("Collected today",30);}
    if(cmd==3&&Pay(18,"Renovation")){o.quality=100;return End("Restored",180);}break;
   case 4:
    if(cmd==0&&o.resource<=9&&Pay(24,"Metal")){o.resource+=3;return End("Metal received");}
    if(cmd==1&&o.resource>0&&o.quality>=20&&Pay(4,"Power")){int qty=Math.Min(o.resource,3);o.resource-=qty;o.work+=qty-(o.quality<45?1:0);o.quality-=16;return End("Production finished",150);}
    if(cmd==2&&o.work>0){if(!Buyer())return Lost();int n=Math.Min(o.work,1+Roll(u+o.visits,4));Sale(n*o.price,"Widgets");o.work-=n;return End("Shipped "+n);}
    if(cmd==3&&Pay(10,"Servicing")){o.quality=100;return End("Line ready",90);}break;
   case 5:
    if(cmd==0&&o.resource<8&&Pay(22,"Materials")){o.resource+=2;return End("Two stages supplied");}
    if(cmd==1&&o.contract==0){if(!Buyer())return Lost();o.customerKey=buyerId+1;o.until=day+2;o.contract=o.price;return End("Build by day "+o.until);}
    if(cmd==2&&o.resource>0&&o.contract>0&&o.quality>=25){o.work+=25;o.resource--;o.quality-=15;
     if(o.work==100){Sale(Math.Max(1,o.contract-Math.Max(0,day-o.until)*25),"Handover");o.contract=o.work=0;}
     return End("Construction logged",180);}
    if(cmd==3&&Pay(8,"Safety")){o.quality=100;return End("Inspection passed");}break;
   case 6:
    if(cmd==0&&o.resource<12&&Pay(28,"Basics")){o.resource+=3;return End("Three staples");}
    if(cmd==1&&o.work<12&&Pay(40,"Seasonal")){o.work+=3;return End("Season stock");}
    if(cmd==2){bool trend=day/7%2==1;if(trend?o.work==0:o.resource==0)break;if(!Buyer())return Lost();if(trend)o.work--;else o.resource--;Sale(o.price+(trend?8:0),"Outfit");o.quality-=4;return End("Outfit sold");}
    if(cmd==3&&Pay(12,"Fashion show")){o.quality=100;return End("Appeal restored",120);}break;
   case 7:
    if(cmd==0&&o.resource<12&&Pay(10,"Gym lead")){if(!Buyer())return Lost();o.resource++;Sale(o.price,"Membership");return End("Member joined");}
    if(cmd==1&&o.resource>0&&o.quality>15&&o.last!=day){o.last=day;o.work+=o.resource;o.quality-=9;o.clients=Math.Min(o.resource,o.clients+1);return End("Class attended",90);}
    if(cmd==2&&o.clients>0){o.clients--;if(!Buyer()){o.resource--;return Lost();}Sale(o.price/2,"Class package");return End("Renewed");}
    if(cmd==3&&Pay(15,"Gym repair")){o.quality=100;return End("Equipment ready");}break;
   case 8:
    if(cmd==0&&o.resource<8&&Pay(24,"Spare parts")){o.resource+=2;return End("Parts delivered");}
    if(cmd==1&&o.contract==0){if(!Buyer())return Lost();o.customerKey=buyerId+1;o.contract=o.price+Roll(92+u,14);return End("Repair authorized");}
    if(cmd==2&&o.resource>0&&o.contract>0&&o.work<100&&Pay(3,"Tool wear")){o.resource--;o.work+=50;o.quality-=5;return End("Repair logged",90);}
    if(cmd==3&&o.work==100){Sale(o.contract,"Repair");o.contract=o.work=0;o.quality+=10;return End("Vehicle returned",30);}break;
   case 9:
    if(cmd==0&&Pay(16,"Engineering")){o.resource++;o.work+=1+Roll(o.resource+u,3);return End("Feature added",150);}
    if(cmd==1&&o.work>0&&Pay(6,"Debugging")){o.work=Math.Max(0,o.work-2-sim.skill[5]/6);return End("Defects fixed",90);}
    if(cmd==2&&o.resource>0){if(o.work>0||!Buyer()){o.quality-=7;return Lost();}o.resource--;o.clients++;Sale(o.price,"License");o.quality-=5;return End("Release shipped");}
    if(cmd==3&&Pay(12,"Hosting")){o.quality=100;return End("Capacity expanded");}break;
   case 10:
    if(cmd==0&&o.resource+Math.Max(o.work,o.stays.Count)<4&&Pay(4,"Room service")){o.resource++;return End("Room ready",30);}
    if(cmd==1&&o.resource>0&&Hour>=12&&AvailableRoom(o)>0){if(!Buyer())return Lost();o.stays.Add(new Stay{guest=buyerId,price=o.price,arrival=day,room=AvailableRoom(o)});LogClient(buyerId,u,"Booked room",o.price);o.resource--;o.work++;o.contract+=o.price;return End("Checkout tomorrow",30);}
    if(cmd==2&&o.clients>0){foreach(var a in o.stays)if(a.arrival<day){Sale(a.price,"Room "+a.room,a.guest);o.clients-=a.price;}
     o.stays.RemoveAll(a=>a.arrival<day);
     if(o.clients>0)Sale(o.clients,"Legacy stay");o.clients=0;return End("Guests departed",30);}
    if(cmd==3&&Pay(12,"Room upgrade")){o.quality=100;return End("Rating improved",90);}break;
  }
  return "Check resources, opening hours and previous steps";
 }
 void CloseIndustry(Outlet o){
  Post(o.id,"Daily operations",-Running[o.kind],cost:Running[o.kind]);
  if(o.wage>0)Post(o.id,"Wages "+TeamNames[o.kind],-o.wage,cost:o.wage);
  switch(o.kind){
   case 1:Array.Clear(o.tableUntil,0,3);Array.Clear(o.tableGuest,0,3);o.resource=o.work=o.used=0;o.quality=Math.Max(0,o.quality-5);break;
   case 3:if(day>=o.until)o.work=0;break;
   case 6:if(day%14==0)o.work=0;break;
   case 7:if(o.last<day-1){o.resource=Math.Max(0,o.resource-1);o.clients=Math.Min(o.clients,o.resource);}break;
   case 9:if(o.quality<40)o.clients=Math.Max(0,o.clients-1);break;
   case 10:o.clients+=o.contract;o.contract=o.work=0;o.quality=Math.Max(0,o.quality-4);break;
  }
 }
}
