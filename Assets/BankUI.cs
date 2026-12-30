using UnityEngine;
public partial class Town{
 int checkingUnit=1,filingPage;
 void BankingPanel(){
  checkingUnit=Mathf.Clamp(checkingUnit,1,s.sim.funds.Length-1);
  int u=checkingUnit;
  Sheet("City Bank","Day "+s.day+"    /    Loan score "+s.LoanScore+" of 100");
  Row(-1,200,54,"Checking","Savings","Debt¹","Net worth");
  Row(0,256,65,Money(s.sim.funds[0]),Money(s.savings),Money(s.Upcoming),Money(s.MarketWorth));
  if(Tap("Save $25",55,335,295))Managed(s.BankAction(0));
  if(Tap("Withdraw $25",364,335,298))Managed(s.BankAction(1));
  if(Tap("Monthly "+(s.monthlySavings==0?"off":Money(s.monthlySavings)),55,431,295))Managed(s.BankAction(2));
  if(Tap("Tax history",364,431,298)){filingPage=0;Visit(91);}
  Row(-1,540,55,"Company","Balance","Owed");
  Row(0,596,56,s.AccountName(u),Money(s.sim.funds[u]),Money(s.sim.owed[u]));
  if(Tap("Next account",55,666,295))checkingUnit=u+1>=s.sim.funds.Length?1:u+1;
  if(Tap("Fund $25",364,666,298))Managed(s.BankAction(4,u));
  if(Tap("Take out $25",55,760,295))Managed(s.BankAction(5,u));
  if(Tap(s.debt>0?"Repay "+Money(s.debt):"Borrow "+Money(RunState.rules.loan),364,760,298,true))Managed(s.BankAction(3));
  Txt(info!=""?info:s.PaymentWarning(),55,847,610,84,22,"FFDC61");
  Txt("¹ Loans, bills and tax due. "+(s.debt>0?"Personal loan due D"+s.due:"Personal loan costs "+Money(s.LoanInterest)+" over 7 days."),55,936,610,106,21);
  if(Button("Back",1065,false))Visit(66);
 }
 void TaxHistory(){
  Sheet("Tax history","Day "+s.day+"   /   Personal balance "+Money(s.levy));
  int pages=Mathf.Max(1,(s.filings.Count+5)/6);
  Row(-1,205,53,"Day","Account","Sales tax","Income","Other");
  for(int j=0;j<6;j++){
   int n=s.filings.Count-1-j-filingPage*6;if(n<0)break;
   var f=s.filings[n];Row(j,260+67*j,66,""+f.period,s.AccountName(f.unit),Money(f.sales),Money(f.income),Money(f.property+f.penalty));
  }
  if(s.filings.Count==0)Txt("Statements appear at each 30-day close when taxes are assessed.",64,310,590,160,25);
  if(Tap("Newer",55,678,295))filingPage=Mathf.Max(0,filingPage-1);
  if(Tap("Older",364,678,298))filingPage=Mathf.Min(pages-1,filingPage+1);
  if(Button(s.levy==0?"No personal tax due":"File "+Money(s.levy)+"   /   Due D"+s.filingDue,782,s.levy>0))Managed(s.FinanceAction(2));
  Txt(info==""?"Business taxes settle at closing. Other includes property tax and late fees. Personal filings are due within seven days.":info,55,893,610,146,23,"FFDC61");
  if(Button("Back",1065,false))Visit(90);
 }
}
