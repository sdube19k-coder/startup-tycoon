using System;
using UnityEngine;
public static class BankChecks {
 static RunState Start(int seed=77){
  var s=new RunState{cash=4000,seed=seed};s.Init();return s;
 }
 static void Test(bool ok,string message){if(!ok)throw new Exception("Bank check "+message);}
 public static void Run(){
  var a=Start();int worth=a.NetWorth;
  a.BankAction(0);Test(a.savings==25&&a.cash==3975&&a.NetWorth==worth&&a.Balanced(),"reserve");
  a.BankAction(1);a.BankAction(1);Test(a.savings==0&&a.cash==4000&&a.Report(1,0).Net==0,"withdrawal");
  a.Apply(5);int funds=a.sim.funds[1];worth=a.NetWorth;
  a.BankAction(4,1);Test(a.sim.funds[1]==funds+25&&a.NetWorth==worth&&a.Report(1,1).sales==0,"capital");
  a.BankAction(5,1);Test(a.sim.funds[1]>=a.Overhead,"protected");
  a.BankAction(4,1);a.BankAction(5,1);Test(a.sim.funds[1]==funds+25&&a.NetWorth==worth,"return capital");
  var config=RunState.rules;int loan=config.loan;
  try{
   config.loan=250;var b=Start();b.sim.rate=7;b.Apply(9);
   Test(b.cash==4250&&b.debt==268&&b.Report(1,0).interest==18&&b.Report(1,0).financing==250&&b.due==8,"configured loan");
   b.Apply(9);Test(b.cash==3982&&b.debt==0&&b.completedLoans==1&&b.Balanced(),"repayment");
  }finally{config.loan=loan;}
  var late=Start();late.Apply(9);int original=late.debt,score=late.LoanScore;
  for(int j=0;j<8;j++)late.Rest();
  Test(late.missedLoans==1&&late.debt==original+5&&late.LoanScore<score&&late.PaymentWarning().Contains("Overdue"),"default");
  late.Operation(14);Test(late.late==0&&late.debt==original+13&&late.due==late.day+5&&late.Balanced(),"restructure");
  var t=Start();t.Personal(2);t.BankAction(2);
  for(int j=0;j<12;j++){for(int k=0;k<=4;k++)t.Apply(k);t.Rest();}
  while(t.day<=30)t.Rest();
  var personal=t.filings.Find(f=>f.unit==0);
  Test(personal!=null&&personal.income>0&&personal.property==config.propertyTax&&personal.Remaining==t.levy&&t.savings==25,"assessment");
  while(t.day<=37)t.Rest();
  Test(personal.penalty>0&&t.delinquent==1&&t.levy==personal.Remaining,"late tax");
  int cash=t.cash,due=t.levy;t.FinanceAction(2);t.FinanceAction(2);
  Test(personal.Remaining==0&&t.cash==cash-due&&t.levy==0&&t.Balanced(),"filing once");
  var studio=Start();studio.Venture(0);studio.scopes[0].billing=3;studio.Venture(2);studio.Venture(3);
  studio.sim.priceOffer=studio.sim.clientBudget;studio.Venture(3);
  Test(studio.Report(1,2).operating==studio.scopes[0].prepaid&&studio.scopes[0].prepaid>0&&studio.Report(1,2).sales==0,"advance classification");
  studio.Venture(11);Test(studio.Report(1,2).operating==0&&studio.Balanced(),"refund classification");
  bool up=false,down=false;
  for(int i=0;i<40;i++){
   var m=Start(i+1);int price=m.sharePrice;m.Security(0);m.Rest();m.Security(1);
   up|=m.sharePrice>price;down|=m.sharePrice<price;
   Test(m.returns==m.sharePrice-price&&m.Balanced(),"market risk");
  }
  Test(up&&down,"both market directions");Debug.Log("Bank, tax, transfer and investment checks passed");
 }
}
