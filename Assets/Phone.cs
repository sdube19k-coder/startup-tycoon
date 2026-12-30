using UnityEngine;
using System;
public partial class Town{
 bool testing=>Array.IndexOf(Environment.GetCommandLineArgs(),"-townTest")>=0;
 string report="";
 string L(string en,string es)=>s.spanish?es:en;
 AudioSource speaker;
 AudioClip ping;
 void Chime(bool reward){
  if(!s.quiet&&speaker){speaker.pitch=reward?1.3f:.85f;speaker.PlayOneShot(ping,.24f);}
#if UNITY_ANDROID && !UNITY_EDITOR
  if(reward&&s.vibrate){
   using var playerClass=new AndroidJavaClass("com.unity3d.player.UnityPlayer");
   var activity=playerClass.GetStatic<AndroidJavaObject>("currentActivity");
   activity.Call("runOnUiThread",new AndroidJavaRunnable(()=>{using var win=activity.Call<AndroidJavaObject>("getWindow");using var view=win.Call<AndroidJavaObject>("getDecorView");view.Call<bool>("performHapticFeedback",1);activity.Dispose();}));
  }
#endif
 }
 void Preferences(){Application.targetFrameRate=s.eco?30:60;QualitySettings.antiAliasing=s.eco?0:4;QualitySettings.shadows=s.eco?ShadowQuality.HardOnly:ShadowQuality.All;QualitySettings.shadowDistance=s.eco?19:48;}
 void SetupWeek(){
  if(!speaker){
   if(!GetComponent<AudioListener>())gameObject.AddComponent<AudioListener>();
   speaker=gameObject.AddComponent<AudioSource>();ping=AudioClip.Create("Register",4800,1,24000,false);
   var samples=new float[4800];for(int i=0;i<samples.Length;i++)samples[i]=Mathf.Sin(i*.19f)*Mathf.Exp(-i/850f);ping.SetData(samples,0);
  }
  s.Init();Preferences();
  if(testing)return;
  if(!s.intro&&s.day==1&&!s.Inside)s.Apply(20);
  Settle();
 }
 void Settle(){
  string msg=s.Offline(DateTime.UtcNow.Ticks);
  if(msg!=""&&s.lastAway.minutes>=15){awayPage=0;Open(87);}
  s.Save();
 }
 void HomeScreen(){
  Box(0,0,720,1280,"08152A88",0);
  Card(42,162,636,955);Txt("MARKET QUARTER",60,203,600,68,28,"FFCB38");
  Txt(L("Home","Casa"),70,281,580,85,52);
  Txt("Day "+s.day+"    /    $"+s.cash+"\n"+s.Goal,62,373,596,123,27);
  Txt(L("Leave home, then open Phone → Startups & CRM. Choose retail, software or trading. Find work for extra cash.","Toca la tarea para caminar. Trabaja con Shyamlal o entrega paquetes para Meera. Alquila el puesto y compra a Arjun."),94,506,532,207,26);
  if(Button(L("Leave home","Salir"),759))Act(21);
  if(Button("Difficulty   /   "+new[]{"Standard","Casual","Challenging"}[s.mode],870,false)){s.mode=(s.mode+1)%3;s.Save();}
  if(Button(s.spanish?"English":"Español",976,false)){s.spanish=!s.spanish;s.Save();}
 }
 void Phone(){
  Card(35,74,650,1132);
  string title=panel==10?L("Phone","Móvil"):panel==12?L("Startups & CRM","Empresas y CRM"):panel==13?L("Missions","Misiones"):panel==14?L("Map","Mapa"):panel==15?L("Settings","Ajustes"):panel==16?"Daily report":"Inventory";
  Txt(title,55,102,610,76,42,"FFD442");
  if(panel==10){
   int due=Array.FindIndex(s.reminders,d=>d>0&&d<=s.day);
   Txt(due>=0?"CRM • Call "+RunState.Accounts[due]:"Day "+s.day+"    /    $"+s.cash+"    /    Stock "+s.stock,52,182,616,70);
   string[] pages={L("Business","Negocio"),L("Missions","Misiones"),L("Map","Mapa"),L("Settings","Ajustes"),L("Inventory","Inventario")};
   for(int i=0;i<5;i++)if(Button(pages[i],266+102*i,i==0)){Visit(i==0&&!s.Inside?40:i==4?17:12+i);return;}
   if(!s.Inside&&Tap("Find work",80,780,270,true)){Open(24);return;}
   if(!s.Inside&&Tap("Operations",368,780,270,true)){Visit(50);return;}
   if(Tap("Save",80,888,270)){s.Save();Open(-1);toast="Saved";until=clock+2;return;}
   if(Tap(L("Restart","Reiniciar"),368,888,270)){Open(11);return;}
  }else if(panel==12){
   Row(-1,206,66,"Stock","Rent","Utilities","Wages");Row(0,274,77,""+s.stock,Money(s.Index(4)),Money(2+s.level+(s.mode==2?4:0)),Money(s.Payroll));
   if(!s.Inside){
    if(Button(s.leased?"Visit my shop":"Find Panditji",388)){Go(5);return;}
    if(s.leased){
     if(Button("Product prices",492,false)){note="";Open(23);return;}
     if(Button("Match lower offer   "+(s.match?"ON":"OFF"),596,false)){s.Apply(13);s.Save();}
     if(Button(s.staff==0?"Hire cashier   $35":"Switch to manual",700,false)){Act(s.staff==0?11:17);return;}
    }
   }else if(s.Own&&Button("Leave shop",390)){Act(22);return;}
   if(s.lastAway!=null&&s.lastAway.minutes>0&&Button("Last time away",934,false)){awayPage=0;Open(87);return;}
   if(s.sim.journal.Count>0&&Button("Last report",835,false)){report="";Open(16);return;}
  }else if(panel==13){
   Txt(s.Goal+"\n"+s.Effort+" points    /    $"+s.VentureProfit+" operating profit",58,202,604,124,27,"FFDA50");
   string[] items={"Work a shift","Deliver a parcel","Lease a stall","Sell 10 products","Buy an upgrade"};
   bool[] done={s.shifts>0,s.deliveries>0,s.leased,s.sales>=10,s.level>0};
   for(int i=0;i<5;i++)if(Button((done[i]?"Done   /   ":"")+items[i],350+105*i,!done[i])){Go(s.Inside?Objective:new[]{0,s.route?6:9,5,s.stock>0?5:6,5}[i]);return;}
   Txt(s.week?(s.won||s.recovered?"Goal reached":"Keep trading to recover"):"Sale 1 pt   /   Trade 2 pts   /   App 5 pts",60,899,600,99);
  }else if(panel==14){
   if(s.Inside){if(Button("Continue current task",320)){Go(Objective);return;}}
   else{
    string[] places={"SuperMart   /   Shyamlal","My stall   /   Panditji","Supply depot   /   Arjun","Bank   /   Loans","Café   /   Meera"};
    for(int i=0;i<5;i++)if(Button(places[i],220+105*i,i==0)){Go(new[]{0,5,6,7,9}[i]);return;}
    if(Button("Fountain Square",752,false)){VisitSquare();return;}
    if(Button("Home   /   Replay tutorial",860,false)){Act(20);return;}
    if(Button("Business interiors",954,false))Visit(70);
   }
  }else if(panel==15){
   string[] opts={"Large text","Reduced motion","Battery saver   /   30 fps","Sound effects","Vibration"};
   bool[] flags={s.large,s.reduce,s.eco,!s.quiet,s.vibrate};
   for(int i=0;i<5;i++)if(Button(opts[i]+(flags[i]?"    ON":"    OFF"),226+105*i,false)){
    switch(i){case 0:s.large=!s.large;break;case 1:s.reduce=!s.reduce;break;case 2:s.eco=!s.eco;break;case 3:s.quiet=!s.quiet;break;case 4:s.vibrate=!s.vibrate;break;}
    Preferences();s.Save();return;
   }
   if(Button(s.spanish?"English":"Español   /   Menu",774,false)){s.spanish=!s.spanish;s.Save();}
   Txt("English fallback for dialogue and reports",60,892,600,90,22);
  }
  if(Button(panel==10?L("Resume","Continuar"):L("Back","Volver"),1050,false))Open(panel==10?-1:10);
 }
}
