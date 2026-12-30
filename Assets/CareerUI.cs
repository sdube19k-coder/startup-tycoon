using UnityEngine;
public partial class Town {
 int career=5;
 bool confirmClosure;
 void CareerPanel(){
  if(panel==62){
   Sheet("Career record",s.TimeLabel+"    /    Four good shifts per promotion");
   Row(-1,208,58,"Job","XP","Level","Score","Trust");
   for(int i=0;i<9;i++){
    int y=267+69*i;
    Row(i,y,69,RunState.Careers[i],""+s.experience[i],""+s.Rank(i),s.ratings[i]+"%",s.trust[i]+"%");
    if(GUI.Button(new Rect(50,y,610,68),"",GUIStyle.none)){
     if(i<5)Go(new[]{0,s.route?6:9,9,7,8}[i]);else{career=i;Visit(63);}return;
    }
   }
   Txt("Tap a role to work. Promotions add $6 per level to each shift.",60,906,600,112,24,"FFDC61");
  }else if(panel==63){
   int i=career,k=s.Roll(909+i,3),x=s.Roll(301+i+s.experience[i],8)+4;
   Sheet(RunState.Careers[i],s.TimeLabel+"   /   Start 08:00–17:59   /   3½ h");
   Row(-1,218,58,"Skill","Have","Need","Base pay");
   Row(0,277,70,skills[RunState.Subjects[i]],""+s.sim.skill[RunState.Subjects[i]],""+(i-4),Money(new[]{76,68,70,86}[i-5]));
   string q=new[]{"A server handles 4 requests per second. How many servers handle "+(x*4-1)+" requests per second?","Quote for "+x+" hours at $8 plus $15 materials.","An order is $"+(x*10)+". What is the amount after a 20% discount?","You have "+(x*3-1)+" shifts. Each person covers up to 3. Minimum team size?"}[i-5];
   Txt(q,68,365,582,152,27);
   int n=new[]{x,x*8+15,x*8,x}[i-5];
   for(int j=0;j<3;j++)if(Button(""+(n+j-k),540+j*109,false)){Managed(s.CareerWork(i,j));return;}
   Txt(info==""?"Correct work earns base pay plus bonuses. Errors reduce base pay to $18.":info,55,894,610,134,24,"FFDC61");
  }else{
   Sheet("Personal life","Cash "+Money(s.cash)+"   /   Living "+Money(s.HomeCost)+" per day");
   Row(-1,204,56,"Health","Fitness","Stress","Energy");
   Row(0,261,65,""+s.sim.health,""+s.fitness,""+s.sim.stress,""+s.sim.energy);
   if(Tap("Gym   $6",55,361,296))Managed(s.Personal(0));
   if(Tap("Unwind   $10",365,361,296))Managed(s.Personal(1));
   if(Button(s.apartment?"Apartment owned":"Buy apartment   $450",471,false))Managed(s.Personal(2));
   if(Button(s.furnished?"Furnished":"Furnish home   $90",581,false))Managed(s.Personal(3));
   if(Button(s.vehicle?"Sell van   $70":"Buy delivery van   $140",691,false))Managed(s.Personal(s.vehicle?5:4));
   if(Tap("Wardrobe",55,800,296)){preview=s.jacket;turn=-20;Visit(92);}
   if(Tap("Sleep & rent",365,800,296))Visit(93);
   Txt(info==""?"A van costs $2 daily. Furniture improves sleep.":info,56,901,607,145,24,"FFDC61");
  }
  if(Button("Back",1060,false))Visit(panel==63?62:panel==62?24:50);
 }
}
