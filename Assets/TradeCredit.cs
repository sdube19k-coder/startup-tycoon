using System;
using System.Collections.Generic;
[Serializable]public class VendorBill{
 public int number,supplier,sku,units,balance,due,feeDay;
}
public partial class RunState{
 public List<VendorBill> bills=new();
 public int Payable{get{int n=0;foreach(var bill in bills)n+=bill.balance;return n;}}
 public int VendorLimit=>!leased||late>0||protection>=day||bills.Exists(b=>b.due<day)?0:Math.Max(0,Math.Min(200,Credit*2)-Payable);
 public string PaySupplier(){
  if(Inside||bills.Count==0)return "No open supplier invoice";
  var b=bills[0];if(FreeCapital<b.balance)return "Insufficient free cash";
  Post(1,"Pay supplier #"+b.number,-b.balance,owed:-b.balance);bills.RemoveAt(0);
  return "Paid order #"+b.number;
 }
 void ReviewBills(){
  foreach(var b in bills){
   if(day>=b.feeDay){
    int fee=Math.Max(1,b.balance/20);b.balance+=fee;b.feeDay+=7;
    Post(1,"Late supplier #"+b.number,0,owed:fee,cost:fee);
   }
   if(day+1>=b.due)sim.alert="Supplier #"+b.number+" due D"+b.due;
  }
 }
}
public partial class Town{
 int billPage;
 void Payables(){
  Sheet("Supplier invoices","Due "+Money(s.Payable)+"     /     Available credit "+Money(s.VendorLimit));
  Row(-1,213,62,"Order","Vendor","Item","Due","Amount");
  int pages=UnityEngine.Mathf.Max(1,(s.bills.Count+5)/6);
  billPage=UnityEngine.Mathf.Clamp(billPage,0,pages-1);
  for(int k=0;k<6&&billPage*6+k<s.bills.Count;k++){
   var b=s.bills[billPage*6+k];
   Row(k,277+67*k,67,"#"+b.number,RunState.Distributor[b.supplier],RunState.Products[b.sku],"D"+b.due,Money(b.balance));
  }
  if(s.bills.Count==0)Txt("No unpaid orders",60,386,600,85,26);
  if(billPage>0&&Tap("Previous",55,684,298))billPage--;
  if(billPage+1<pages&&Tap("Next",365,684,298))billPage++;
  if(s.bills.Count>0&&Button("Pay oldest   #"+s.bills[0].number+"    "+Money(s.bills[0].balance),790))Managed(s.PaySupplier());
  Txt(info==""?"Pay by day three. Overdue invoices block new credit and add 5% per week, minimum $1.":info,56,895,610,136,23,"FFDC61");
  if(Button("Back",1066,false))Visit(77);
 }
}
