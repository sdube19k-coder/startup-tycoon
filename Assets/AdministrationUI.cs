using UnityEngine;
public partial class Town{
 int applicant;
 bool filing;
 void Office(){
  if(panel==65){
   var e=s.Worker(teamRole);
   Sheet("Recruitment",firms[teamRole+1]+"   •   Market wage "+Money(s.Expected(teamRole)));
   if(e==null){
    if(Button("Post advert   $10",219))Managed(s.Recruit(teamRole,0,0));
    if(s.posting==teamRole+1&&s.day<=s.postDay+2){
     Row(-1,331,54,"Candidate","Skill","Social","Asks","Trust");
     for(int i=0;i<3;i++){
      var a=s.candidates[i];bool show=(s.interviews&(1<<i))!=0;
      int y=386+i*80;
      Row(i,y,80,(applicant==i?"• ":"")+a.name,show?""+a.skill:"?",show?""+a.communication:"?",Money(a.wage),show?""+a.loyalty:"?");
      if(GUI.Button(new Rect(49,y,620,78),"",GUIStyle.none))applicant=i;
     }
     if(Tap("Interview 30m",55,643,298))Managed(s.Recruit(teamRole,1,applicant));
     if(Tap("Offer "+Money(s.wageOffer),365,643,298))Managed(s.Recruit(teamRole,4,applicant));
     if(Tap("Reduce $1",55,752,298))Managed(s.Recruit(teamRole,2,applicant));
     if(Tap("Add $1",365,752,298))Managed(s.Recruit(teamRole,3,applicant));
    }
   }else{
    Row(-1,242,65,"Employee","Days","Output","Absent");
    Row(0,308,82,e.name,""+e.days,""+(e.lifetimeOutput+e.output),""+e.absences);
    Row(-1,420,65,"Pay","Skill","Morale","Energy");
    Row(0,486,82,Money(e.wage),""+e.skill,e.morale+"%",e.stamina+"%");
    if(Tap("Review",55,624,294))Visit(83);
    if(Tap("Promote +$4",362,624,296,true))Managed(s.Recruit(teamRole,5,0));
    if(Button("End employment   "+Money(e.owed),737,false))Command(11,teamRole);
   }
  }else{
   Sheet("Credit & tax","Wallet "+Money(s.cash)+"   /   Credit "+s.Credit);
   Row(-1,213,56,"Secured","Limit","Due","Missed");
   Row(0,271,66,Money(s.line),Money(s.LimitLine),s.line>0?"D"+s.dueLine:"—",""+s.missedLine);
   Txt("Retail equipment secures this line. Pay $25 plus "+s.sim.rate+"% of outstanding balance every seven days.",57,350,604,103,23);
   if(Tap("Draw $25",55,461,298))Managed(s.FinanceAction(0));
   if(Tap("Repay $25",365,461,298))Managed(s.FinanceAction(1));
   Row(-1,563,52,"Tax due","By","Last filed","Late");
   Row(0,618,63,Money(s.levy),s.levy>0?"D"+s.filingDue:"—","D"+s.lastFiled,""+s.delinquent);
   if(Tap("File personal tax",55,700,298))Managed(s.FinanceAction(2));
   if(Tap("Securities",365,700,298))Visit(75);
   if(Tap("City Bank",55,807,298,true))Visit(90);
   if(Tap(filing?"Confirm":"Protection",365,807,298)){
    if(filing)Managed(s.FinanceAction(3));else info="Debt remains. Pause credit for 14 days and stop automatic ordering. Credit score drops 10.";
    filing=!filing;
   }
  }
  Txt(info==""?(panel==65?"Tap a candidate to select. Onboarding costs $25.":"Personal and property taxes post monthly. Late filings incur weekly penalties."):info,56,917,604,117,22,"FFDC61");
  if(Button("Back",1064,false)){filing=false;Visit(panel==65?51:50);}
 }
}
