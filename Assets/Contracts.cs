using UnityEngine;
public partial class Town{
 int recipeStep;
 readonly string[] roles={"Shop assistant","Courier","Barista","Bank auditor","Property agent"};
 readonly string[] duties={"Stock & checkout","Carry a parcel","Mix café orders","Balance accounts","Match listings"};
 readonly string[] rates={"$50","$45–55","$60","$65","$75"};
 void Jobs(){
  Sheet("Find work","Tap a row to walk to the employer");
  Row(-1,224,74,"Job","Task","Pay");
  for(int i=0;i<5;i++){
   int y=300+116*i;Row(i,y,116,roles[i],duties[i],rates[i]);
   if(GUI.Button(new Rect(49,y,622,111),"",GUIStyle.none)){Go(new[]{0,s.route?6:9,9,7,8}[i]);return;}
  }
  Txt(s.activity!=0?"Resume "+roles[s.activity-28]+" at its employer":"Jobs take 3–4 hours. A leased shop still owes "+Money(s.Costs)+" per day, even when closed.",68,897,584,111,24);
  if(Tap("Career record",55,1042,298))Visit(62);
  if(Tap("Back",365,1042,298))Open(10);
 }
 void Contract(int id){
  if(s.activity!=0&&s.activity!=id){note="Finish your current contract first";Open(24);return;}
  s.activity=id;recipeStep=0;note="";Open(id);s.Save();
 }
 void Work(){
  int j=s.activity-30;
  if(j<0||j>2){Open(-1);return;}
  int k=(s.day+s.jobCount+s.seed)%3;
  int pay=new[]{60,65,75}[j]-Mathf.Min(30,5*s.jobErrors);
  Sheet(roles[j+2],"Task "+(s.jobCount+1)+" / 3     •     Pay "+Money(pay)+"     •     Error −$5");
  int answer=0;string[] choices;
  if(j==0){
   string[] parts={"Espresso","Milk","Water"};
   int[][] mixes={new[]{0,1,1},new[]{0,2,2},new[]{1,0,1}};
   var order=mixes[k];answer=order[recipeStep];
   Txt("Make a "+new[]{"latte","long black","macchiato"}[k],55,222,610,66,30);
   Row(-1,312,67,"Step 1","Step 2","Step 3");
   Row(0,380,75,parts[order[0]],parts[order[1]],parts[order[2]]);
   for(int i=0;i<3;i++)Box(54+207*i,465,196,13,i<recipeStep?"47DAB6":"0D1D36",5);
   choices=parts;
  }else if(j==1){
   int start=120+13*s.jobCount+5*k,credit=45+10*k,draw=36+s.day%8,correct=start+credit-draw;
   Txt("Reconcile the closing balance",50,221,620,72,29);
   Row(-1,308,67,"Opening","Deposits","Withdrawals");Row(0,376,79,Money(start),Money(credit),Money(draw));
   answer=(k+s.day)%3;choices=new string[3];choices[answer]=Money(correct);choices[(answer+1)%3]=Money(correct+draw);choices[(answer+2)%3]=Money(correct-10);
  }else{
   Txt("Find a unit within both limits",50,212,620,62,29);
   Row(-1,279,62,"Client","Min area","Max rent");Row(0,343,64,""+(s.jobCount+1),new[]{"40 m²","60 m²","80 m²"}[k],new[]{"$300","$440","$590"}[k]);
   choices=new[]{"A     /     64 m²     /     $420","B     /     82 m²     /     $570","C     /     44 m²     /     $295"};answer=new[]{2,0,1}[k];
  }
  Txt(note==""?"Complete three tasks to collect pay":note,50,509,620,83,24,"FFDA53");
  for(int i=0;i<3;i++)if(Button(choices[i],608+i*110,false)){
   if(i!=answer){s.jobErrors++;note="Check the order and try again";recipeStep=0;}
   else if(j==0&&++recipeStep<3){note="Added "+choices[i];}
   else{recipeStep=0;s.jobCount++;note="Correct!";Chime(true);}
   if(s.jobCount==3){note="";Act(30+j);}else s.Save();return;
  }
  if(Button("Pause job",1040,false)){note="";Open(-1);}
 }
}
