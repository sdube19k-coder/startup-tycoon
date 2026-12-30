using System;
[Serializable] public class ShiftRecord {
 public int day,output,pay,energy,morale;
 public string status;
}
public partial class RunState {
 void CloseShift(Employee e){
  e.shifts??=new();
  e.shifts.Insert(0,new ShiftRecord{day=day,output=e.output,pay=e.owed,energy=e.stamina,morale=e.morale,status=e.leave?"Leave":e.present?"On duty":"Absent"});
  if(e.shifts.Count>28)e.shifts.RemoveAt(28);
 }
 public string ReviewShift(int role,int choice){
  var e=Worker(role);
  if(Inside||e==null||choice<0||choice>2)return "Select an employee";
  if(e.shifts==null||e.shifts.Count==0)return "Complete one shift first";
  if(e.reviewCount>0&&day<e.reviewed+7)return "Next review on day "+(e.reviewed+7);
  int units=0,missed=0;
  foreach(var row in e.shifts)if(row.day>=day-7){units+=row.output;if(row.status=="Absent")missed++;}
  if(choice==0){
   if(units==0)return "No recorded output this week";
   e.morale=Math.Min(100,e.morale+Math.Min(12,units+e.communication/2));
   e.loyalty=Math.Min(10,e.loyalty+1);
  }else if(choice==1){
   if(cash<18||e.skill>=10)return "Need $18 and room to improve";
   Post(role+1,"Coaching "+e.name,-18,cost:18);e.skill++;e.communication=Math.Min(10,e.communication+1);
  }else{
   e.leave=true;e.stamina=Math.Min(100,e.stamina+20);
   e.morale=Math.Min(100,e.morale+(missed>0?12:6));
  }
  e.reviewCount++;e.reviewed=day;sim.skill[4]++;Advance(60);
  return new[]{"Work recognised","Coaching complete","Recovery leave approved"}[choice];
 }
}
public partial class Town{
 void ShiftPanel(){
  var e=s.Worker(teamRole);
  Sheet("Performance review",e==null?"Position vacant":e.name+"   /   "+firms[teamRole+1]+"   /   Last 7 shifts");
  if(e!=null){
   Row(-1,210,54,"Day","Status","Output","Pay","Energy");
   int n=UnityEngine.Mathf.Min(7,e.shifts?.Count??0);
   for(int j=0;j<n;j++){
    var r=e.shifts[j];Row(j,265+54*j,53,"D"+r.day,r.status,""+r.output,Money(r.pay),r.energy+"%");
   }
   if(n==0)Txt("Shift records appear after payroll.",55,335,610,85,25);
   Row(-1,655,50,"Skill","Social","Loyalty","Reviews");
   Row(0,706,56,""+e.skill,""+e.communication,""+e.loyalty,""+e.reviewCount);
   if(Tap("Recognise",55,780,294))Managed(s.ReviewShift(teamRole,0));
   if(Tap("Coach   $18",362,780,296))Managed(s.ReviewShift(teamRole,1));
   if(Button("Offer recovery leave",876,false))Managed(s.ReviewShift(teamRole,2));
   Txt(info==""?"One review weekly • takes 1 hour":info,55,970,610,77,24,"FFDC61");
  }
  if(Button("Back",1065,false))Visit(65);
 }
}
