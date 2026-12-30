using System;
using System.Collections.Generic;
[Serializable] public class ClientCase{
 public int client,unit,opened,closed;
 public string reason;
}
[Serializable] public class Agreement{
 public int client,unit,start,end,quote,earned;
 public string title,status;
}
public partial class RunState {
 public List<ClientCase> cases=new();
 public List<Agreement> agreements=new();
 public int[] retainedAdvance=new int[3],introduced=new int[10],converted=new int[10],sponsor=new int[10];
 public static readonly string[] Sectors={"Household","Household","Household","Household","Household","Hospitality","Fitness","Technology","Auto parts","Grocery"};
 public string CompanyFor(int id)=>id<5?"Individual":Accounts[id];
 public string MailFor(int id)=>Accounts[id].Replace(" ","").Replace("é","e").ToLowerInvariant()+"@city.example";
 public void SetupClients(){
  cases??=new();agreements??=new();
  retainedAdvance??=new int[3];introduced??=new int[10];converted??=new int[10];sponsor??=new int[10];
 }
 public void OpenCase(int id,int unit,string reason){
  sim.people[id].complaints++;
  cases.Add(new ClientCase{client=id,unit=unit,opened=day,reason=reason});
  LogClient(id,unit,reason);
 }
 public void Sign(int id,int unit,string title,int quote){
  agreements.Add(new Agreement{client=id,unit=unit,title=title,start=day,quote=quote,status="Open"});
 }
 public void FinishAgreement(int id,string title,string status,int amount){
  var a=agreements.FindLast(x=>x.client==id&&x.title==title&&x.end==0);
  if(a==null)return;
  a.end=day;a.status=status;a.earned=amount;
 }
 public int Relationship(int i){
  var p=sim.people[i];
  return Math.Clamp(p.satisfaction+Math.Min(15,orders[i]*2)+p.loyalty/2-6*(p.complaints-resolved[i])-p.missedCalls*3,0,100);
 }
 public int DueCalls{
  get{int n=0;foreach(int d in reminders)if(d>0&&d<=day)n++;return n;}
 }
 public int DueFor(int id){
  if(id<5||id>7||PipelineStage(id-5)!=7)return 0;
  return sim.lead==id-5&&sim.buildStage==7?sim.nextPayment:backlog.Find(x=>x.lead==id-5)?.due??0;
 }
 public int DealValue(int id){
  if(id<5)return leased&&follow[id]>=day?Ask(sim.people[id].likes):0;
  if(id>=8){int v=0;for(int j=0;j<3;j++)if(8+j%2==id)v+=deal[j]*2;return v;}
  int i=id-5,stage=PipelineStage(i);
  if(stage==0||stage>=7)return 0;
  if(stage==1)return ProjectQuote(i);
  var q=backlog.Find(x=>x.lead==i);
  return stage<4?q?.offer??sim.priceOffer:q?.fee??projectFee;
 }
 public int WinChance(int id){
  if(DealValue(id)<=0)return 0;
  int confidence=id<5?30:id>=8?65:new[]{0,20,40,55,70,80,90}[PipelineStage(id-5)];
  return Math.Clamp(confidence+(Relationship(id)-50)/3,1,98);
 }
 public int WeightedSales(int id)=>DealValue(id)*WinChance(id)/100;
 public string DealLabel(int i){
  if(Receivable(i)>0)return "Invoice";
  if(i>=5&&i<8&&PipelineStage(i-5)>0)return new[]{"","Lead","Quote","Counter","Build","QA","Demo","Invoice","Support"}[PipelineStage(i-5)];
  if(DealValue(i)>0)return i<5?"Warm":"Order";
  return orders[i]>1?"Repeat":orders[i]==1?"Buyer":"Prospect";
 }
}
