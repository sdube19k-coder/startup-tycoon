using System;
public partial class RunState{
 public sealed class Statement{
  public int sales,prior,spend,operating,investing,financing,goods,pay,tax,interest,capital,inventory,receivable,liabilities,cash,plant;
  public int investment,staffBenefits;
  public int BreakEven=>Gross<=0?-1:(int)Math.Ceiling((double)Math.Max(0,spend-goods-tax-interest)*sales/Gross);
  public int Net=>sales-spend;
  public int Gross=>sales-goods;
  public int OperatingProfit=>Net+tax+interest;
  public int CashChange=>operating+investing+financing;
  public int Equity=>cash+inventory+receivable+plant-liabilities;
 }
 public Statement Report(int days,int account){
  var a=new Statement();
  for(int i=0;i<sim.funds.Length;i++){
   if(account<0?i==0:i!=account)continue;
   a.cash+=sim.funds[i];a.inventory+=sim.book[i];a.receivable+=sim.ar[i];a.plant+=sim.plant[i];a.liabilities+=sim.owed[i];
  }
  for(int n=sim.journal.Count-1;n>=0;n--){
   var e=sim.journal[n];
   if(account<0?e.unit==0:e.unit!=account)continue;
   if(e.plant>0)a.investment+=e.plant;
   if(e.day<=day-2*days)continue;
   if(e.day<=day-days){a.prior+=e.earn;continue;}
   a.sales+=e.earn;a.spend+=e.cost;
   if(e.goods<0&&e.earn>0&&e.unit>0)a.goods+=Math.Min(-e.goods,e.cost);
   if(e.memo.StartsWith("Wages ")||e.memo.StartsWith("Payroll ")||e.memo.StartsWith("Bonus ")||e.memo=="Team bonus"||e.memo.StartsWith("Final pay"))a.pay+=e.cost;
   if(e.memo.StartsWith("Training ")||e.memo.StartsWith("Coaching ")||e.memo=="Industry training")a.staffBenefits+=e.cost;
   if(e.memo=="Profit tax"||e.memo=="Personal tax")a.tax+=e.cost;
   if(e.memo.Contains("interest")||e.memo=="Credit draw"||e.memo.StartsWith("Restructur"))a.interest+=e.cost;
   if(e.capital>0)a.capital+=e.capital;
   if(e.capital!=0||e.memo is "Credit draw" or "Loan repaid" or "Secured line" or "Line payment" or "Site credit" or "Principal" or "Maturity" or "Secured recovery")a.financing+=e.cash;
   else if(e.plant!=0||e.unit==0&&e.goods!=0)a.investing+=e.cash;
   else a.operating+=e.cash;
  }
  return a;
 }
}
public partial class Town{
 static string Ratio(int a,int b)=>b<=0?"—":((double)a*100/b).ToString("0.#")+"%";
 void ReportsPanel(){
  int span=periods[period];var r=s.Report(span,account);
  Sheet("Statements","Day "+s.day+"    /    Closing balances and period activity");
  if(Tap(account<0?"All firms":s.AccountName(account),55,209,299))account=account==s.sim.funds.Length-1?-1:account+1;
  if(Tap(span==1?"1 day":span+" days",365,209,297))period=(period+1)%4;
  Row(-1,304,51,"Sales","Expense","Net","Growth");
  Row(0,357,58,Money(r.sales),Money(r.spend),Money(r.Net),s.day>=span*2?Ratio(r.sales-r.prior,r.prior):"—");
  Row(-1,424,51,"Gross %","Op. %","Payroll","Income tax");
  Row(1,477,58,Ratio(r.Gross,r.sales),Ratio(r.OperatingProfit,r.sales),Money(r.pay),Money(r.tax));
  Row(-1,544,51,"Operating","Investing","Financing","Net cash");
  Row(2,597,58,Money(r.operating),Money(r.investing),Money(r.financing),Money(r.CashChange));
  Row(-1,664,51,"Assets","Debt","Equity","Runway");
  Row(3,717,58,Money(r.Equity+r.liabilities),Money(r.liabilities),Money(r.Equity),r.operating<0?Math.Max(0,(long)r.cash*Math.Min(span,s.day)/-r.operating)+"d":"—");
  Row(-1,784,51,"Cash","Inventory¹","Plant","Due in");
  Row(4,837,58,Money(r.cash),Money(r.inventory),Money(r.plant),Money(r.receivable));
  Txt("¹ Includes savings and investments for personal accounts. Gross margin deducts posted cost of goods. Runway uses operating cash burn.",56,902,608,131,21,"FFDC61");
  if(Tap("Back",55,1064,295))Visit(52);
  if(Tap("Performance",365,1064,295,true))Visit(94);
 }
}
