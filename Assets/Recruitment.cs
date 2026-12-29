using System;
public partial class RunState {
 public int posting,postDay,applications,wageOffer,interviews,hired;
 public Employee[] candidates=new Employee[3];
 public string Recruit(int role,int action,int index){
  if(Inside||role<0||role>2||index<0||index>2)return "Invalid role";
  var e=Worker(role);
  if(action==5){
   if(e==null||e.days<7*(1+e.promotions)||e.morale<50)return "Needs good morale and a week per promotion";
   e.promotions++;e.wage+=4;e.skill=Math.Min(10,e.skill+1);e.morale=Math.Min(100,e.morale+15);return "Promotion effective next shift";
  }
  if(e!=null||!(role==0?leased:role==1?studio:desk))return "Requires an open vacancy";
  if(action==0){
   if(cash<10)return "Need $10";
   Post(role+1,"Job advert",-10,cost:10);posting=role+1;postDay=day;interviews=0;applications++;wageOffer=Expected(role);
   for(int j=0;j<3;j++){
    int key=applications*23+j*6,skill=2+Roll(key,7);
    candidates[j]=new Employee{id=applications*3+j,name=new[]{"Ayan","Ira","Leela","Ravi","Maya","Zoya","Aditi","Veer","Vikram"}[(Roll(applications,9)+j)%9],role=role,skill=skill,communication=2+Roll(key+1,9),loyalty=Roll(key+2,6),wage=Expected(role)+skill-4+Roll(key+3,4)};
   }
   Advance(60);return "Three applications • open for three days";
  }
  if(posting!=role+1||day>postDay+2)return "Post an advert first";
  var a=candidates[index];
  if(action==1){interviews|=1<<index;Advance(30);return a.name+" interviewed";}
  if(action==2||action==3){wageOffer=Math.Clamp(wageOffer+(action==2?-1:1),5,90);return "Daily wage $"+wageOffer;}
  if((interviews&(1<<index))==0)return "Interview first";
  if(wageOffer<a.wage-Math.Min(3,sim.skill[1]/4+a.loyalty/3))return "Offer declined • raise pay";
  if(cash<25+wageOffer)return "Need onboarding fee plus daily pay";
  Post(role+1,"Onboarding",-25,cost:25);a.owed=a.wage=wageOffer;
  sim.team.Add(a);if(role==0)staff=1;posting=0;hired++;Advance(30);return a.name+" hired";
 }
}
