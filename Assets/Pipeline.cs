using System;
using System.Collections.Generic;
[Serializable]public class WorkOrder {
 public int lead,stage,estimate,budget,offer,deadline,quality,progress,fee,due,invoice;
}
public partial class RunState {
 public List<WorkOrder> backlog=new();
 public int activeInvoice;
 public int PipelineStage(int i)=>sim.buildStage!=0&&sim.lead==i?sim.buildStage:backlog.Find(p=>p.lead==i)?.stage??0;
 public int Receivable(int i)=>sim.buildStage==7&&sim.invoiceClient==i?activeInvoice:backlog.Find(p=>p.lead+5==i&&p.stage==7)?.invoice??0;
 public void SelectBrief(int i){
  var m=sim;if(i<0||i>2||!studio||Inside||m.buildStage!=0&&m.lead==i)return;
  var next=backlog.Find(p=>p.lead==i);
  if(m.buildStage>0)backlog.Add(new WorkOrder{lead=m.lead,stage=m.buildStage,estimate=m.estimate,budget=m.clientBudget,offer=m.priceOffer,deadline=m.deadline,quality=m.quality,progress=progress,fee=projectFee,due=m.nextPayment,invoice=activeInvoice});
  if(next!=null)backlog.Remove(next);
  var q=next??new WorkOrder{lead=i};
  m.lead=i;m.buildStage=q.stage;m.estimate=q.estimate;m.clientBudget=q.budget;m.priceOffer=q.offer;m.deadline=q.deadline;m.quality=q.quality;
  progress=q.progress;projectFee=q.fee;m.nextPayment=q.due;activeInvoice=q.invoice;m.invoiceClient=i+5;
  project=q.stage>=4&&q.stage<=6?i:-1;
  if(next==null)Venture(2,i);
 }
 void SettleInvoices(){
  var m=sim;if(Hour<10)return;
  if(m.nextPayment>0&&day>=m.nextPayment){
   Collect(m.invoiceClient,activeInvoice);activeInvoice=0;m.nextPayment=0;m.buildStage=8;
  }
  foreach(var q in backlog)if(q.stage==7&&day>=q.due){
   Collect(q.lead+5,q.invoice);q.invoice=q.due=0;q.stage=8;
  }
 }
 void Collect(int client,int amount){
  Post(2,"Invoice paid",amount,ar:-amount);int prepaid=retainedAdvance[client-5];retainedAdvance[client-5]=0;
  Contact(client,amount+prepaid,2,prepaid>0?"Paid incl. advance":"Collected");sim.alert=Accounts[client]+" paid $"+amount;
 }
}
