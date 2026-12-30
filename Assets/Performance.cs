using UnityEngine;
public partial class Town {
 void PerformancePanel(){
  int days=periods[period];var r=s.Report(days,account);
  Sheet("Performance","Day "+s.day+"   /   "+(days==1?"Today":"Last "+days+" days"));
  if(Tap(account<0?"All firms":s.AccountName(account),55,207,296))account=account==s.sim.funds.Length-1?-1:account+1;
  if(Tap("Change period",364,207,298))period=(period+1)%4;
  Row(-1,316,54,"Sales","Gross profit","Operating");
  Row(0,371,65,Money(r.sales),Money(r.Gross),Money(r.OperatingProfit));
  Row(-1,449,54,"Break-even","Asset spend","Return¹");
  Row(0,504,65,account==0||r.BreakEven<0?"—":Money(r.BreakEven),Money(r.investment),Ratio(r.Net,r.investment));
  Row(-1,582,54,"Payroll","Training","Net assets");
  Row(0,637,65,Money(r.pay),Money(r.staffBenefits),Money(r.Equity));
  float fill=r.BreakEven<=0?0:Mathf.Clamp01((float)r.sales/r.BreakEven);
  if(account!=0&&r.BreakEven>0){
   Box(68,751,584,21,"101F36");if(fill>.01f)Box(68,751,584*fill,21,fill==1?"3AC989":"FFBD37");
   Txt(r.sales>=r.BreakEven?"Operating costs covered":Money(r.BreakEven-r.sales)+" more sales to cover operating costs",55,788,610,60,24,"FFDC61");
  }
  Txt("¹ Period profit divided by lifetime fixed-asset purchases. Break-even assumes the same goods margin and treats other operating costs as fixed.",58,870,605,162,21);
  if(Button("Statements",1065,false))Visit(78);
 }
}
