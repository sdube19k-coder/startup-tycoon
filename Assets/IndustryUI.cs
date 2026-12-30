using UnityEngine;
using static RunState;
public partial class Town {
 int sector=1;
 readonly string[] tips={"","Prepare after buying. Serve 09–21. 90 min per table. Food expires nightly.","Load first. One fuel per distance. Half base pay after seven hours.","Buy units, then list. Collect daily during the lease. Repair below 25.","Source metal and run batches. Below 45 quality expect rejects.","Bid, source four cement units and build. Late penalty $25 per day.","Trend 0 sells basics. Trend 1 sells seasonal. Seasonal stock expires every 14 days.","Advertise to recruit. Classes earn renewals. Inactivity loses members.","Get authorization, repair twice using parts, then return the vehicle.","Build a feature, fix its defects and launch. Poor uptime loses users.","Clean rooms, book from noon, settle stays the next morning."};
 void IndustryPanel(){
  if(panel==67){
   Sheet("New industries","Cash "+Money(s.cash)+"   /   Setup plus $150 reserve");
   Row(-1,208,54,"Sector","Setup","Daily","Net");
   for(int i=1;i<=10;i++){
    int index=s.Site(i),y=264+72*(i-1);
    Row(i,y,72,Industries[i],index<0?Money(Setup[i]):"Open",Money(index<0?Running[i]:s.outlets[index].Fixed),index<0?"—":Money(s.sim.net[s.outlets[index].id]));
    if(GUI.Button(new Rect(50,y,620,70),"",GUIStyle.none)){sector=i;confirmClosure=false;Visit(68);return;}
   }
   if(Tap("Group office",55,1060,298))Visit(69);
   if(Tap("Back",365,1060,298))Visit(40);return;
  }
  int k=sector,ix=s.Site(k);
  Sheet(Industries[k],s.Calendar+"    /    Cash "+Money(s.cash));
  if(ix>=0&&(k==1||k==10)){if(Button(k==1?"Dining room":"Guest register",218,false))Visit(88);}
  else Txt(tips[k],60,207,598,124,23,"FFDC61");
  if(ix<0){
   Row(-1,375,61,"Setup","Reserve","Daily");
   Row(0,437,71,Money(Setup[k]),"$150",Money(Running[k]));
   if(Button("Open "+Industries[k],558))Managed(s.Launch(k));
  }else{
   var o=s.outlets[ix];var v=s.MeasuresAt(o);
   Row(-1,339,58,Measures[k].Split('|'));Row(0,399,63,""+v[0],""+v[1],""+v[2],""+v[3]);
   Row(-1,464,58,"Quote","Demand","Sales","Profit");
   Row(0,524,61,Money(o.price),s.Chance(o)+"%",""+o.sold,Money(s.sim.net[o.id]));
   var labels=Actions[k].Split('|');
   for(int j=0;j<4;j++)if(Tap(labels[j],55+310*(j%2),605+100*(j/2),297))Managed(s.Operate(k,j));
   if(Tap("Raise quote",55,805,297))Managed(s.Operate(k,4));
   if(Tap("Rest to morning",365,805,297))Managed(s.Operation(1));
   if(Tap("Site staff",55,898,297)){groupSite=ix;Visit(74);}
   if(Tap("Accounts",365,898,297)){groupSite=ix;Visit(73);}
   if(Tap(confirmClosure?"Confirm closure":"Close company",365,1062,297)){
    if(confirmClosure){Managed(s.WindDown(ix));confirmClosure=false;}
    else{confirmClosure=true;info="Permanent. Recover half book value. Unfinished work and orders are lost.";}
   }
  }
  Txt(info,60,983,600,77,21,"FFDC61");
  if(Tap("Back",55,1062,297))Visit(67);
 }
}
