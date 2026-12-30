using System;
public partial class RunState {
 public int line,dueLine,missedLine,paidLine,lastFiled,levy,filingDue,delinquent;
 public int LimitLine{
  get{
   if(!leased||late>0||protection>=day||missedLine>0)return 0;
   var a=Summary(30,1);
   return Math.Max(0,Math.Min(sim.plant[1]/2,(Credit+Math.Clamp(a[0]-a[1],-50,80)+Math.Min(20,paidLine*4)-debt/3)/25*25));
  }
 }
 public string FinanceAction(int action){
  if(Inside)return "Leave work first";
  switch(action){
   case 0:
    if(line+25>LimitLine)return "Credit limit reached";
    if(line==0)dueLine=day+7;line+=25;Post(1,"Secured line",25,owed:25);return "Instalment due day "+dueLine;
   case 1:
    int n=Math.Min(25,line);if(n<=0||cash<n)return "No payable balance or insufficient cash";
    line-=n;Post(1,"Line payment",-n,owed:-n);paidLine++;missedLine=0;dueLine=line>0?day+7:0;return "Paid $"+n;
   case 2:
    if(levy<=0||cash<levy)return "No payable taxes or insufficient cash";
    Post(0,"Tax payment",-levy,owed:-levy);MarkFiled();sim.tax+=levy;levy=0;lastFiled=day;filingDue=0;return "Filed and paid";
   case 3:
    if(protection>=day||cash>=0||NetWorth>=0&&missedLine<2&&late<3)return "Only available when insolvent or in default";
    defaults++;protection=day+13;due=debt>0?day+14:0;dueLine=line>0?day+14:0;late=missedLine=0;
    sim.autoBuy=false;foreach(var o in outlets)o.auto=false;
    return "Protection for 14 days • credit and auto orders suspended";
  }
  return "";
 }
 void Administration(){
  if(day%30==0){
   int personal=Summary(30,0)[0],tax=Math.Max(0,personal-rules.allowance)*rules.personalTax/100+(apartment?rules.propertyTax:0);
   if(tax>0){
    if(levy==0)filingDue=day+7;
    Assess(0,0,tax-(apartment?rules.propertyTax:0),apartment?rules.propertyTax:0);levy+=tax;Post(0,"Personal tax",0,owed:tax,cost:tax);sim.alert="Tax filing due day "+filingDue;
   }
  }
  if(levy>0&&day>=filingDue){int penalty=Math.Max(1,levy/20);var f=filings.Find(x=>x.unit==0&&x.Remaining>0);if(f!=null)f.penalty+=penalty;levy+=penalty;filingDue=day+7;delinquent++;Post(0,"Late filing",0,owed:penalty,cost:penalty);}
  if(line>0&&day>=dueLine){
   int fee=Math.Max(1,line*sim.rate/100);Post(1,"Line interest",-fee,cost:fee);
   if(cash>=Math.Min(25,line)){
    int n=Math.Min(25,line);line-=n;Post(1,"Line payment",-n,owed:-n);paidLine++;missedLine=0;dueLine=line>0?day+7:0;
   }
   else{missedLine++;dueLine=day+3;sim.alert="Business default • review credit";}
  }
 }
}
