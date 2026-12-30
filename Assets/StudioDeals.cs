using System;
[Serializable]public class Scope{
 public int type,features=2,source,billing,prepaid,blocks,defects,retainerUntil,nextService,promised,revision,leads,review,demonstrated;
 public bool solo;
}
public partial class RunState{
 public Scope[] scopes={new Scope(),new Scope{type=1},new Scope{type=2}};
 public int[] libraries=new int[10];
 public static readonly string[] ProductsIT={"Website","Mobile app","CRM","Storefront","ERP","Custom app","AI model","Blockchain","Cloud","Security"};
 public static readonly string[] Channels={"Referral","Cold call","Networking","Advertising","Marketplace","Repeat","Partnership","Tender"};
 public static readonly string[] Terms={"Fixed price","Hourly","Milestone","Advance"};
 public static readonly int[] Difficulty={2,3,4,4,7,5,7,6,5,4},BaseFees={76,138,208,185,360,236,390,305,245,217};
 public void InitScopes(){
  if(scopes==null||scopes.Length!=3)scopes=new[]{new Scope(),new Scope{type=1},new Scope{type=2}};
  if(libraries==null||libraries.Length!=10)libraries=new int[10];
 }
 public int Estimate(int i){
  var p=scopes[i];
  int support=p.solo?0:(Worker(1)?.skill??0)/5;
  return Math.Max(1,Difficulty[p.type]+p.features-2+Roll(200+i,3)+(p.type>=6?1:0)+Math.Min(3,p.defects)-Math.Min(2,libraries[p.type])-(tools?1:0)-Math.Min(3,sim.skill[5]/10)-support);
 }
 public int ProjectQuote(int i){
  var p=scopes[i];return Index(BaseFees[p.type])+sim.mood+Math.Min(40,orders[5+i]*3)+(follow[i+5]>=day?5:0)+(p.features-2)*26;
 }
 public int ProspectCost(int c)=>new[]{0,3,6,15,4,0,8,10}[c];
 public string Prospect(int i,int channel){
  if(Inside||!studio||i<0||i>2||channel<0||channel>=8||PipelineStage(i)>0)return "Choose an idle studio client";
  var p=scopes[i];int cost=ProspectCost(channel);
  if(channel==0&&sim.people[5+i].satisfaction<55)return "Resolve complaints first";
  if(channel==5&&orders[i+5]<1)return "Requires a previous order";
  if(channel==6&&HQ<0&&hostTrust[11]<16)return "Meet Aditya twice or register HQ";
  if(channel==7&&delivered<1)return "Deliver a project first";
  if(FreeCapital<cost)return "Insufficient cash";
  if(cost>0)Post(2,Channels[channel],-cost,cost:cost);
  p.source=channel;p.leads++;Advance(channel==2?90:30);
  int chance=Math.Clamp(55+sim.skill[0]+sim.skill[3]/2+sim.people[5+i].satisfaction/4+cost-(channel==7?24:0),10,95);
  if(Roll(7145+p.leads*37+i*9+channel,100)>=chance){LogClient(5+i,2,Channels[channel]+" declined");return "No response. Time and cost spent.";}
  follow[5+i]=day+2;LogClient(5+i,2,Channels[channel]+" lead");
  SelectBrief(i);return "Qualified • "+Accounts[i+5];
 }
 public string ProjectStep(int i,int action){
  if(Inside||!studio||sim.lead!=i||sim.buildStage<4||sim.buildStage>6)return "Sign and select this brief first";
  var p=scopes[i];
  if(action==0&&p.review==0&&progress>0&&FreeCapital>=6){
   Post(2,"Code review",-6,cost:6);p.review=1;sim.quality+=8;p.defects=Math.Max(0,p.defects-1);Advance(60);return "Reviewed • quality +8";
  }
  if(action==1&&p.defects>0&&FreeCapital>=5){
   Post(2,"Defect fix",-5,cost:5);p.defects--;sim.quality+=6;Advance(60);return "One defect removed";
  }
  if(action==2&&sim.buildStage==6&&p.demonstrated==0){
   p.demonstrated=1;sim.people[i+5].satisfaction=Math.Min(100,sim.people[i+5].satisfaction+5);
   LogClient(i+5,2,"Demonstration");Advance(60);return "Client demo • satisfaction +5";
  }
  if(action==3&&sim.buildStage==4&&p.revision==0){
   p.revision=1;sim.estimate++;projectFee+=20;sim.deadline++;
   LogClient(i+5,2,"Change request",20);return "Added one block, one day and $20";
  }
  return "Check stage, progress, defects or funds";
 }
 void Prepayment(int i,int value){
  if(value<=0||scopes[i].prepaid!=0)return;
  scopes[i].prepaid=value;Post(2,"Client advance",value,owed:value);
 }
 void Refund(int i){
  int n=scopes[i].prepaid;
  if(n>0){Post(2,"Client refund",-n,owed:-n);scopes[i].prepaid=0;}
 }
 void Maintain(){
  for(int i=0;i<3;i++){
   var p=scopes[i];if(p.nextService==0||day<p.nextService||day>p.retainerUntil)continue;
   p.nextService+=7;
   if(!Working(1)||sim.funds[2]<6){p.retainerUntil=0;LogClient(i+5,2,"Support lapsed");continue;}
   Post(2,"Support visit",-6,cost:6);Worker(1).output++;
   if(sim.people[i+5].satisfaction>=45){Post(2,"Service renewal",15,earn:15);Contact(i+5,15,2,"Support");}
   else p.retainerUntil=0;
  }
 }
}
