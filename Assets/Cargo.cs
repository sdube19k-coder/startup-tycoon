using System;
using System.Collections.Generic;
[Serializable] public class Shipment {
 public int sku,source,cost,grade,ordered,freight,storage;
}
public partial class RunState {
 public List<Shipment> cargo=new();
 // Legacy saves only carried aggregate cost and grade. Preserve every dollar.
 public void RestoreCargo(){
  cargo??=new();
  for(int i=0;i<3;i++){
   int count=lots[i]+sim.transit[i],book=basis[i],quality=grade[i];
   foreach(var c in cargo)if(c.sku==i){count--;book-=c.cost;quality-=c.grade;}
   for(;count>0;count--){
    var c=new Shipment{sku=i,source=-1,cost=book/count,grade=quality/count};
    cargo.Add(c);book-=c.cost;quality-=c.grade;
   }
  }
 }
 public Shipment CargoAt(int sku,int index=0){
  foreach(var c in cargo)if(c.sku==sku&&index--==0)return c;
  return null;
 }
 public int ReleaseCargo(int i){
  var c=CargoAt(i);
  if(lots[i]<=0||c==null)throw new InvalidOperationException("No settled cargo");
  lots[i]--;basis[i]-=c.cost;grade[i]-=c.grade;cargo.Remove(c);return c.cost;
 }
 public int Spot(int i,int n)=>sim.market[i]-1+(CargoAt(i,n)?.grade??0)+(follow[8+i%2]>=day?2:0);
 public int Mark(int i){
  int v=0;for(int n=0;n<lots[i];n++)v+=Spot(i,n);return v;
 }
 public int Spread(int i){
  int min=int.MaxValue,max=0;
  for(int j=0;j<7;j++){int v=sim.priceHistory[i*7+j];if(v>0){min=Math.Min(min,v);max=Math.Max(max,v);}}
  return max==0?0:max-min;
 }
 public int SpotMargin(int i){
  var c=CargoAt(i);return lots[i]==0||c==null?0:Spot(i,0)-c.cost-c.storage;
 }
 public bool CargoBalanced(){
  for(int i=0;i<3;i++){
   int n=0,b=0,g=0;
   foreach(var c in cargo)if(c.sku==i){n++;b+=c.cost;g+=c.grade;}
   if(n!=lots[i]+sim.transit[i]||b!=basis[i]||g!=grade[i])return false;
  }
  return true;
 }
}
