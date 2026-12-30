using UnityEngine;
public partial class Town {
 int dealFilter,agreementPage;
 readonly string[] segments={"All contacts","Open deals","Calls due","Open cases","Repeat buyers","Unpaid invoices"};
 void ClientBoard(){
  int weighted=0,due=0,row=0;
  for(int i=0;i<10;i++){weighted+=s.WeightedSales(i);due+=s.Receivable(i);}
  Sheet("Sales pipeline","Weighted sales "+Money(weighted)+"   /   Invoices "+Money(due));
  if(Tap(segments[dealFilter],55,200,295))dealFilter=(dealFilter+1)%segments.Length;
  if(Tap("Calls due   "+s.DueCalls,363,200,298))dealFilter=2;
  Row(-1,292,54,"Client","Stage","Value","Win %","Call");
  for(int i=0;i<10;i++){
   int date=s.reminders[i],amt=s.DealValue(i);
   bool call=date>0&&date<=s.day;
   if(dealFilter==1&&amt==0||dealFilter==2&&!call||dealFilter==3&&s.sim.people[i].complaints<=s.resolved[i]||dealFilter==4&&s.orders[i]<2||dealFilter==5&&s.Receivable(i)==0)continue;
   int y=347+57*row;
   Row(row++,y,56,RunState.Accounts[i],s.DealLabel(i),Money(amt+s.Receivable(i)),amt>0?s.WinChance(i)+"%":"—",date==0?"—":call?"Due":"D"+date);
   if(GUI.Button(new Rect(54,y,612,56),"",GUIStyle.none)){client=i;agreementPage=timeline=0;Visit(86);return;}
  }
  if(row==0)Txt("No contacts in this group.",55,446,610,94,25);
  Txt("Tap a client for details. Weighted sales use estimated win rates and exclude invoices.",55,927,610,110,23,"FFDC61");
  if(Button("Directory",1065,false))Visit(44);
 }
 void ProfileCard(){
  int i=client;
  Sheet(RunState.Accounts[i],RunState.Sectors[i]+"   /   "+s.MailFor(i));
  Row(-1,206,54,"Relationship","Lifetime","Referrals","Converted");
  Row(0,261,62,s.Relationship(i)+"%",Money(s.spent[i]),""+s.introduced[i],""+s.converted[i]);
  Row(-1,337,54,"Stage","Weighted","Invoice","Due");
  Row(0,392,62,s.DealLabel(i),Money(s.WeightedSales(i)),Money(s.Receivable(i)),s.DueFor(i)==0?"—":"D"+s.DueFor(i));
  var list=s.agreements.FindAll(x=>x.client==i);
  if(agreementPage*3>=list.Count)agreementPage=0;
  Row(-1,482,54,"Contract","Status","Quote","Earned");
  for(int n=0;n<3;n++){
   int j=list.Count-1-agreementPage*3-n;if(j<0)break;
   var a=list[j];Row(n,537+60*n,59,a.title,a.status,Money(a.quote),Money(a.earned));
  }
  if(list.Count==0)Txt("No contracts signed yet.",55,562,610,60,24);
  if(Tap("Contracts  "+(agreementPage+1),55,731,295))agreementPage=(agreementPage+1)*3>=list.Count?0:agreementPage+1;
  if(Tap("Activity & cases",363,731,298))Visit(60);
  if(Tap("Remind in 2 days",55,828,295))Managed(s.CRM(i,0));
  if(Tap("Call   $5",363,828,298,true))Managed(s.CRM(i,3));
  Txt(info!=""?info:s.reminders[i]>0?"Follow up on day "+s.reminders[i]:"No scheduled follow-up",55,929,610,106,23,"FFDC61");
  if(Button("Sales pipeline",1065,false))Visit(85);
 }
}
