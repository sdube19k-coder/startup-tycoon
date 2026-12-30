using System;
public partial class RunState{
 public int failures,restructured;
 public bool Distressed(Outlet o)=>!o.closed&&(o.arrears>0||sim.funds[o.id]<0);
 public string Reorganize(int i,bool close){
  if(Inside||i<0||i>=outlets.Count)return "Select a site";
  var o=outlets[i];int u=o.id;
  if(!Distressed(o))return "No overdue balance or deficit";
  int principal=sim.owed[u];
  if(!close){
   if(o.arrears<1||principal==0||day<o.nextReview)return "Requires overdue principal and a new review";
   Record(u,"Restructuring fee",0,owed:5,cost:5);
   o.arrears=0;o.nextReview=day+30;o.dueDay=day+14;restructured++;
   return "Principal and $5 fee due D"+o.dueDay;
  }
  int goods=sim.book[u],plant=sim.plant[u],value=Recovery(o);
  Record(u,"Court liquidation",value,goods:-goods,plant:-plant,cost:goods+plant-value);
  int payment=Math.Min(principal,Math.Max(0,sim.funds[u]));
  if(payment>0)Record(u,"Secured recovery",-payment,owed:-payment);
  int residual=principal-payment;
  if(residual>0){
   Record(u,"Guarantee assumed by owner",0,owed:-residual,capital:residual);
   Record(0,"Personal guarantee",0,owed:residual,capital:-residual);
   debt+=residual;sim.principal+=residual;due=due>day?Math.Min(due,day+14):day+14;
  }
  int balance=sim.funds[u];
  if(balance>0)Transfer(u,0,balance);
  if(balance<0){
   Record(0,"Settle operating deficit",balance,capital:balance);
   Record(u,"Deficit covered",-balance,capital:-balance);
  }
  Array.Clear(o.shelf,0,5);o.closed=true;o.wage=o.manager=o.arrears=o.dueDay=0;o.auto=false;
  if(o.kind==11)foreach(var sub in outlets)if(sub.parent==u)Control(sub,0,"HQ insolvent");
  Control(o,0,"Bankruptcy");defaults++;failures++;protection=Math.Max(protection,day+13);
  return "Closed • lender paid $"+payment+" • owner debt +$"+residual;
 }
}
public partial class Town{
 int liquidationCheck=-1;
 void RecoveryPanel(){
  var o=s.outlets[groupSite];int id=o.id;
  Sheet("Recovery",s.AccountName(id)+"   /   Day "+s.day);
  int available=s.sim.funds[id]+s.Recovery(o),owed=s.sim.owed[id];
  Row(-1,230,64,"Cash","Resale","Debt","Deficit");
  Row(0,295,70,Money(s.sim.funds[id]),Money(s.Recovery(o)),Money(owed),Money(Math.Max(0,owed-available)));
  Txt("Restructure overdue principal for 14 days. A $5 fee joins the balance. Interest continues. One review every 30 days.",61,386,597,150,23);
  if(Button("Request extension",548,false)){liquidationCheck=-1;Managed(s.Reorganize(groupSite,false));}
  Txt("Bankruptcy permanently closes this site and ends jobs. Assets sell at half book. You cover any shortfall. New credit stops for 14 days.",59,650,600,159,23,"FFDC61");
  if(Button(liquidationCheck==id?"Confirm permanent closure":"Review bankruptcy",824,false)){
   if(liquidationCheck==id){Managed(s.Reorganize(groupSite,true));liquidationCheck=-1;}
   else{liquidationCheck=id;info="Confirm to close. Personal exposure "+Money(Math.Max(0,owed-available));}
  }
  Txt(info,48,924,624,111,22,"FFDC61");
  if(Button("Back",1066,false)){liquidationCheck=-1;Visit(73);}
 }
}
