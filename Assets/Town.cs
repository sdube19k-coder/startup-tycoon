using UnityEngine;
using System.Collections.Generic;
using System.IO;

public partial class Town:MonoBehaviour {
 RunState s;
 float clock,opened,until,pace;
 string toast="";
 int panel=-1,walk=-1;
 bool drag,manual;
 Vector2 goal,stick;
 readonly Vector2[] stops={new(341,542),new(198,924),new(223,559),new(483,647),new(357,442),new(698,670),new(868,700),new(1498,523),new(1975,531),new(780,515)};
 readonly int[] ids={7,-1,-1,12,7,5,0,10,3,1};
 readonly string[] names={"Shyamlal","Delivery","Shelves","Customer","Shyamlal","Panditji","Arjun","Bank clerk","Kavya","Meera"};
 readonly string[] tasks={"Meet Shyamlal at SuperMart","Pick up the delivery","Fill the empty shelf","Serve the customer","Collect your wages","Lease the market stall","Buy stock from Arjun","Open your stall for sales"};
 Dictionary<string,Texture2D> images=new();
 float Scale=>Mathf.Min(Screen.safeArea.width/720f,Screen.safeArea.height/1280f);
 Vector2 Offset=>new Vector2(Screen.safeArea.center.x-360*Scale,Screen.height-Screen.safeArea.center.y-640*Scale);
 Vector2 Pos=>new(s.x,s.y);
 int Objective=>s.route&&!s.Inside?6:s.Home?0:s.Own?s.phase==5?2:3:s.Inside?s.phase:!s.leased?(s.cash>=200?5:0):s.stock==0?(s.cash>=6?6:0):5;
 int Task=>s.Inside?Objective:s.leased&&s.stock>0?7:Objective;
 bool Visible(int i)=>s.Home?false:s.Own?i==Objective:s.Inside?i==s.phase:i==0||i>=5;
 int Near(){
  int best=-1;float dist=105;
  for(int i=0;i<10;i++)if(Visible(i)&&Vector2.Distance(Pos,stops[i])<dist){best=i;dist=Vector2.Distance(Pos,stops[i]);}
  return best;
 }
 void Start(){
  Application.runInBackground=testing;Application.targetFrameRate=60;
  RunState.LoadRules();CreateWorld();s=testing?new RunState():RunState.Load();SetupWeek();Snap();
  if(!testing&&!s.Inside&&s.currentVenue>0&&s.currentVenue<=15)EnterRoom(s.currentVenue,true);
  if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-townTest")>=0)StartCoroutine(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-venueTest")>=0?VerifyVenues():Verify());
 }
 void Snap(){goal=Pos;walk=-1;yaw=180;manual=false;}
 void OnApplicationPause(bool pause){if(s==null||testing)return;if(pause)s.Save();else if(room==null)Settle();else{result=s.Offline(System.DateTime.UtcNow.Ticks);s.Save();}}
 void OnApplicationQuit(){if(s!=null)s.Save();}
 void Open(int i){destination=0;pace=0;goal=Pos;walk=-1;drag=false;stick=Vector2.zero;panel=i;opened=clock;manual=false;}
 void Go(int i){Open(-1);walk=i;goal=stops[i];}
 void Act(int a){
  bool inside=s.Inside;
  int day=s.day;
  toast=s.Apply(a);until=clock+2;Open(-1);
  if(inside!=s.Inside)Snap();
  if(s.day!=day||a==7||a==4||a==14||a>=30||a==15){report=toast;Open(16);}
  Chime(s.day!=day);
  s.Save();
 }
 void Talk(int i){
  note="";if(s.Own){Open(s.phase==5?22:25);return;}
  if(i==6&&s.leased&&!s.route){Open(21);return;}
  if(i==1||i==2){if(Vector2.Distance(Pos,stops[i])>22){Go(i);return;}Open(-1);handling=i;started=clock;return;}
  Open(i);
 }
 void Update(){
  travel=Vector2.zero;clock+=Time.deltaTime;
  if(room!=null){RoomInput();return;}
  if(handling!=0){if(clock-started>.72f){int done=handling;handling=0;Act(done);}return;}
  if(s.Home)return;
  if(destination>0&&panel<0&&Vector2.Distance(Pos,Door(destination))<24){EnterRoom(destination);return;}
  if(Input.GetKeyDown(KeyCode.Escape)){Open(panel<0?10:-1);return;}
  if(panel>=0||s.Home)return;
  Vector2 p=(new Vector2(Input.mousePosition.x,Screen.height-Input.mousePosition.y)-Offset)/Scale;
  var center=new Vector2(127,1100);
  if(Input.GetMouseButtonDown(0)&&!s.Inside&&p.x>560&&p.y>=1194&&ClosestDoor()>0){VisitPlace(ClosestDoor());return;}
  if(Input.GetMouseButtonDown(0)&&panel<0&&!s.Inside&&p.y>1194&&p.x<164){Open(70);return;}
  if(Input.GetMouseButtonDown(0)&&p.y>220)destination=0;
  if(Input.GetMouseButtonDown(0)&&p.x>=0&&p.x<=720&&p.y>=0&&p.y<=1280){
   if(p.y>1184){Open(10);return;}
   if(p.y<112){Open(10);return;}
   if(p.y<218){Go(Objective);return;}
   if(p.y>989&&p.x<250)drag=true;
   else if(p.y>990&&p.x>427){if(Near()>=0)Talk(Near());else Go(Objective);return;}
   else{
    goal=Ground(p);walk=-1;
    for(int i=0;i<10;i++)if(Visible(i)&&Hit(i,p)){Go(i);break;}
   }
  }
  if(!Input.GetMouseButton(0)&&drag){drag=false;goal=Pos;}
  stick=drag?Vector2.ClampMagnitude((p-center)/70,1):Vector2.zero;
  var dir=stick+new Vector2((Input.GetKey(KeyCode.D)?1:0)-(Input.GetKey(KeyCode.A)?1:0),(Input.GetKey(KeyCode.S)?1:0)-(Input.GetKey(KeyCode.W)?1:0));
  if(dir.magnitude>.1f){destination=0;walk=-1;var axis=Quaternion.Euler(0,eye.transform.eulerAngles.y,0)*new Vector3(dir.x,0,-dir.y);goal=Pos+new Vector2(axis.x,-axis.z).normalized*120;}
  else if(drag||manual)goal=Pos;
  manual=dir.magnitude>.1f;
  if(Input.GetKeyDown(KeyCode.E)||Input.GetKeyDown(KeyCode.Space)){if(Near()>=0)Talk(Near());else Go(Objective);return;}
  float maxSpeed=manual&&Input.GetKey(KeyCode.LeftShift)?226:s.phase==2?113:143;
  float braking=Mathf.Sqrt(2*750*Mathf.Max(0,Vector2.Distance(Pos,goal)));
  pace=Mathf.MoveTowards(pace,Mathf.Min(maxSpeed,braking),Time.deltaTime*750);
  var next=Navigate(Time.deltaTime*pace);
  var delta=next-Pos;travel=delta;

  s.x=next.x;s.y=next.y;

  if(walk>=0&&Vector2.Distance(Pos,goal)<(walk==1||walk==2?18:79))Talk(walk);
 }
 Texture2D Img(string key){
  if(!images.ContainsKey(key))images[key]=Resources.Load<Texture2D>(key);
  return images[key];
 }
 static Color C(string hex){Color c;ColorUtility.TryParseHtmlString("#"+hex,out c);return c;}
 void Box(float x,float y,float w,float h,string col,float r=22){
  GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,C(col),0,r);
 }
 void Card(float x,float y,float w,float h,bool gold=false){
  Box(x,y+5,w,h,"070F24BB");Box(x,y,w,h,gold?"FFF1A2":"8BA4C9");
  Box(x+2,y+2,w-4,h-4,gold?"F49A04":"101D36",20);
  Box(x+4,y+4,w-8,h-11,gold?"FFCA19":"203657",18);
 }
 GUIStyle font;
 void Txt(string t,float x,float y,float w,float h,int size=26,string color="FFFFFF"){
  font??=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter,fontStyle=FontStyle.Bold,wordWrap=true};
  font.fontSize=s.large&&size<=28?size+3:size;var r=new Rect(x,y+2,w,h);
  font.normal.textColor=C("07142CAA");GUI.Label(r,t,font);r.y-=2;
  font.normal.textColor=C(color);GUI.Label(r,t,font);
 }
 void Marker(float x,float y,string label,bool active){
  if(active&&!s.reduce)y+=5*Mathf.Sin(clock*4);
  float w=label.Length*13+34;
  Box(x-w/2,y,w,42,active?"FFCA19":"0C1835E8",18);
  Txt(label,x-w/2,y,w,42,21,active?"10203B":"FFFFFF");
 }
 void OnGUI(){
  GUI.matrix=Matrix4x4.TRS(Offset,Quaternion.identity,Vector3.one*Scale);
  GUI.BeginGroup(new Rect(0,0,720,1280));
  if(room!=null){RoomHUD();GUI.EndGroup();return;}
  if(panel==92){FittingRoom();GUI.EndGroup();return;}
  if(s.Home){HomeScreen();GUI.EndGroup();return;}
  if(!Talking)Labels();
  if(!Talking){
  Card(18,22,684,83);
  GUI.DrawTexture(new Rect(25,25,76,76),Img("face"));
  Txt("Sushil",102,26,110,70,28);Txt("Day "+s.day+"\n"+s.TimeLabel,226,26,124,70,22);
  Box(361,36,228,54,"09162E");Txt("$  "+s.cash,361,36,228,54,32,"FFDA45");
  for(int k=0;k<3;k++)Box(623,47+k*12,40,5,"FFFFFF",2);
  Card(22,124,676,78);
  Txt(s.route&&!s.Inside?"Deliver to Arjun":s.Own?(s.phase==5?"Plan your shelves":"Checkout • "+s.Forecast+" waiting"):tasks[Task],30,125,531,76,27,"FFDC54");
  var diff=stops[Objective]-Pos;
  Txt(diff.magnitude<105?"Here":(diff.x<0?"<  ":"")+Mathf.CeilToInt(diff.magnitude/70)+" m"+(diff.x>=0?"  >":""),550,125,137,76,23);
  Box(31,1004,192,192,"0D1D3A91",96);Box(45,1018,164,164,"ACCCF846",82);
  Box(82+stick.x*53,1055+stick.y*53,90,90,"F3F7FFAB",45);
  Card(447,1048,245,105,true);
  Txt(handling!=0?"Working...":Near()<0?"Go to task":Near()==1?"Pick up":Near()==2?"Stock":"Talk",447,1048,245,105,32,"101A32");
  if(until>clock&&toast!=""){Box(60,876,600,70,"0F213DF0");Txt(toast,60,876,600,70);}
  if(!s.Inside&&ClosestDoor()>0){Card(556,1196,154,68,true);Txt("Enter",556,1196,154,68,23,"15213B");}
  if(!s.Inside){Card(12,1196,152,68,true);Txt("Places",12,1196,152,68,25,"15213B");}
  Card(172,1196,376,68);Txt(L("Phone   /   Map","Móvil   /   Mapa"),172,1196,376,68,25);
  } if(panel>=0)Popup();
  GUI.EndGroup();
 }
 bool Button(string label,float y,bool gold=true){
  var rect=new Rect(89,y,542,85);
  Card(89,y,542,85,gold);Txt(label,89,y,542,85,28,gold?"0B1835":"FFFFFF");
  return GUI.Button(rect,"",GUIStyle.none);
 }
 void Popup(){
  if(!Talking)Box(0,0,720,1280,"050C21CA",0);
  if(panel==70){DirectoryPanel();return;}
  if(panel>=50){Operations();return;}
  if(panel>=40){Portfolio();return;}
  if(panel==16){Receipt();return;}
  if(panel==17||panel==21||panel==22||panel==23){Goods(panel);return;}
  if(panel==24){Jobs();return;}if(panel==25){Counter();return;}if(panel>=30){Work();return;}
  if(panel>=10&&panel!=11){Phone();return;}
  if(panel==11){
   Card(45,420,630,412);Txt("Replace this save?",60,454,600,80,34);
   if(Button("Restart",570)){s=new RunState();SetupWeek();Snap();s.Save();Open(-1);}
   if(Button("Cancel",690,false))Open(10);
   return;
  }
  if(!s.Inside&&(panel is 6 or 7 or 8 or 9)){int venueId=panel switch{6=>12,7=>13,8=>3,_=>1};if(Button("Enter "+RoomName(venueId),407,false)){VisitPlace(venueId);return;}}
  if(panel==7||panel==8||panel==9){
   int id=panel==7?31:panel==8?32:30;
   if(Button((s.activity==id?"Resume ":"Start ")+roles[id-28]+"   /   "+rates[id-28],520)){Contract(id);return;}
  }
  if(panel==5&&s.leased){Shop();return;}
  Card(35,733,650,panel==5&&s.leased&&s.level<3?499:427);
  Txt(names[panel],50,753,620,60,36,"FFDC44");
  string line="",choice="Continue";int action=panel;
  switch(panel){
   case 0:line="Can you help with a delivery? Stock the shelf and ring up a customer for $50.";choice="Accept shift";break;
   case 3:line="I’ll take a box of cereal, please. Can I pay here?";choice="Check out";break;
   case 4:line="Everything’s in order. Here’s your pay for today!";choice="Collect $50";break;
   case 5:line="Lease $200   /   Rent $4 per day\nStock from $6 per unit. No sales means a loss.";choice="Lease for $200";break;
   case 6:if(s.route){line="Thanks for bringing Meera’s parcel. Here is your courier fee.";choice="Collect courier fee";action=14;break;}if(s.leased&&Button("Small order   5 for $50",640,false)){Act(16);return;}line="I can bring you ten items for $100. You’ll need your own stall first.";choice="Buy 10 items   $100";break;
   case 7:action=9;line=s.debt==0?"Borrow $100 today. Repay $110 day "+(s.day+3)+". Late fee $5/day up to $15.":"Your $"+s.debt+" repayment is due on day "+s.due+".";choice=s.debt==0?"Confirm loan":"Repay $"+s.debt;break;
   case 8:line="Panditji has a stall beside the cart. Let me show you the way.";choice="Find the stall";action=15;break;
   case 9:if(Button("Take a courier job",640,false)){s.route=true;s.Save();Go(6);return;}line="Shyamlal pays $50 a shift. Four shifts will cover your lease and first stock.";choice="Find SuperMart";action=16;break;
  }
  if(panel==0||panel==4||panel==5||panel==6||panel==7||panel==9){
   if(panel==0||panel==4){
    Row(-1,810,50,"Work","Duration","Wage");Row(0,862,52,"Restock & sell","4 hours","$50");
   }else if(panel==5){
    Row(-1,810,50,"Lease","Rent / day","Utilities / day");Row(0,862,52,"$200","$4",Money(2+s.level+(s.mode==2?4:0)));
   }else if(panel==7){
    Row(-1,810,50,"Loan","Due","Pay back");Row(0,862,52,Money(RunState.rules.loan),"Day "+(s.debt>0?s.due:s.day+7),Money(s.debt>0?s.debt:RunState.rules.loan+s.LoanInterest));
    Box(68,641,584,67,"0C1E3B");Txt("Late fee $5 per day, capped at $15",72,641,576,67,23);
   }else if(panel==6&&!s.route){
    Row(-1,810,50,"First step","Location","Lease");Row(0,862,52,"Rent stall","Panditji","$200");choice="Find Panditji";action=15;
   }else{
    Row(-1,810,50,"Delivery","Duration","Pay");Row(0,862,52,"Café to Arjun","3 hours",Money(40+Mathf.Min(15,(s.deliveries+1)*5)));
   }
  }else Txt(line,77,809,566,110,25);
  if(Button(choice,927)){if(action>=15)Go(action==15?5:0);else Act(action);return;}
  if(Button("Back",panel==5&&s.leased&&s.level<3?1120:1040,false))Open(-1);
 }
 void Capture(string file){
  var frame=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);
  frame.ReadPixels(new Rect(0,0,Screen.width,Screen.height),0,0);frame.Apply();
  File.WriteAllBytes(Application.isMobilePlatform?Path.Combine(Application.persistentDataPath,file+".png"):Path.Combine(Application.dataPath,"..","..",file+".png"),frame.EncodeToPNG());Destroy(frame);
 }
 bool roomFilm,filming;
 System.Collections.IEnumerator Record(){
  for(int frame=0;filming&&frame<(roomFilm?1200:720);frame++){
   yield return new WaitForEndOfFrame();
   Capture((roomFilm?"MarketFrames/Take":"Frames/Take")+""+frame.ToString("D3"));
  }
  Time.captureFramerate=0;
 }
 System.Collections.IEnumerator Verify(){
  player.CheckRig();
  foreach(var actor in locals)if(actor!=null)actor.CheckRig();
  var original=s;
  bool record=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-townClip")>=0;
  if(record){filming=true;Time.captureFramerate=24;StartCoroutine(Record());}
  s=new RunState(){intro=true};s.Init();Snap();
  yield return new WaitForSeconds(.5f);
  yield return new WaitForEndOfFrame();Capture("Plaza");
  for(int step=0;step<=4;step++){
   Go(step);
   if(step==0){yield return new WaitForSeconds(.45f);yield return new WaitForEndOfFrame();Capture("Walking");} float end=clock+8;
   while(walk>=0&&clock<end)yield return null;
   if(walk>=0)throw new System.Exception("Unreachable "+step);
   if(handling!=0){yield return new WaitForSeconds(.35f);yield return new WaitForEndOfFrame();Capture("Handling"+step);}
   while(handling!=0)yield return null;
   yield return new WaitForSeconds(.4f);
   yield return new WaitForEndOfFrame();Capture("Shift"+step);
   if(step==0){yield return new WaitForSeconds(record?3.45f:.22f);yield return new WaitForEndOfFrame();Capture("Reply");}
   if(panel>=0)Act(step);
  }
  if(s.cash!=150||s.day!=1||s.phase!=0)throw new System.Exception("Shift totals failed");
  Debug.Log("Shift test cash "+s.cash+" day "+s.day+" phase "+s.phase);
  if(record){yield return new WaitForSeconds(.65f);filming=false;yield return null;}
  foreach(int i in new[]{5,6,7,8,9}){s.x=stops[i].x;s.y=stops[i].y;Open(i);yield return new WaitForSeconds(.4f);yield return new WaitForEndOfFrame();Capture("Meet"+i);}
  VisitSquare();
  Time.timeScale=3;
  float deadline=clock+19;
  while(Vector2.Distance(Pos,Square)>1&&clock<deadline)yield return null;
  if(Vector2.Distance(Pos,Square)>1)throw new System.Exception("Crossing blocked");
  yield return new WaitForEndOfFrame();Capture("Square");
  Go(7);deadline=clock+16;
  while(walk>=0&&clock<deadline)yield return null;
  if(panel!=7)throw new System.Exception("Bank return failed");
  Debug.Log("Square round trip passed");
  Time.timeScale=1;
  s=new RunState();Act(20);yield return new WaitForEndOfFrame();Capture("Home");Act(21);
  for(int j=0;j<4;j++){s.route=true;Act(14);}
  s.Rest();Act(5);Act(16);Act(10);Go(2);deadline=clock+14;
  while((walk>=0||handling!=0)&&clock<deadline)yield return null;
  if(panel!=22)throw new System.Exception("Missing shelf panel");s.FillAll();Act(2);
  if(s.phase!=6)throw new System.Exception("Own shelves");
  yield return new WaitForEndOfFrame();Capture("Queue");
  Go(3);deadline=clock+14;while(walk>=0&&clock<deadline)yield return null;
  if(panel!=25)throw new System.Exception("Queue unreachable");
  while(s.Forecast>0)s.Checkout();Act(7);yield return new WaitForEndOfFrame();Capture("Report");
  if(!s.Balanced()||s.served==0)throw new System.Exception("Profit mismatch");
  Open(10);yield return new WaitForEndOfFrame();Capture("Phone");
  s=new RunState{cash=5000,seed=309};s.Init();s.Apply(5);s.Venture(1);s.Venture(0);s.Expand(0,false);s.Direct(0,0);s.Direct(0,1);s.Launch(1);s.Rest();s.Advance(300);
  s.Schedule(0,14);s.Schedule(2,16);s.rewards=true;s.sim.people[1].stamps=3;
  s.PlaceOrder(0,true);s.PlaceOrder(2,true);
  s.scopes[0].type=3;s.scopes[0].billing=3;
  foreach(int screen in new[]{50,52,78,53,71,72,54,56,77,79,80,81,57,58,59,60,61,62,63,64,65,66,75,67,68,69,73}){
   Visit(screen);yield return new WaitForSeconds(.25f);yield return new WaitForEndOfFrame();Capture("Operations"+screen);
  }
  groupSite=s.Site(1);s.Staffing(groupSite,0);s.Advance(120);Visit(74);
  yield return new WaitForSeconds(.3f);yield return new WaitForEndOfFrame();Capture("Operations74");
  s=new RunState{cash=2000,seed=516};s.Init();s.Launch(1);s.SiteBank(0,2);s.SiteBank(0,0);s.SiteBank(0,0);
  for(int i=0;i<3;i++)s.SiteBank(0,4);
  for(int i=0;i<24;i++)s.Rest();
  groupSite=0;Visit(76);
  yield return new WaitForSeconds(.3f);yield return new WaitForEndOfFrame();Capture("Operations76");
  if(!s.Distressed(s.outlets[0]))throw new System.Exception("No recovery scenario");
  s=new RunState{cash=4000,seed=211};s.Init();s.Venture(1);s.Employ(2);s.Advance(120);
  s.Venture(4);s.Advance(120);s.Tender(0,0);s.Venture(4);s.Rest();s.Rest();s.Apply(5);s.StartCampaign(1,0,5,2);
  teamRole=2;commodity=0;
  foreach(int screen in new[]{82,83,84}){
   Visit(screen);yield return new WaitForSeconds(.3f);yield return new WaitForEndOfFrame();Capture("Operations"+screen);
  }
  s.Venture(0);s.Venture(2);s.Venture(3);s.sim.priceOffer=s.sim.clientBudget;s.Venture(3);
  s.Tender(1,1);s.CRM(4,0);s.CRM(8,0);client=5;
  foreach(int screen in new[]{85,86}){
   Visit(screen);yield return new WaitForSeconds(.3f);yield return new WaitForEndOfFrame();Capture("Operations"+screen);
  }
  s=new RunState{cash=6000,seed=3};s.Init();s.Launch(1);s.Launch(10);s.Advance(720-s.sim.minute);
  s.Operate(1,0);s.Operate(1,1);
  for(int n=0;n<4&&s.outlets[0].used==0;n++)s.AtStation(1,2,0,0,n);
  sector=1;Visit(88);yield return new WaitForSeconds(.3f);yield return new WaitForEndOfFrame();Capture("Dining");
  s.Operate(10,0);s.Operate(10,0);
  for(int n=0;n<5&&s.outlets[1].work<2;n++)s.AtStation(10,1,1,0,n);
  sector=10;Visit(88);yield return new WaitForSeconds(.3f);yield return new WaitForEndOfFrame();Capture("Stays");
  s.Apply(5);s.Apply(6);s.Employ(0);s.Staffing(0,0);s.Staffing(1,0);
  s.lastUtc=635400000000000000L;s.Offline(s.lastUtc+System.TimeSpan.FromHours(8).Ticks);
  Visit(87);yield return new WaitForSeconds(.3f);yield return new WaitForEndOfFrame();Capture("Away");
  Visit(89);yield return new WaitForSeconds(.3f);yield return new WaitForEndOfFrame();Capture("Rivals");
  s=new RunState{cash=4000,seed=811};s.Init();s.Apply(5);s.Apply(11);s.Personal(2);s.BankAction(0);s.BankAction(2);s.BankAction(4,1);
  for(int i=0;i<5;i++)s.tags[i]=7;
  for(int j=0;j<30;j++){if(s.stock<5)s.Apply(6);s.Rest();}
  s.BankAction(4,1);s.BankAction(3);
  foreach(int screen in new[]{90,91}){Visit(screen);yield return new WaitForSeconds(.3f);yield return new WaitForEndOfFrame();Capture("Operations"+screen);}
  account=1;period=2;Visit(94);yield return new WaitForSeconds(.3f);yield return new WaitForEndOfFrame();Capture("Performance");
  s.HousingAction(1);Visit(93);yield return new WaitForSeconds(.3f);yield return new WaitForEndOfFrame();Capture("RestPlan");
  preview=1;turn=-24;Visit(92);yield return new WaitForSeconds(.45f);yield return new WaitForEndOfFrame();Capture("Wardrobe");
  Debug.Log("Owned shop test passed");
  s=original;Snap();Application.Quit();
 }
}
