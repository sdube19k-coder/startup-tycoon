using System;
public partial class RunState{
 public int currentVenue,venueSlot=-1,venueItem;
 public int[] hostTrust=new int[16],metDay=new int[16],visitsBySite=new int[16],promises=new int[16];
 public int[] guestLoyalty=new int[10],lastGuestDay=new int[10];
 [NonSerialized]public int visitingCustomer=-1;
 public int GuestFor(int k,int ordinal)=>k is 2 or 4 or 5 or 9 or 11 or 12?8+Roll(k*119+ordinal,2):Roll(k*119+ordinal,5);
 public int StaffStart(int k)=>k switch{1=>7,7=>7,13=>9,10=>7,_=>8};
 public int StaffEnd(int k)=>k switch{1=>21,7=>21,13=>17,10=>22,_=>19};
 public bool Attended(int k)=>Hour>=StaffStart(k)&&Hour<StaffEnd(k);
 public string CheckIn(int k){
  if(!Attended(k))return "Staff hours "+StaffStart(k)+":00–"+StaffEnd(k)+":00";
  if(metDay[k]==day)return "We already met today. See you tomorrow.";
  metDay[k]=day;contactCount[k]++;hostTrust[k]=Math.Min(100,hostTrust[k]+8);sim.skill[8]++;
  if(hostTrust[k]>=24){
   int id=GuestFor(k,visitsBySite[k]);follow[id]=day+2;
   LogClient(id,0,"Introduction");Advance(15);return "Introduced to "+Accounts[id]+" • warm lead";
  }
  Advance(15);return "Rapport "+hostTrust[k]+" / 100 • introductions at 24";
 }
 public int[] lastDeal=new int[16],contactCount=new int[16];
 public bool SupplierTerms=>promises[12]>=day;
 public string NegotiateSupply(){
  if(!Attended(12)||Inside||!leased)return "Requires a shop and an open depot";
  if(lastDeal[12]==day)return "One negotiation per day";
  lastDeal[12]=day;
  int chance=Math.Clamp(35+hostTrust[12]/3+sim.skill[1]*3+(sim.supply-80)/2,10,92);
  bool ok=Roll(34561,100)<chance;
  if(ok)promises[12]=day+2;
  sim.skill[1]++;Advance(30);
  return ok?"Save $1 per delayed unit through D"+promises[12]:"No discount • try after another delivery";
 }
 public string DeskService(int k,int slot){
  if(Inside||!Attended(k))return "Return during staffed hours";
  if(k<=10&&Site(k)<0)return Launch(k);
  if(k==11&&!studio)return Venture(0);
  if(k==12)return NegotiateSupply();
  if(k==13)return FinanceAction(2);
  if(k==14)return Direct(slot,0);
  if(k==15&&HQ<0)return Group(0,0);
  if(k==11)return Operation(Worker(1)==null?6:7,1);
  if(k==7)return Personal(0);
  if(k<=10)return Operate(k,4);
  return Group(4,slot);
 }
 public string AtStation(int k,int a,int slot,int selected,int guest){
  if(Inside||k<1||k>15||a<0||a>4||guest< -1||guest>=10||selected<0||selected>2)return "Unavailable";
  if(a==4)return CheckIn(k);
  if(k<=10){
   if(Site(k)<0)return "Open this company in Business first";
   visitingCustomer=guest;
   try{return Operate(k,a);}finally{visitingCustomer=-1;}
  }
  if(k==11){
   if(!studio)return "Launch a studio first";
   if(a==0){SelectBrief(selected);return Stage;}
   if(a==1)return Venture(10);
   if(a==2)return Venture(3);
   return Venture(8);
  }
  if(k==12){
   if(a==0)return Operation(5);
   if(!desk)return "Open trading to handle commodities";
   if(a==1)return Tender(selected,0);
   return Venture(a==2?4:5,selected);
  }
  if(k==13){
   if(!Attended(k))return "Bank hours 09:00–17:00";
   if(a==0)return Apply(9);
   if(a==1)return Venture(7);
   return FinanceAction(a-2);
  }
  if(k==14)return Direct(slot,new[]{3,2,4,1}[a]);
  if(HQ<0)return "Register your holding company";
  return Group(new[]{2,3,4,1}[a],slot);
 }
}
