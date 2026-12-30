using UnityEngine;
using static UnityEngine.Mathf;
using static RunState;
public partial class Town {
 Workplace room;
 readonly System.Collections.Generic.List<Workplace> pool=new();
 Workplace RoomFor(int k){
  int at=pool.FindIndex(w=>w.Kind==k);
  if(at>=0){var reuse=pool[at];pool.RemoveAt(at);reuse.root.gameObject.SetActive(true);return reuse;}
  return new Workplace(k,RoomName(k));
 }
 int venue,destination,slot,selection,station=-1,acting=-1,confirm=-1,ordinal,guest,routeLeg;
 Vector3 here,aim,walker,stepDelta;
 float actionStart,angle,guestWait,nextVisitor,visitorSpeed,roomStart;
 bool visitorActive;
 string result="";
 static readonly string[] hostNames={"","Meera","Arjun","Kavya","Rohan","Builder","Stylist","Nisha","Rohan","Consultant","Kavya","Aditya","Arjun","Bank clerk","Shyamlal","Manager"};
 static readonly int[] hosts={0,9,6,8,0,5,3,9,6,7,8,7,6,7,0,8};
 readonly Citizen[] specialists=new Citizen[16];
 Citizen hostActor;
 Citizen StaffMember(int k){
  int id=k switch{4 or 8=>2,5=>11,7=>6,9=>14,11=>4,15=>15,_=>-1};
  if(id<0)return locals[hosts[k]];
  if(specialists[id]==null)specialists[id]=new Citizen(id);
  return specialists[id];
 }
 static readonly int[] addresses={0,780,945,1975,350,508,624,1310,1805,1608,1900,1723,867,1498,698,1388};
 static string RoomName(int k)=>k<11?Industries[k]:new[]{"Studio","Depot","Bank","Branch","Head office"}[k-11];
 static Vector2 Door(int k)=>new(addresses[k],k is 4 or 5 or 7 or 8 or 10?1458:k is 12 or 14?684:557);
 void DirectoryPanel(){
  Sheet("City directory","Choose a location to walk inside");
  for(int i=1;i<=15;i++){
   bool owned=i<=10?s.Site(i)>=0:i==11?s.studio:i==12?s.desk:i==13||i==14&&s.outlets.Exists(o=>o.kind==0&&!o.closed)||i==15&&s.HQ>=0;
   if(Tap(RoomName(i),54+(i-1)%3*205,220+(i-1)/3*120,196,owned,103)){VisitPlace(i);return;}
  }
  Txt("Gold marks your locations and City Bank. You can also visit before investing.",64,842,592,131,24,"FFDA53");
  if(Button("Back to street",1052,false))Open(-1);
 }
 void VisitPlace(int k){
  if(s.Inside)return;
  Open(-1);destination=k;goal=Door(k);
 }
 void EnterRoom(int k,bool resume=false){
  Open(-1);venue=k;room=RoomFor(k);roomStart=clock;
  path.Clear();pathIndex=0;here=aim=new(0,0,-3.62f);angle=180;selection=0;station=acting=confirm=-1;result="";
  ClearCrew();hostTask=0;hostPace=0;hostClock=clock+1.1f;hostActor=StaffMember(k);visitor=null;slot=k==14?s.outlets.FindIndex(o=>!o.closed&&o.kind==0):s.outlets.FindIndex(o=>o.kind!=11&&!o.closed);
  if(resume){
   selection=Clamp(s.venueItem,0,2);
   if(s.venueSlot>=0&&s.venueSlot<s.outlets.Count&&!s.outlets[s.venueSlot].closed)slot=s.venueSlot;
  }else s.visitsBySite[k]++;
  s.currentVenue=k;s.venueSlot=slot;s.venueItem=selection;ordinal=s.visitsBySite[k];visitorActive=false;nextVisitor=clock+.35f;
  foreach(var person in locals)if(person!=null)person.root.gameObject.SetActive(false);
  courier.root.gameObject.SetActive(false);commuter.root.gameObject.SetActive(false);
  s.Save();
 }
 void ExitRoom(){
  ClearCrew();
  if(visitor!=null)visitor.root.gameObject.SetActive(false);
  hostActor.root.gameObject.SetActive(false);
  room.root.gameObject.SetActive(false);pool.Add(room);
  if(pool.Count>2){pool[0].Dispose();pool.RemoveAt(0);}
  s.currentVenue=0;s.Save();room=null;venue=0;stepDelta=travel=Vector2.zero;
  courier.root.gameObject.SetActive(false);commuter.root.gameObject.SetActive(false);
  Snap();Open(-1);
 }
 readonly System.Collections.Generic.List<Vector3> path=new();
 int pathIndex;
 Vector3 Approach(int i)=>room.plan.Stand(i);
 void Route(Vector3 end,int i){
  pathIndex=0;
  if(!room.plan.Path(here,end,path)){result="No clear route";station=-1;aim=here;return;}
  station=i;aim=path[0];result="";
 }
 void ApproachDesk(int i)=>Route(Approach(i),i);
 bool NeedsGuest(int i)=>venue switch{1 or 2 or 3 or 5 or 8 or 10=>i==(venue==1?2:1),4 or 6 or 9=>i==2,7=>i==0,_=>false};
 void CompleteAction(){
  int i=acting;acting=-1;
  bool ready=visitorActive&&routeLeg==2;
  if(NeedsGuest(i)&&!ready){result=s.Attended(venue)?"Wait for the next visitor at reception":"Closed for visitors";return;}
  int prior=s.sim.journal.Count;
  result=s.AtStation(venue,i,slot,selection,ready&&NeedsGuest(i)?guest:-1);
  if(ready&&NeedsGuest(i)&&(prior!=s.sim.journal.Count||result.StartsWith("No conversion")||result.StartsWith("Deliver within")||result.StartsWith("Build by")||result.StartsWith("Repair authorized")||result.StartsWith("Checkout tomorrow"))){
   bool seated=venue==1&&i==2&&result.StartsWith("Table occupied");routeLeg=seated?5:3;guestWait=seated?7:0;
  }
  Chime(prior!=s.sim.journal.Count);s.Save();
 }
 void RoomInput(){
  stepDelta=Vector3.zero;
  if(acting>=0){if(clock-actionStart>=.88f)CompleteAction();return;}
  if(Input.GetKeyDown(KeyCode.Escape)){if(confirm>=0)confirm=-1;else ExitRoom();return;}
  if(confirm>=0)return;
  Vector2 p=(new Vector2(Input.mousePosition.x,Screen.height-Input.mousePosition.y)-Offset)/Scale;
  if(Input.GetMouseButtonDown(0)&&clock-roomStart>.23f&&p.y>185&&p.y<959){
   float nearest=99;int index=-1;
   for(int j=0;j<5;j++){
    float d=Vector2.Distance(MarkAt(j),p);
    if(d<nearest){nearest=d;index=j;}
   }
   if(index>=0){ApproachDesk(index);return;}
   var ray=eye.ScreenPointToRay(Input.mousePosition);
   var pt=ray.GetPoint(-ray.origin.y/ray.direction.y)-Workplace.origin;
   pt.y=0;
   for(int i=0;i<5;i++)if(Vector3.Distance(room.plan.Point(i),pt)<1.12f){ApproachDesk(i);return;}
   Route(pt,-1);
  }
  Vector3 axis=new(Input.GetAxisRaw("Horizontal"),0,Input.GetAxisRaw("Vertical"));
  if(axis.sqrMagnitude>.04f){
   path.Clear();pathIndex=0;station=-1;
   var dir=axis.normalized*Min(.14f,Time.deltaTime*2.3f);aim=here;
   if(room.plan.Clear(aim+Vector3.right*dir.x))aim.x+=dir.x;
   if(room.plan.Clear(aim+Vector3.forward*dir.z))aim.z+=dir.z;
  }
  if(Input.GetKeyDown(KeyCode.E)||Input.GetKeyDown(KeyCode.Space)){
   int closest=4;
   for(int j=0;j<4;j++)if(Vector3.Distance(here,Approach(j))<Vector3.Distance(here,Approach(closest)))closest=j;
   ApproachDesk(closest);
  }
  if((aim-here).sqrMagnitude<.0025f&&pathIndex+1<path.Count)aim=path[++pathIndex];
  float dist=Vector3.Distance(here,aim);
  pace=MoveTowards(pace,Min(2.34f,Sqrt(11*dist)),Time.deltaTime*6);
  var next=Vector3.MoveTowards(here,aim,pace*Time.deltaTime);stepDelta=next-here;here=next;
  if(stepDelta.sqrMagnitude>.000001f)angle=Atan2(-stepDelta.x,-stepDelta.z)*Rad2Deg;
  if(station>=0&&pathIndex+1>=path.Count&&Vector3.Distance(here,aim)<.035f){
   angle=room.plan.Heading(station)+180;
   confirm=station;station=-1;pace=0;
  }
 }
 Vector2 MarkAt(int i){
  var p=ScreenAt(Workplace.origin+(i==4?room.plan.Host+Vector3.up*2.34f:room.plan.Point(i)+Vector3.up*1.89f));
  if(i<4&&room.plan.Point(i).z<0)p.y+=137;
  p.y=Clamp(p.y,209,930);p.x=Clamp(p.x,94,626);
  return p;
 }
 string WorkLabel(int i){
  if(i==4)return s.Attended(venue)?hostNames[venue]:"Off duty";
  if(venue<=10)return Actions[venue].Split('|')[i];
  if(venue==11)return new[]{"Client brief","Quote +$5",s.sim.buildStage switch{0=>"Choose brief",1=>"Discovery",2=>"Propose",3=>"Accept",4=>"Build 3h",5=>"Test",6=>"Deliver",7=>"Invoice",_=>"Support"},"Tools $90"}[i];
  if(venue==12)return new[]{"Order stock","Supplier","Buy lot","Sell lot"}[i];
  if(venue==13)return new[]{s.debt>0?"Repay loan":"Borrow $100","Deposit $100","Draw $25","Repay $25"}[i];
  if(venue==14)return new[]{"Fill shelves","Raise price","Serve","Auto orders"}[i];
  return new[]{"Ownership","Send to HQ","Fund site","Acquisition"}[i];
 }
 string ContextLine(){
  if(venue<=10){
   int index=s.Site(venue);if(index<0)return "Visit only • setup "+Money(Setup[venue])+" + $150";
   var o=s.outlets[index];var v=s.MeasuresAt(o);var labels=Measures[venue].Split('|');
   return labels[0]+" "+v[0]+"    "+labels[1]+" "+v[1]+"    "+labels[2]+" "+v[2]+"    "+labels[3]+" "+v[3];
  }
  if(venue==11)return ProductsIT[s.scopes[s.sim.buildStage==0?selection:s.sim.lead].type]+"  /  "+s.Stage+"  /  "+s.progress+" blocks";
  if(venue==12)return Dealers[s.supplier]+" • "+AssetsList[selection]+"   "+s.lots[selection]+" lots • "+s.stock+" retail units";
  if(venue==13)return "Loan "+Money(s.debt)+"    Credit line "+Money(s.line)+"    Savings "+Money(s.invested);
  return slot<0?"No eligible location":s.AccountName(s.outlets[slot].id)+"  /  Funds "+Money(s.sim.funds[s.outlets[slot].id]);
 }
 void RoomHUD(){
  Card(17,20,686,83);Txt(RoomName(venue),25,26,226,66,29,"FFDB54");Txt("D"+s.day+"  "+s.TimeLabel,259,26,215,66,25);Txt(Money(s.cash),480,26,213,66,29);
  Box(22,119,676,62,"0B2038EF");Txt(ContextLine(),29,122,662,49,21);
  if(confirm!=4)for(int j=0;j<5;j++){
   var q=MarkAt(j);string label=WorkLabel(j);
   float width=Min(216,Max(107,label.Length*12+30));
   float x=Clamp(q.x,width*.5f+9,711-width*.5f);
   bool active=station==j||acting==j||confirm==j;
   Box(x-width/2,q.y-23,width,46,active?"FFC22F":"10203EE5",17);
   Txt(label,x-width/2,q.y-22,width,42,19,active?"162037":"FFFFFF");
  }
  if(confirm>=0){
   if(confirm==4&&s.Attended(venue)&&Tap(DeskLabel(),64,801,592)){result=s.DeskService(venue,slot);s.Save();confirm=-1;return;}
   Card(28,904,664,330);
   string caption=confirm==4?hostNames[venue]+"   /   Rapport "+s.hostTrust[venue]+"%":WorkLabel(confirm);
   Txt(caption,50,917,620,63,30,"FFCC48");
   string msg=confirm==4?Greeting():venue<=10?tips[venue]:WorkDetails(confirm);
   Txt(msg,57,979,606,125,23);
   if(Tap("Cancel",53,1115,290))confirm=-1;
   if(Tap(confirm==4?"Meet 15 min":"Confirm",365,1115,295,true)){acting=confirm;confirm=-1;actionStart=clock;}
   return;
  }
  Box(25,960,670,105,"0D203BEF");
  string line=acting>=0?"Working…":result!=""?result:station>=0?"Walking to "+WorkLabel(station):visitorActive&&routeLeg==2?Accounts[guest]+" is waiting • "+CeilToInt(guestWait)+"s":"Tap a station or walk with WASD and press E";
  Txt(line,45,966,630,87,23,"FFE394");
  if(acting>=0)return;
  if(Tap("Leave",35,1083,201))ExitRoom();
  else if(Tap("Wait 1h",250,1083,216)){s.Advance(60);s.Save();result="";}
  else if(Tap(venue is 11 or 12?"Next item":venue>=14?"Next site":"Help",480,1083,206,true)){
   if(venue is 11 or 12){selection=(selection+1)%3;s.venueItem=selection;result=ContextLine();}
   else if(venue>=14&&slot>=0){for(int i=0;i<s.outlets.Count;i++){slot=(slot+1)%s.outlets.Count;var o=s.outlets[slot];if(!o.closed&&(venue==14?o.kind==0:o.kind!=11))break;}s.venueSlot=slot;result=ContextLine();}
   else result=venue<=10?tips[venue]:"Bank services available from 09:00 to 17:00";
  }
  if(room!=null&&OnShift()!=null&&Tap(RunState.TeamNames[venue]+"   /   "+(OnShift().lastTask??"On shift"),45,1182,630,false,63)){
   var o=OnShift();result=RunState.Roles[venue]+" • "+o.output+" tasks • shift ends "+(o.shiftStart+8)+":00";
  }
  else if(room!=null&&OnShift()==null)Txt("Staff   "+s.StaffStart(venue)+":00 – "+s.StaffEnd(venue)+":00     /     "+(s.Attended(venue)?"On duty":"Off duty"),45,1182,630,63,22);
 }
 string DeskLabel(){
  if(venue<=10&&s.Site(venue)<0)return "Open here   "+Money(Setup[venue])+" + $150 reserve";
  if(venue==11)return !s.studio?"Launch studio   $80":s.Worker(1)==null?"Hire developer   $35 + "+Money(s.Expected(1))+" daily":"Train developer   $15";
  if(venue==12)return "Negotiate delayed orders   /   30 min";
  if(venue==13)return "File and pay tax   "+Money(s.levy);
  if(venue==14)return "Hire manager   $35 + $14 daily";
  if(venue==15)return s.HQ<0?"Register group   $500 + $150 reserve":"Fund subsidiary   $50";
  if(venue==7)return "Train with Nisha   $6";
  return "Adjust quote   /   Current "+Money(s.outlets[s.Site(venue)].price);
 }
 string Greeting(){
  if(!s.Attended(venue))return "Come back when the desk is staffed.";
  if(s.metDay[venue]==s.day)return "We’ve already caught up today. Come back tomorrow.";
  if(s.hostTrust[venue]>=16)return "I know someone who might be interested. Let me introduce you.";
  return venue switch{7=>"I can coach you for an hour. A regular workout improves recovery after a long day.",8=>"Diagnose the car first. You need two spare parts and two repair sessions.",5=>"Get a quote signed before building. Check safety before each stage.",2=>"Load once and check the fuel. Late trips lose half the base fee.",10=>"Clean first, take bookings after noon and collect after the overnight stay.",1=>"Prepare food in pairs. I’ll send guests over when a table opens.",12=>"Pick a supplier first. Check transit times before agreeing to a delivery.",13=>"Check your cash before borrowing. The credit line collects every week.",11=>"Choose a client brief, then use the workstation to move the project forward.",_=>"Let’s talk about the business. Come back regularly and I can introduce new clients."};
 }
 string WorkDetails(int i){
  if(venue==11)return i==0?"Select "+ProductsIT[s.scopes[selection].type]+" and meet the client.":s.Stage+"   /   Quote "+Money(s.sim.priceOffer)+"   /   Budget "+Money(s.sim.clientBudget);
  if(venue==12)return i==0?"Mixed case • "+Money(s.CasePrice(1,true))+" • delayed delivery":AssetsList[selection]+"  /  Cost "+Money(s.Rate(selection,s.day)+s.Freight)+"  /  Bid "+Money(s.ExitPrice(selection));
  if(venue==13)return "Loan "+Money(s.debt)+" • Current rate "+s.sim.rate+"% • Credit "+s.Credit;
  if(venue==15&&i==3)return "Purchase for "+Money(s.TakeoverPrice)+" plus $150 reserve";
  return ContextLine();
 }
}
