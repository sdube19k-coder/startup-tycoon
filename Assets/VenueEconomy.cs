using System;
public partial class RunState{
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
  metDay[k]=day;hostTrust[k]=Math.Min(100,hostTrust[k]+8);sim.skill[8]++;
  if(hostTrust[k]>=24){
   int id=GuestFor(k,visitsBySite[k]);follow[id]=day+2;
   LogClient(id,0,"Introduction");Advance(15);return "Introduced to "+Accounts[id]+" • warm lead";
  }
  Advance(15);return "Rapport "+hostTrust[k]+" / 100 • introductions at 24";
 }
 public string AtStation(int k,int a,int slot,int selected,int guest){
  if(Inside||k<1||k>15||a<0||a>4)return "Unavailable";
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
