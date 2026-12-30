using System;
using System.Collections.Generic;
[Serializable] public class TaxReturn{
 public int period,unit,sales,income,property,penalty,paid,due;
 public int Total=>sales+income+property+penalty;
 public int Remaining=>Total-paid;
}
public partial class RunState{
 public int savings,monthlySavings,completedLoans,missedLoans;
 public List<TaxReturn> filings=new();
 public int LoanInterest=>(int)Math.Min(int.MaxValue,((long)rules.loan*sim.rate+99)/100);
 public int LoanScore{
  get{
   var personal=Summary(30,0);var business=Summary(30,-1);
   int capacity=Math.Clamp(personal[0]/20,0,15)+Math.Clamp((business[0]-business[1])/15,-20,10);
   return Math.Clamp(Credit+capacity+Math.Min(10,completedLoans*2)-Math.Min(30,missedLoans*5)-Math.Min(30,(Sum(sim.owed)-debt)/10),0,100);
  }
 }
 public bool CanBorrow=>debt==0&&LoanScore>=20&&protection<day&&missedLine==0;
 public string BankAction(int command,int account=0){
  if(Inside)return "Finish your shift first";
  if(command==0){
   if(sim.funds[0]<25||cash<25)return "Need $25 in personal checking";
   Record(0,"Savings deposit",-25,goods:25);savings+=25;return "Saved $25";
  }
  if(command==1){
   if(savings<25)return "No savings available";
   Record(0,"Savings withdrawal",25,goods:-25);savings-=25;return "Withdrew $25";
  }
  if(command==2){
   monthlySavings=monthlySavings>=100?0:monthlySavings+25;
   return monthlySavings==0?"Monthly transfer off":"Save $"+monthlySavings+" each month after expenses";
  }
  if(command==3)return Apply(9);
  if(account<1||account>=sim.funds.Length||account==1&&!leased||account==2&&!studio||account==3&&!desk||account>=4&&outlets[account-4].closed)return "Choose an active company";
  if(command==4&&sim.funds[0]>=25){Transfer(0,account,25);return "Funded "+AccountName(account);}
  int reserve=account>=4?outlets[account-4].Fixed:account==1?Overhead:account==2?2:Sum(lots)+Sum(sim.transit);
  if(command==5&&sim.funds[account]>=25+sim.owed[account]+reserve){
   Transfer(account,0,25);return "Withdrew $25 from "+AccountName(account);
  }
  return "Keep enough for debt and daily costs";
 }
 void SaveMonthly(){
  if(day%30!=0||monthlySavings<=0)return;
  int free=Math.Min(cash,sim.funds[0])-debt-levy-HomeCost;
  if(free<monthlySavings){sim.alert="Savings skipped to protect payments";return;}
  Record(0,"Monthly savings",-monthlySavings,goods:monthlySavings);savings+=monthlySavings;
 }
 void Assess(int unit,int sales,int income,int property){
  int total=sales+income+property;
  if(total<=0)return;
  var f=filings.Find(x=>x.period==day&&x.unit==unit);
  if(f==null){f=new TaxReturn{unit=unit,period=day,due=unit==0?filingDue:day};filings.Add(f);}
  f.sales+=sales;f.income+=income;f.property+=property;
  if(unit>0)f.paid+=total;
 }
 void MarkFiled(){
  foreach(var f in filings)if(f.unit==0)f.paid=f.Total;
 }
 public int Upcoming{
  get{
   int sum=debt+levy+line+Payable;
   foreach(var o in outlets)if(!o.closed)sum+=sim.owed[o.id];
   return sum;
  }
 }
 public string PaymentWarning(){
  if(late>0||missedLine>0)return "Overdue loan. Review financing before borrowing.";
  if(levy>0&&filingDue<=day+2)return "Tax due D"+filingDue+" • $"+levy;
  if(debt>0&&due<=day+2)return "Loan due D"+due+" • $"+debt;
  if(bills.Count>0&&bills[0].due<=day+2)return "Supplier payment due D"+bills[0].due;
  foreach(var o in outlets)if(!o.closed&&sim.owed[o.id]>0&&o.dueDay<=day+2)return AccountName(o.id)+" owes $"+sim.owed[o.id]+" on D"+o.dueDay;
  return cash<DailyCost?"Low cash for the next day":"Savings stay separate from operating cash.";
 }
}
