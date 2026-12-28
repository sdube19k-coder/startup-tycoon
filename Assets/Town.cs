using UnityEngine;
using System.Collections.Generic;
using System.IO;

public class Town:MonoBehaviour {
 RunState s;
 float cam,clock,opened,until;
 string toast="";
 int face=2,panel=-1,walk=-1;
 bool moving,drag;
 Vector2 goal,stick;
 readonly Vector2[] stops={new(341,542),new(213,935),new(211,552),new(483,647),new(357,442),new(628,769),new(858,779),new(1498,523),new(1975,531),new(780,515)};
 readonly int[] ids={7,-1,-1,12,7,5,0,10,3,1};
 readonly string[] names={"Shyamlal","Delivery","Shelves","Customer","Shyamlal","Panditji","Arjun","Bank clerk","Kavya","Meera"};
 readonly string[] tasks={"Meet Shyamlal at SuperMart","Pick up the delivery","Fill the empty shelf","Serve the customer","Collect your wages","Lease the market stall","Buy stock from Arjun","Open your stall for sales"};
 Dictionary<string,Texture2D> images=new();
 float Scale=>Mathf.Min(Screen.width/720f,Screen.height/1280f);
 Vector2 Offset=>new Vector2(Screen.width-720*Scale,Screen.height-1280*Scale)/2;
 Vector2 Pos=>new(s.x,s.y);
 int Objective=>s.Inside?s.phase:!s.leased?(s.cash>=200?5:0):s.stock==0?(s.cash>=100?6:0):5;
 int Task=>s.leased&&s.stock>0?7:Objective;
 bool Visible(int i)=>s.Inside?i==s.phase:i==0||i>=5;
 int Near(){
  int best=-1;float dist=105;
  for(int i=0;i<10;i++)if(Visible(i)&&Vector2.Distance(Pos,stops[i])<dist){best=i;dist=Vector2.Distance(Pos,stops[i]);}
  return best;
 }
 void Start(){
  Application.runInBackground=true;Application.targetFrameRate=60;
  s=RunState.Load();Snap();
  if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-townTest")>=0)StartCoroutine(Verify());
 }
 void Snap(){cam=s.Inside?0:Mathf.Clamp(s.x-360,0,1554);goal=Pos;walk=-1;face=2;}
 void OnApplicationPause(bool pause){if(pause&&s!=null)s.Save();}
 void OnApplicationQuit(){if(s!=null)s.Save();}
 void Open(int i){goal=Pos;walk=-1;drag=false;stick=Vector2.zero;panel=i;opened=clock;moving=false;}
 void Go(int i){Open(-1);walk=i;goal=stops[i];}
 void Act(int a){
  bool inside=s.Inside;
  toast=s.Apply(a);until=clock+2;Open(-1);
  if(inside!=s.Inside)Snap();
  s.Save();
 }
 void Talk(int i){if(i==1||i==2)Act(i);else Open(i);}
 void Update(){
  clock+=Time.deltaTime;
  if(Input.GetKeyDown(KeyCode.Escape)){Open(panel<0?10:-1);return;}
  if(panel>=0)return;
  Vector2 p=(new Vector2(Input.mousePosition.x,Screen.height-Input.mousePosition.y)-Offset)/Scale;
  var center=new Vector2(127,1100);
  if(Input.GetMouseButtonDown(0)&&p.x>=0&&p.x<=720&&p.y>=0&&p.y<=1280){
   if(p.y<112){Open(10);return;}
   if(p.y<218){Go(Objective);return;}
   if(p.y>989&&p.x<250)drag=true;
   else if(p.y>990&&p.x>427){if(Near()>=0)Talk(Near());else Go(Objective);return;}
   else{
    goal=p+new Vector2(cam,0);walk=-1;
    for(int i=0;i<10;i++)if(Visible(i)&&Mathf.Abs(goal.x-stops[i].x)<84&&goal.y>stops[i].y-210&&goal.y<stops[i].y+40){Go(i);break;}
   }
  }
  if(!Input.GetMouseButton(0)&&drag){drag=false;goal=Pos;}
  stick=drag?Vector2.ClampMagnitude((p-center)/70,1):Vector2.zero;
  var dir=stick+new Vector2((Input.GetKey(KeyCode.D)?1:0)-(Input.GetKey(KeyCode.A)?1:0),(Input.GetKey(KeyCode.S)?1:0)-(Input.GetKey(KeyCode.W)?1:0));
  if(dir.magnitude>.1f){walk=-1;goal=Pos+dir.normalized*120;}
  else if(drag)goal=Pos;
  if(Input.GetKeyDown(KeyCode.E)||Input.GetKeyDown(KeyCode.Space)){if(Near()>=0)Talk(Near());else Go(Objective);return;}
  goal.x=Mathf.Clamp(goal.x,s.Inside?198:285,s.Inside?510:2010);
  goal.y=Mathf.Clamp(goal.y,s.Inside?400:495,s.Inside?972:804);
  var next=Vector2.MoveTowards(Pos,goal,Time.deltaTime*345);
  var delta=next-Pos;moving=delta.sqrMagnitude>.001f;
  if(moving)face=Mathf.Abs(delta.x)>Mathf.Abs(delta.y)?(delta.x<0?1:3):(delta.y<0?2:0);
  s.x=next.x;s.y=next.y;
  cam=Mathf.Lerp(cam,s.Inside?0:Mathf.Clamp(s.x-360,0,1554),1-Mathf.Exp(-10*Time.deltaTime));
  if(walk>=0&&Vector2.Distance(Pos,goal)<79)Talk(walk);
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
  font.fontSize=size;var r=new Rect(x,y+2,w,h);
  font.normal.textColor=C("07142CAA");GUI.Label(r,t,font);r.y-=2;
  font.normal.textColor=C(color);GUI.Label(r,t,font);
 }
 void Person(string key,float x,float y,float h,bool player=false){
  var tex=Img(key);float w=h*tex.width/tex.height;
  Box(x-w*.6f,y-11,w*1.2f,20,"28122150",10);
  if(player){Box(x-44,y-10,88,21,"FFCF39",11);Box(x-40,y-8,80,16,"654228",9);}
  GUI.DrawTexture(new Rect(x-w/2,y-h-(player&&moving?Mathf.Abs(Mathf.Sin(clock*14))*9:0),w,h),tex);
 }
 void Marker(float x,float y,string label,bool active){
  if(active)y+=5*Mathf.Sin(clock*4);
  float w=label.Length*13+34;
  Box(x-w/2,y,w,42,active?"FFCA19":"0C1835E8",18);
  Txt(label,x-w/2,y,w,42,21,active?"10203B":"FFFFFF");
 }
 void OnGUI(){
  GUI.matrix=Matrix4x4.TRS(Offset,Quaternion.identity,Vector3.one*Scale);
  GUI.BeginGroup(new Rect(0,0,720,1280));
  GUI.DrawTexture(new Rect(-cam,0,s.Inside?720:2274,1280),Img(s.Inside?"shop":"city"));
  if(s.Inside&&s.phase>=3)for(int i=0;i<4;i++){Box(15+28*i,551-23*i,25,50,"EF5631",4);Box(17+28*i,563-23*i,21,17,"FFE292",2);}
  if(s.Inside&&s.phase!=4)Person("npc7",360,434,155);
  for(int i=0;i<10;i++)if(Visible(i)){
   float x=stops[i].x-cam,y=stops[i].y;
   if(x< -100||x>820)continue;
   if(ids[i]>=0)Person("npc"+ids[i],x,y,s.Inside?180:142);
   string label=i==5&&s.leased?"My stall  Lv. "+(s.level+1):names[i];
   if(x>65&&x<655)Marker(x,y-(ids[i]<0?75:s.Inside?229:191),(Objective==i?"!  ":"")+label,Objective==i);
  }
  Person("h"+face,s.x-cam,s.y,s.Inside?194:155,true);
  if(s.phase==2){GUI.DrawTextureWithTexCoords(new Rect(s.x+(face==1?-68:0),s.y-114,68,65),Img("shop"),new Rect(31/941f,1-1218/1672f,115/941f,110/1672f));}
  Card(18,22,684,83);
  GUI.DrawTexture(new Rect(25,25,76,76),Img("face"));
  Txt("Sushil",102,26,110,70,28);Txt("Day "+s.day,226,26,124,70,25);
  Box(361,36,228,54,"09162E");Txt("$  "+s.cash,361,36,228,54,32,"FFDA45");
  for(int k=0;k<3;k++)Box(623,47+k*12,40,5,"FFFFFF",2);
  Card(22,124,676,78);
  Txt(tasks[Task],30,125,531,76,27,"FFDC54");
  var diff=stops[Objective]-Pos;
  Txt(diff.magnitude<105?"Here":(diff.x<0?"<  ":"")+Mathf.CeilToInt(diff.magnitude/70)+" m"+(diff.x>=0?"  >":""),550,125,137,76,23);
  Box(31,1004,192,192,"0D1D3A91",96);Box(45,1018,164,164,"ACCCF846",82);
  Box(82+stick.x*53,1055+stick.y*53,90,90,"F3F7FFAB",45);
  Card(447,1048,245,105,true);
  Txt(Near()<0?"Go to task":Near()==1?"Pick up":Near()==2?"Stock":"Talk",447,1048,245,105,32,"101A32");
  if(until>clock&&toast!=""){Box(60,876,600,70,"0F213DF0");Txt(toast,60,876,600,70);}
  if(panel>=0)Popup();
  GUI.EndGroup();
 }
 bool Button(string label,float y,bool gold=true){
  var rect=new Rect(89,y,542,85);
  Card(89,y,542,85,gold);Txt(label,89,y,542,85,28,gold?"0B1835":"FFFFFF");
  return GUI.Button(rect,"",GUIStyle.none);
 }
 void Popup(){
  Box(0,0,720,1280,"050C21CA",0);
  if(panel==10){
   Card(44,155,632,985);
   Txt("Startup Tycoon",50,181,620,88,48,"FFD42C");
   Txt("Day "+s.day+"   /   "+s.shifts+" shifts   /   "+s.sales+" sales\nStock  "+s.stock+"      Loan  "+s.debt+(s.debt>0?" due day "+s.due:""),65,282,590,104);
   if(Button("Return to town",412))Open(-1);
   if(Button("Track current task",520,false))Go(Objective);
   if(Button("Visit SuperMart",628,false))Go(s.Inside?s.phase:0);
   if(Button("Save game",736,false)){s.Save();Open(-1);toast="Saved";until=clock+2;}
   if(Button("Start over",844,false))Open(11);
   Txt("Tap to walk   •   WASD to move\nE to interact   •   Esc to pause",55,961,610,108,23);
   return;
  }
  if(panel==11){
   Card(45,420,630,412);Txt("Replace this save?",60,454,600,80,34);
   if(Button("Restart",570)){s=new RunState();Snap();s.Save();Open(-1);}
   if(Button("Cancel",690,false))Open(10);
   return;
  }
  float jump=1-Mathf.Clamp01((clock-opened)*3.6f);
  Person("h3",186,783,530);
  Person("npc"+ids[panel],514+340*jump,785-90*Mathf.Sin(jump*Mathf.PI),545);
  Card(35,733,650,panel==5&&s.leased&&s.level<3?499:427);
  Txt(names[panel],50,753,620,60,36,"FFDC44");
  string line="",choice="Continue";int action=panel;
  switch(panel){
   case 0:line="Can you help with a delivery? Stock the shelf and ring up a customer for $50.";choice="Accept shift";break;
   case 3:line="I’ll take a box of cereal, please. Can I pay here?";choice="Check out";break;
   case 4:line="Everything’s in order. Here’s your pay for today!";choice="Collect $50";break;
   case 5:
    if(!s.leased){line="This corner gets the morning crowd. Rent the stall for $200. Stock costs another $100.";choice="Lease for $200";}
    else{
     line=s.stock+" items left. Sell for $"+(18+s.level*2)+" each."+(s.day%3==0?" A rival is discounting today.":"");
     action=7;choice="Trade for one day";
     if(s.level<3&&Button("Upgrade   $"+80*(s.level+1),1024,false)){Act(8);return;}
    }break;
   case 6:line="I can bring you ten items for $100. You’ll need your own stall first.";choice="Buy 10 items   $100";break;
   case 7:action=9;line=s.debt==0?"Borrow $100 today. Repay $110 on day "+(s.day+3)+". The $10 fee is fixed.":"Your $110 repayment is due on day "+s.due+".";choice=s.debt==0?"Confirm loan":"Repay $110";break;
   case 8:line="Panditji has a stall beside the cart. Let me show you the way.";choice="Find the stall";action=15;break;
   case 9:line="Shyamlal pays $50 a shift. Four shifts will cover your lease and first stock.";choice="Find SuperMart";action=16;break;
  }
  Txt(line,77,809,566,110,25);
  if(Button(choice,927)){if(action>=15)Go(action==15?5:0);else Act(action);return;}
  if(Button("Back",panel==5&&s.leased&&s.level<3?1120:1040,false))Open(-1);
 }
 void Capture(string file){
  var frame=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);
  frame.ReadPixels(new Rect(0,0,Screen.width,Screen.height),0,0);frame.Apply();
  File.WriteAllBytes(Path.Combine(Application.dataPath,"..","..",file+".png"),frame.EncodeToPNG());Destroy(frame);
 }
 System.Collections.IEnumerator Verify(){
  var original=s;
  s=new RunState();Snap();
  yield return new WaitForSeconds(.5f);
  yield return new WaitForEndOfFrame();Capture("Plaza");
  for(int step=0;step<=4;step++){
   Go(step);
   float end=clock+6;
   while(walk>=0&&clock<end)yield return null;
   if(walk>=0)throw new System.Exception("Unreachable "+step);
   yield return new WaitForSeconds(.4f);
   yield return new WaitForEndOfFrame();Capture("Shift"+step);
   if(panel>=0)Act(step);
  }
  Debug.Log("Shift test cash "+s.cash+" day "+s.day+" phase "+s.phase);
  s=original;Snap();Application.Quit();
 }
}


