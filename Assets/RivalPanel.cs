using UnityEngine;
public partial class Town{
 int rivalPick;
 void RivalPanel(){
  var r=s.Competitor(rivalPick);
  Sheet(r.name,RunState.Regions[r.region]+"   /   "+r.strategy+"   /   "+(r.closed?"Closed":r.storeType));
  for(int j=0;j<3;j++)if(Tap(s.Competitor(j).name.Split(' ')[0],55+j*205,201,200,j==rivalPick))rivalPick=j;
  Row(-1,306,53,"Start","Sales","Costs","Cash");
  Row(0,361,60,Money(r.startingCash),Money(r.revenue),Money(r.cost),Money(r.cash));
  Row(-1,432,53,"Share","Buyers","Lost","Ads spent");
  Row(0,487,60,s.Share(rivalPick)+"%",""+s.CustomerBase(rivalPick),""+r.lostBuyers,Money(r.adSpend));
  Row(-1,560,52,"Product","Stock","Their ask","My ask");
  for(int i=0;i<5;i++)Row(i,614+60*i,59,RunState.Products[i],""+r.inventory[i],r.closed||r.inventory[i]==0?"—":Money(s.Index(RunState.Cost[i])+r.markup-(r.ad>0?2:0)),s.leased?Money(s.Ask(i)):"—");
  Txt("Share uses lifetime orders in the home market. Lost counts buyers whose loyalty fell to zero.",55,930,610,110,23,"FFDC61");
  if(Button("Back",1065,false))Visit(54);
 }
}
