using System;
using static RunState;
public partial class RunState{
 public int[] reorder={1,1,1,1,1},orderSize={2,2,2,2,2},vendor=new int[5],damaged=new int[5],purchased=new int[5];
 public int purchaseNo;
 public static readonly string[] Distributor={"Central","Growers","Priority"};
 public static readonly string[] Category={"Bakery","Dairy","Produce","Breakfast","Drinks"};
 public static readonly int[] LeadMinutes={180,360,60};
 public void SetupPurchasing(){
  bills??=new System.Collections.Generic.List<VendorBill>();
  if(reorder==null||reorder.Length!=5)reorder=new[]{1,1,1,1,1};
  if(orderSize==null||orderSize.Length!=5)orderSize=new[]{2,2,2,2,2};
  if(vendor==null||vendor.Length!=5)vendor=new int[5];
  if(damaged==null||damaged.Length!=5)damaged=new int[5];
  if(purchased==null||purchased.Length!=5)purchased=new int[5];
 }
 public int ContractCost(int i,int source)=>Math.Max(2,UnitCost(i,true)+(source==1?(i<3?-1:1):source==2?2:0));
 public bool DueForOrder(int i)=>reorder[i]>=0&&reserve[i]+rack[i]<=reorder[i]&&!sim.lots.Exists(b=>b.sku==i&&b.arrival>0);
 public string PlaceOrder(int i,bool onCredit=false){
  if(Inside||!leased)return "Lease a shop and leave work first";
  int n=orderSize[i],unit=ContractCost(i,vendor[i]);
  if(onCredit&&VendorLimit<n*unit)return "Not enough supplier credit";
  if(!Acquire(i,n,true,vendor[i],onCredit))return "Check supply, storage and cash";
  int id=purchaseNo;Advance(10);return "Order #"+id+" • "+n+" "+Products[i]+" • $"+unit*n;
 }
 public string WriteOff(int i){
  if(!leased||Inside)return "Return to the street";
  int slot=sim.lots.FindIndex(b=>b.sku==i&&b.arrival==0);
  if(slot<0)return "No delivered stock";
  var lot=sim.lots[slot];
  if(reserve[i]>0)reserve[i]--;else rack[i]--;
  if(--lot.count==0)sim.lots.RemoveAt(slot);
  stock--;damaged[i]++;sim.stockLoss+=lot.price;
  Post(1,"Damaged "+Products[i],0,goods:-lot.price,cost:lot.price);
  return "Removed one "+Products[i]+" • loss $"+lot.price;
 }
}
public partial class Town{
 int skuPick,damageConfirm=-1;
 void Purchasing(){
  int i=skuPick,v=s.vendor[i],n=s.orderSize[i];
  Sheet("Purchase orders",Category[i]+"   /   "+(s.sim.autoBuy?"Auto orders on":"Manual orders")+"   /   "+Money(s.cash));
  Row(-1,202,51,"Item","Stock","Transit","Min","Batch");
  for(int j=0;j<5;j++){
   int inbound=0;foreach(var b in s.sim.lots)if(b.sku==j&&b.arrival>0)inbound+=b.count;
   Row(j,255+j*58,58,(i==j?"› ":"")+Products[j],""+(s.reserve[j]+s.rack[j]),""+inbound,s.reorder[j]<0?"Off":""+s.reorder[j],""+s.orderSize[j]);
   if(UnityEngine.GUI.Button(new UnityEngine.Rect(50,255+j*58,620,57),"",UnityEngine.GUIStyle.none)){skuPick=j;damageConfirm=-1;info="";return;}
  }
  if(Tap("Min   "+(s.reorder[i]<0?"Off":""+s.reorder[i]),55,560,295)){s.reorder[i]=s.reorder[i]>=8?-1:s.reorder[i]+1;s.Save();}
  if(Tap("Batch   "+n,365,560,295)){s.orderSize[i]=n%8+1;s.Save();}
  if(Tap(Distributor[v]+"   /   "+LeadMinutes[v]/60+"h   /   "+Money(s.ContractCost(i,v))+" each",55,655,605)){
   s.vendor[i]=(v+1)%3;info="";s.Save();return;
  }
  if(Tap("Order "+n+"   "+Money(s.ContractCost(i,v)*n),55,750,295,true)){damageConfirm=-1;Managed(s.PlaceOrder(i));}
  if(Tap(damageConfirm==i?"Confirm loss":"Damaged −1",365,750,295)){
   if(damageConfirm==i){damageConfirm=-1;Managed(s.WriteOff(i));}
   else{damageConfirm=i;info="Discard one delivered unit and expense its cost?";}
  }
  if(Tap("3-day credit "+Money(n*s.ContractCost(i,v)),55,845,295)){damageConfirm=-1;Managed(s.PlaceOrder(i,true));}
  if(Tap("Bills "+Money(s.Payable),365,845,295)){damageConfirm=-1;billPage=0;Visit(79);}
  Txt(info==""?"Tap a row. Auto buy uses cash at or below Min.":info,57,937,605,95,22,"FFDC61");
  if(Button("Back",1066,false)){damageConfirm=-1;Visit(56);}
 }
}
